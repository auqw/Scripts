/*
name: null
description: null
tags: null
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/Army/ArmyDoAll/ArmyDoAllData.cs
//cs_include Scripts/Army/ArmyDoAll/ArmyDoAllPlanner.cs
//cs_include Scripts/Army/ArmyDoAll/ArmyDoAllSteps.cs
#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using Skua.Core.Interfaces;
using Skua.Core.Models;
using Skua.Core.Options;

/// <summary>Inventory and bank lookups for the planner, cached until the next Reset.</summary>
public sealed class SkuaArmyDoAllInventory : IArmyDoAllInventory
{
    private static CoreBots Core => CoreBots.Instance;
    private readonly Dictionary<string, bool> _cache = new();

    public void Reset() => _cache.Clear();

    public bool Has(string itemName) => Cached("i:" + itemName, () => Core.CheckInventory(itemName, toInv: false));

    public bool HasId(int itemId) => Cached("#:" + itemId, () => Core.CheckInventory(itemId, toInv: false));

    public bool Check(string check) => Cached("c:" + check, () => ArmyDoAllSteps.Check(check));

    public bool QuestCompleted(int questId) => Cached("q:" + questId, () => Core.isCompletedBefore(questId, log: false));

    private bool Cached(string key, Func<bool> lookup)
    {
        if (!_cache.TryGetValue(key, out bool value))
            _cache[key] = value = lookup();
        return value;
    }
}

/// <summary>What one account shares with its squad and keeps between runs.</summary>
public sealed class ArmyDoAllAccountFile
{
    public string Name { get; set; } = "";
    public DateTime Heartbeat { get; set; }
    public ArmyDoAllMemberState? State { get; set; }
    public List<string> UltraDemand { get; set; } = new();
    public Dictionary<string, int> FailedAttempts { get; set; } = new();
    public Dictionary<string, DateTime> FailedAt { get; set; } = new();
    public string? InProgress { get; set; }
    public string? LastSweepDay { get; set; }
    public string? LastUltraDay { get; set; }

    /// <summary>Failures expire so a step is retried after its requirements had time to change.</summary>
    public void PruneFailures(TimeSpan maxAge)
    {
        foreach (string id in FailedAt.Where(f => DateTime.UtcNow - f.Value > maxAge).Select(f => f.Key).ToList())
        {
            FailedAt.Remove(id);
            FailedAttempts.Remove(id);
        }
    }

    public void RecordFailure(string stepId)
    {
        FailedAttempts[stepId] = FailedAttempts.GetValueOrDefault(stepId) + 1;
        FailedAt[stepId] = DateTime.UtcNow;
    }
}

/// <summary>One JSON file per account under the Skua options folder, shared by the clients on this PC.</summary>
public sealed class ArmyDoAllStore
{
    private static readonly TimeSpan Stale = TimeSpan.FromMinutes(10);
    private readonly string _dir = Path.Combine(ClientFileSources.SkuaOptionsDIR, "ArmyDoAll", "accounts");
    private readonly object _lock = new();

    public ArmyDoAllAccountFile Own { get; }

    public ArmyDoAllStore(string accountName)
    {
        Directory.CreateDirectory(_dir);
        Own = Read(accountName) ?? new ArmyDoAllAccountFile { Name = accountName };
        Own.PruneFailures(TimeSpan.FromDays(3));
    }

    public void Save()
    {
        lock (_lock)
        {
            Own.Heartbeat = DateTime.UtcNow;
            string path = PathFor(Own.Name);
            string temp = path + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(Own));
            File.Move(temp, path, overwrite: true);
        }
    }

    /// <summary>Fresh files of the given accounts (stale or missing ones are left out).</summary>
    public List<ArmyDoAllAccountFile> ReadFresh(IEnumerable<string> names) =>
        names
            .Select(Read)
            .OfType<ArmyDoAllAccountFile>()
            .Where(f => f.State != null && DateTime.UtcNow - f.Heartbeat < Stale)
            .ToList();

    private ArmyDoAllAccountFile? Read(string name)
    {
        string path = PathFor(name);
        for (int attempt = 0; attempt < 3; attempt++)
        {
            try
            {
                return File.Exists(path) ? JsonSerializer.Deserialize<ArmyDoAllAccountFile>(File.ReadAllText(path)) : null;
            }
            catch (IOException)
            {
                Thread.Sleep(200);
            }
            catch (JsonException)
            {
                return null;
            }
        }
        return null;
    }

    private string PathFor(string name) => Path.Combine(_dir, name.ToLowerInvariant() + ".json");
}

/// <summary>
/// Runs the squad: daily sweep after each server reset, ultras when four accounts need them,
/// then the lockstep step chosen by ArmyDoAllPlanner. Every client runs this independently and
/// reaches the same plan from the files the squad publishes.
/// </summary>
public class CoreArmyDoAll
{
    private const int HelpMinutes = 5;
    private const string UltrasLWScript = "0AllUltras_LW.cs";

    /// <summary>Reused-script options whose default would stall an unattended run.</summary>
    private static readonly string[] EnabledByDefault = { "UseInsignOnDaunt", "UseInsignOnArcanasConcerto", "UseGold", "getAll", "MergeSword" };

    private IScriptInterface Bot => IScriptInterface.Instance;
    private CoreBots Core => CoreBots.Instance;
    private static CoreFarms Farm => _farm ??= new CoreFarms();
    private static CoreFarms? _farm;

    private readonly ArmyDoAllPlanner _planner = new(ArmyDoAllData.Steps, ArmyDoAllData.AcItems);
    private readonly ArmyDoAllScheduler _scheduler;
    private readonly SkuaArmyDoAllInventory _inventory = new();
    private ArmyDoAllStore _store = null!;
    private ArmyDoAllAccount _account = null!;

    public CoreArmyDoAll() => _scheduler = new ArmyDoAllScheduler(_planner, ArmyDoAllData.Gates, ArmyDoAllData.Ultras);

    /// <summary>
    /// One checkbox per AC item with a known price (all off), then the options of every reused
    /// script, since those scripts read them from the running script's config.
    /// </summary>
    public static List<IOption> BuildOptions()
    {
        var options = ArmyDoAllData.AcItems
            .Where(a => a.CostAC != null)
            .Select(a => (IOption)new Option<bool>(
                a.Id,
                $"Allow AC: {a.Name} ({a.CostAC} AC)",
                $"Lets this account spend {a.CostAC} AC on {a.Name} when a step needs it. Strategy: {a.Strategy}."
                    + (a.Resell24h is int resell ? $" Sold back for {resell} AC within 24h." : ""),
                false))
            .ToList();
        options.Add(CoreBots.Instance.SkipOptions);
        var names = options.Select(o => o.Name).ToHashSet();
        options.AddRange(ArmyDoAllSteps.ScriptOptions().Where(o => names.Add(o.Name)).Select(WithUnattendedDefault));
        return options;
    }

    private static IOption WithUnattendedDefault(IOption option) =>
        option.Type == typeof(bool) && EnabledByDefault.Contains(option.Name)
            ? new Option<bool>(option.Name, option.DisplayName, option.Description, true)
            : option;

    public void Run()
    {
        _store = new ArmyDoAllStore(Core.Username().ToLowerInvariant());
        Core.ACPurchaseApprover = ApproveAcPurchase;
        using var heartbeat = new System.Threading.Timer(_ => _store.Save(), null, TimeSpan.Zero, TimeSpan.FromMinutes(1));
        try
        {
            while (!Bot.ShouldExit && Cycle()) { }
        }
        finally
        {
            Core.ACPurchaseApprover = null;
        }
    }

    private bool Cycle()
    {
        RefreshAccount();
        RecordInterruptedStep();
        if (_store.Own.LastSweepDay != ServerDay())
            DailySweep();
        RunUltrasIfNeeded();
        var plan = PlanSquad();
        var mine = plan.Assignments[_account.Name];
        if (plan.Assignments.Values.All(a => a.Action.Kind == ArmyDoAllActionKind.Finished))
            return WaitForMoreWork();
        Execute(mine);
        return true;
    }

    private void RefreshAccount()
    {
        _inventory.Reset();
        var optIn = ArmyDoAllData.AcItems.Where(a => a.CostAC != null && Bot.Config!.Get<bool>(a.Id)).Select(a => a.Id).ToHashSet();
        _account = new ArmyDoAllAccount(
            _store.Own.Name,
            Bot.Player.Level,
            Bot.Player.IsMember,
            Bot.Flash.GetGameObject<int>("world.myAvatar.objData.intCoins"),
            _inventory,
            optIn,
            _store.Own.FailedAttempts);
    }

    /// <summary>A step still marked in progress means the last run stopped or crashed inside it.</summary>
    private void RecordInterruptedStep()
    {
        if (_store.Own.InProgress is not string id)
            return;
        if (_planner.Find(id) is { } step && !_planner.IsDone(step, _inventory))
            _store.Own.RecordFailure(id);
        _store.Own.InProgress = null;
        _store.Save();
    }

    private ArmyDoAllSquadPlan PlanSquad()
    {
        _store.Own.State = _planner.State(_account, Month());
        _store.Own.UltraDemand = _scheduler.UltraDemand(_account, Month()).ToList();
        _store.Save();
        var others = _store.ReadFresh(PartyMembers().Where(n => n != _account.Name));
        var states = others.Select(f => f.State!).Append(_store.Own.State).ToList();
        var plan = _planner.PlanSquad(states);
        Core.Logger($"Squad of {states.Count}: target {Describe(plan.Target)}; me: {plan.Assignments[_account.Name].Role}");
        return plan;
    }

    private void Execute(ArmyDoAllAssignment assignment)
    {
        if (assignment.Role == ArmyDoAllRole.Help && assignment.Follow != null)
        {
            HelpLeader(assignment.Follow);
            return;
        }
        if (assignment.Action.Kind == ArmyDoAllActionKind.LevelUp)
            Farm.Experience(assignment.Action.TargetLevel);
        else if (assignment.Action.Step is { } step)
            RunStep(step);
    }

    private void RunStep(ArmyDoAllStep step)
    {
        Core.Logger($"Step {step.Name} [{step.Section}]");
        _store.Own.InProgress = step.Id;
        _store.Save();
        bool ran = step switch
        {
            { Buy: { } buy } => Buy(buy),
            { Hunt: { } hunt } => Hunt(hunt),
            _ => ArmyDoAllSteps.Run(step.Id),
        };
        _inventory.Reset();
        if (!ran || !_planner.IsDone(step, _inventory))
        {
            _store.Own.RecordFailure(step.Id);
            Core.Logger($"Step {step.Name} not finished (attempt {_store.Own.FailedAttempts[step.Id]})");
        }
        _store.Own.InProgress = null;
        _store.Save();
    }

    private bool Buy(ArmyDoAllBuy buy)
    {
        Core.BuyItem(buy.Map, buy.Shop, buy.Item, shopItemID: buy.ShopItemId);
        return true;
    }

    private bool Hunt(ArmyDoAllHunt hunt)
    {
        Core.EquipClass(ClassType.Farm);
        Core.HuntMonster(hunt.Map, hunt.Monster, hunt.Item, isTemp: false);
        return true;
    }

    /// <summary>Stays with the leader and fights until the next replan.</summary>
    private void HelpLeader(string leader)
    {
        Core.Logger($"Helping {leader}");
        var until = DateTime.UtcNow.AddMinutes(HelpMinutes);
        while (!Bot.ShouldExit && DateTime.UtcNow < until)
        {
            bool together = Bot.Map.TryGetPlayer(leader, out var info) && info?.Cell == Bot.Player.Cell;
            if (!together)
                Bot.Player.Goto(leader);
            Bot.Combat.Attack("*");
            Bot.Sleep(1500);
        }
        Bot.Combat.CancelTarget();
    }

    private void DailySweep()
    {
        int month = Month();
        foreach (var gate in _scheduler.DailyQueue(_account, month, IsGateAvailable))
        {
            Core.Logger($"Daily: {gate.Id}");
            ArmyDoAllSteps.RunGate(gate.Id);
            RefreshAccount();
            foreach (var step in _scheduler.GatedSteps(gate, _account, month))
                RunStep(step);
        }
        _store.Own.LastSweepDay = ServerDay();
        _store.Save();
        Report();
    }

    private bool IsGateAvailable(ArmyDoAllGate gate) =>
        gate.Quests.Length == 0 || gate.Quests.Any(q => !Bot.Quests.IsDailyComplete(q));

    private void RunUltrasIfNeeded()
    {
        if (_store.Own.LastUltraDay == ServerDay())
            return;
        var members = _store.ReadFresh(PartyMembers());
        if (!ArmyDoAllScheduler.SquadNeedsUltras(members.Select(f => (IReadOnlyCollection<string>)f.UltraDemand).ToList()))
            return;
        _store.Own.LastUltraDay = ServerDay();
        _store.Save();
        if (RunUltrasLW(members.Select(f => f.Name).OrderBy(n => n, StringComparer.Ordinal).ToList()))
        {
            RefreshAccount();
            foreach (var step in _scheduler.UltraSteps(ArmyDoAllData.Steps, _account, Month()))
                RunStep(step);
        }
    }

    /// <summary>
    /// Runs UltrasLW's master script in this process with its own saved config. Its ScriptMain
    /// always opens the options window, so this calls the same steps minus that window.
    /// </summary>
    private bool RunUltrasLW(IReadOnlyList<string> squad)
    {
        string path = Path.Combine(ClientFileSources.SkuaScriptsDIR, "UltrasLW", UltrasLWScript);
        if (!File.Exists(path))
        {
            Core.Logger($"Ultras skipped: UltrasLW is not installed ({path}). Get it from github.com/l0newolf12/UltrasLW.");
            return false;
        }
        if (Bot.Manager is not IScriptManager manager)
        {
            Core.Logger("Ultras skipped: this client does not expose the script manager.");
            return false;
        }
        var ownConfig = manager.Config;
        bool infiniteRange = Bot.Options.InfiniteRange;
        try
        {
            object? lw = manager.Compile(File.ReadAllText(path));
            if (lw == null)
                return false;
            manager.LoadScriptConfig(lw);
            FillUltrasLWSetup(squad);
            Bot.Skills.Stop();
            Bot.Options.InfiniteRange = true;
            InvokeLW(lw, "LoneWolf", "SetAntiLag");
            Core.Logger("Ultras: running UltrasLW with the squad");
            lw.GetType().GetMethod("Run", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(lw, null);
            return true;
        }
        // UltrasLW is an optional external script: if it fails to compile or crashes, log it and keep the squad running.
        catch (Exception e)
        {
            Core.Logger($"Ultras: UltrasLW failed: {(e.InnerException ?? e).Message}");
            return false;
        }
        finally
        {
            manager.Config = ownConfig;
            Bot.Options.InfiniteRange = infiniteRange;
        }
    }

    /// <summary>First run only: the four names and a private room every client derives the same way.</summary>
    private void FillUltrasLWSetup(IReadOnlyList<string> squad)
    {
        var config = Bot.Manager.Config!;
        bool empty = Enumerable.Range(1, 4).All(i => string.IsNullOrWhiteSpace(config.Get<string>("Setup", $"player{i}")));
        if (!empty || squad.Count != 4)
            return;
        for (int i = 0; i < 4; i++)
            config.Set("Setup", $"player{i + 1}", squad[i]);
        if (config.Get<int>("Setup", "PrivateRoomNumber") == 0)
            config.Set("Setup", "PrivateRoomNumber", SquadRoom(squad));
        Core.Logger("Ultras: filled UltrasLW Setup with the party and a shared private room.");
    }

    private static int SquadRoom(IEnumerable<string> squad)
    {
        uint hash = 2166136261;
        foreach (char c in string.Join("|", squad))
            hash = (hash ^ c) * 16777619;
        return 1001 + (int)(hash % 98999);
    }

    private static void InvokeLW(object lw, string field, string method)
    {
        object? target = lw.GetType().GetField(field, BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null);
        target?.GetType().GetMethod(method)?.Invoke(target, null);
    }

    /// <summary>Nothing left for the squad today: wait for the reset if a daily still has demand.</summary>
    private bool WaitForMoreWork()
    {
        Report();
        if (_scheduler.EtaDays(_account, Month()) == 0)
        {
            Core.Logger("ArmyDoAll: everything reachable for this account is done.");
            return false;
        }
        string today = ServerDay();
        Core.Logger("Waiting for the next daily reset.");
        while (!Bot.ShouldExit && ServerDay() == today)
            Bot.Sleep(60_000);
        return !Bot.ShouldExit;
    }

    private bool ApproveAcPurchase(string itemName, int totalCost)
    {
        var item = ArmyDoAllData.AcItems.FirstOrDefault(a => string.Equals(a.Name, itemName, StringComparison.OrdinalIgnoreCase));
        bool approved = item?.CostAC is int price
            && _account.AcOptIn.Contains(item.Id)
            && totalCost <= price
            && totalCost <= Bot.Flash.GetGameObject<int>("world.myAvatar.objData.intCoins");
        Core.Logger($"AC purchase {itemName} ({totalCost} AC): {(approved ? "allowed" : "denied")}");
        return approved;
    }

    private void Report()
    {
        int month = Month();
        var progress = _planner.Progress(_account, month);
        Core.Logger($"Progress: {progress.ObtainablePercent}% of obtainable ({progress.DoneObtainable}/{progress.Obtainable}), "
            + $"{progress.Percent}% of the checklist; at least {_scheduler.EtaDays(_account, month)} days of dailies left");
        var blocked = _planner.Blocked(_account, month);
        if (blocked.TryGetValue(ArmyDoAllBlock.Ac, out var needAc))
            Core.Logger("Needs AC (enable in options): " + string.Join(", ", needAc.Select(s => s.Name)));
        if (blocked.TryGetValue(ArmyDoAllBlock.NotAutomated, out var manual))
            Core.Logger($"{manual.Count} items have no script yet and stay manual.");
    }

    private List<string> PartyMembers()
    {
        string[]? members = Bot.Flash.GetGameObject<string[]>("world.partyMembers");
        return (members ?? Array.Empty<string>()).Select(m => m.ToLowerInvariant()).Append(_store.Own.Name).Distinct().ToList();
    }

    private string Describe(ArmyDoAllAction action) => action.Kind switch
    {
        ArmyDoAllActionKind.LevelUp => $"level {action.TargetLevel}",
        ArmyDoAllActionKind.Run => action.Step!.Name,
        _ => "finished",
    };

    private static int Month() => ServerNow().Month;

    private static string ServerDay() => ServerNow().ToString("yyyy-MM-dd");

    /// <summary>AQW resets dailies at midnight server time (US Eastern).</summary>
    private static DateTime ServerNow()
    {
        foreach (string id in new[] { "Eastern Standard Time", "America/New_York" })
        {
            try
            {
                return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById(id));
            }
            catch (TimeZoneNotFoundException) { }
        }
        return DateTime.UtcNow;
    }
}
