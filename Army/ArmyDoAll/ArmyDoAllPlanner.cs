/*
name: null
description: null
tags: null
*/
//cs_include Scripts/Army/ArmyDoAll/ArmyDoAllData.cs
#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>What the planner needs to know about an account's items and quests.</summary>
public interface IArmyDoAllInventory
{
    bool Has(string itemName);
    bool HasId(int itemId);
    /// <summary>Named unlock check, e.g. "CoreAdvanced.uLacerate".</summary>
    bool Check(string check);
    bool QuestCompleted(int questId);
}

public sealed record ArmyDoAllAccount(
    string Name,
    int Level,
    bool IsMember,
    int AcBalance,
    IArmyDoAllInventory Inventory,
    IReadOnlySet<string> AcOptIn,
    IReadOnlyDictionary<string, int> FailedAttempts
);

public enum ArmyDoAllBlock
{
    None,
    Done,
    NotAutomated,
    Level,
    Member,
    Season,
    Ac,
    AcBalance,
    GaveUp,
}

public enum ArmyDoAllActionKind
{
    Run,
    LevelUp,
    Finished,
}

public sealed record ArmyDoAllAction(ArmyDoAllActionKind Kind, ArmyDoAllStep? Step = null, int TargetLevel = 0)
{
    public static readonly ArmyDoAllAction Finished = new(ArmyDoAllActionKind.Finished);

    /// <summary>Position in the progression; leveling sorts with the step that needs it.</summary>
    public int Order => Step?.Order ?? int.MaxValue;
}

public enum ArmyDoAllRole
{
    Do,
    Help,
    Solo,
}

public sealed record ArmyDoAllAssignment(ArmyDoAllRole Role, ArmyDoAllAction Action, string? Follow = null);

/// <summary>
/// What one account publishes for the squad: its own next action and, for every lockstep
/// step, what blocks it. Every client computes the same plan from the same states.
/// </summary>
public sealed record ArmyDoAllMemberState(
    string Name,
    int Level,
    ArmyDoAllActionKind Kind,
    string? StepId,
    int TargetLevel,
    int Order,
    Dictionary<string, ArmyDoAllBlock> Blocks
);

public sealed record ArmyDoAllSquadPlan(ArmyDoAllAction Target, IReadOnlyDictionary<string, ArmyDoAllAssignment> Assignments);

public sealed record ArmyDoAllProgressReport(int Done, int Total, int Obtainable, int DoneObtainable)
{
    public int Percent => Total == 0 ? 100 : Done * 100 / Total;
    public int ObtainablePercent => Obtainable == 0 ? 100 : DoneObtainable * 100 / Obtainable;
}

public sealed class ArmyDoAllPlanner
{
    public const int MaxAttempts = 2;
    public const int MaxAttemptsPartial = 1;

    private static readonly HashSet<string> AutomatedStatuses = new() { "auto", "curated", "review", "ac", "partial" };
    private static readonly HashSet<string> CountedKinds = new() { "item", "enhancement", "group" };
    private static readonly string[] MonthNames =
    {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December",
    };

    private readonly IReadOnlyList<ArmyDoAllStep> _steps;
    private readonly Dictionary<string, ArmyDoAllStep> _byId;
    private readonly Dictionary<string, ArmyDoAllAcItem> _acItems;

    public ArmyDoAllPlanner(IEnumerable<ArmyDoAllStep> steps, IEnumerable<ArmyDoAllAcItem> acItems)
    {
        _steps = steps.OrderBy(s => s.Order).ToList();
        _byId = _steps.ToDictionary(s => s.Id);
        _acItems = acItems.ToDictionary(a => a.Id);
    }

    public ArmyDoAllStep? Find(string id) => _byId.TryGetValue(id, out var step) ? step : null;

    public bool IsDone(ArmyDoAllStep step, IArmyDoAllInventory inventory) => IsDone(step, inventory, 0);

    private bool IsDone(ArmyDoAllStep step, IArmyDoAllInventory inventory, int depth)
    {
        if (depth > 8)
            return false;
        var done = step.Done;
        if (done.Check != null)
            return inventory.Check(done.Check);
        if (done.AllOf != null)
            return done.AllOf.All(id => Find(id) is { } member && IsDone(member, inventory, depth + 1));
        if (done.AnyOf != null)
            return done.AnyOf.Any(id => Find(id) is { } member && IsDone(member, inventory, depth + 1));
        if (done.ItemId is int itemId)
            return inventory.HasId(itemId);
        return done.Inventory.Length > 0 && done.Inventory.All(inventory.Has);
    }

    /// <summary>Why the account cannot run this step now; None when it can.</summary>
    public ArmyDoAllBlock Blocker(ArmyDoAllStep step, ArmyDoAllAccount account, int month)
    {
        if (CountedKinds.Contains(step.Kind) && IsDone(step, account.Inventory))
            return ArmyDoAllBlock.Done;
        if (!AutomatedStatuses.Contains(step.Status) || (step.Call == null && step.Buy == null && step.Hunt == null))
            return ArmyDoAllBlock.NotAutomated;
        int maxAttempts = step.Status == "partial" ? MaxAttemptsPartial : MaxAttempts;
        if (account.FailedAttempts.TryGetValue(step.Id, out int attempts) && attempts >= maxAttempts)
            return ArmyDoAllBlock.GaveUp;
        if (step.Member && !account.IsMember)
            return ArmyDoAllBlock.Member;
        if (step.SeasonalMonths.Length > 0 && !step.SeasonalMonths.Contains(MonthNames[month - 1]))
            return ArmyDoAllBlock.Season;
        var acBlock = AcBlocker(step, account);
        if (acBlock != ArmyDoAllBlock.None)
            return acBlock;
        return account.Level < step.MinLevel ? ArmyDoAllBlock.Level : ArmyDoAllBlock.None;
    }

    private ArmyDoAllBlock AcBlocker(ArmyDoAllStep step, ArmyDoAllAccount account)
    {
        if (step.AcItem == null)
            return step.Status == "ac" ? ArmyDoAllBlock.Ac : ArmyDoAllBlock.None;
        if (!_acItems.TryGetValue(step.AcItem, out var item))
            return ArmyDoAllBlock.Ac;
        if (HasAccess(item, account.Inventory))
            return ArmyDoAllBlock.None;
        if (!account.AcOptIn.Contains(item.Id))
            return ArmyDoAllBlock.Ac;
        return item.CostAC is int cost && account.AcBalance >= cost ? ArmyDoAllBlock.None : ArmyDoAllBlock.AcBalance;
    }

    public static bool HasAccess(ArmyDoAllAcItem item, IArmyDoAllInventory inventory) =>
        inventory.Has(item.Name) || (item.AccessQuest is int quest && inventory.QuestCompleted(quest));

    /// <summary>
    /// Next lockstep action for one account: the first runnable step, or leveling when the
    /// first step it could otherwise run is above its level. Daily, weekly and ultra steps
    /// are left to the scheduler.
    /// </summary>
    public ArmyDoAllAction NextAction(ArmyDoAllAccount account, int month)
    {
        foreach (var step in _steps.Where(s => s.Mode == "lockstep"))
        {
            var block = Blocker(step, account, month);
            if (block == ArmyDoAllBlock.None)
                return new ArmyDoAllAction(ArmyDoAllActionKind.Run, step);
            if (block == ArmyDoAllBlock.Level)
                return new ArmyDoAllAction(ArmyDoAllActionKind.LevelUp, step, step.MinLevel);
        }
        return ArmyDoAllAction.Finished;
    }

    /// <summary>Snapshot of an account for the squad, from live inventory.</summary>
    public ArmyDoAllMemberState State(ArmyDoAllAccount account, int month)
    {
        var action = NextAction(account, month);
        var blocks = _steps.Where(s => s.Mode == "lockstep").ToDictionary(s => s.Id, s => Blocker(s, account, month));
        return new ArmyDoAllMemberState(account.Name, account.Level, action.Kind, action.Step?.Id, action.TargetLevel, action.Order, blocks);
    }

    public ArmyDoAllSquadPlan PlanSquad(IReadOnlyList<ArmyDoAllAccount> squad, int month) =>
        PlanSquad(squad.Select(a => State(a, month)).ToList());

    /// <summary>
    /// Lockstep plan: the earliest action among the members is the squad's target. Members
    /// with that same action do it; members that already have it, or are below its level,
    /// help the first doer (by name); members that cannot do it (member, AC, season, gave up)
    /// work on their own next action. Deterministic, so every client agrees.
    /// </summary>
    public ArmyDoAllSquadPlan PlanSquad(IReadOnlyList<ArmyDoAllMemberState> squad)
    {
        var ordered = squad.OrderBy(m => m.Name, StringComparer.Ordinal).ToList();
        var target = ordered.OrderBy(m => m.Order).ThenBy(m => m.Kind).First();
        var targetAction = ActionOf(target);
        var leader = ordered.FirstOrDefault(m => SameAction(ActionOf(m), targetAction))?.Name;
        var assignments = ordered.ToDictionary(m => m.Name, m => Assign(m, targetAction, leader));
        return new ArmyDoAllSquadPlan(targetAction, assignments);
    }

    public ArmyDoAllAction ActionOf(ArmyDoAllMemberState member) =>
        member.Kind == ArmyDoAllActionKind.Finished
            ? ArmyDoAllAction.Finished
            : new ArmyDoAllAction(member.Kind, member.StepId == null ? null : Find(member.StepId), member.TargetLevel);

    private ArmyDoAllAssignment Assign(ArmyDoAllMemberState member, ArmyDoAllAction target, string? leader)
    {
        var own = ActionOf(member);
        if (SameAction(own, target))
            return new ArmyDoAllAssignment(ArmyDoAllRole.Do, own);
        if (target.Kind == ArmyDoAllActionKind.Finished || leader == null)
            return new ArmyDoAllAssignment(ArmyDoAllRole.Solo, own);
        bool canHelp = target.Kind == ArmyDoAllActionKind.LevelUp
            || (member.Blocks.TryGetValue(target.Step!.Id, out var block) && block is ArmyDoAllBlock.Done or ArmyDoAllBlock.Level);
        return canHelp
            ? new ArmyDoAllAssignment(ArmyDoAllRole.Help, own, leader)
            : new ArmyDoAllAssignment(ArmyDoAllRole.Solo, own);
    }

    private static bool SameAction(ArmyDoAllAction a, ArmyDoAllAction b) =>
        a.Kind == b.Kind && a.Step?.Id == b.Step?.Id && a.TargetLevel == b.TargetLevel;

    /// <summary>Checklist progress, counted like aqwtracker (resources and info excluded).</summary>
    public ArmyDoAllProgressReport Progress(ArmyDoAllAccount account, int month)
    {
        var counted = _steps.Where(s => CountedKinds.Contains(s.Kind) && s.Status != "info").ToList();
        var obtainable = counted.Where(s => s.Status != "skip").ToList();
        int done = counted.Count(s => IsDone(s, account.Inventory));
        int doneObtainable = obtainable.Count(s => IsDone(s, account.Inventory));
        return new ArmyDoAllProgressReport(done, counted.Count, obtainable.Count, doneObtainable);
    }

    /// <summary>Pending steps grouped by what blocks them, for the report.</summary>
    public IReadOnlyDictionary<ArmyDoAllBlock, List<ArmyDoAllStep>> Blocked(ArmyDoAllAccount account, int month) =>
        _steps
            .Where(s => CountedKinds.Contains(s.Kind))
            .Select(s => (Step: s, Block: Blocker(s, account, month)))
            .Where(x => x.Block is not (ArmyDoAllBlock.None or ArmyDoAllBlock.Done or ArmyDoAllBlock.Level))
            .GroupBy(x => x.Block)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Step).ToList());
}

/// <summary>
/// Orders time-gated work. A gate runs only while one of its consumer steps is still pending
/// and reachable for the account; the gate unlocking the longest chain goes first.
/// </summary>
public sealed class ArmyDoAllScheduler
{
    private readonly ArmyDoAllPlanner _planner;
    private readonly IReadOnlyList<ArmyDoAllGate> _gates;
    private readonly IReadOnlyList<ArmyDoAllUltra> _ultras;

    private static readonly HashSet<ArmyDoAllBlock> Reachable = new() { ArmyDoAllBlock.None, ArmyDoAllBlock.Level };

    public ArmyDoAllScheduler(ArmyDoAllPlanner planner, IEnumerable<ArmyDoAllGate> gates, IEnumerable<ArmyDoAllUltra> ultras)
    {
        _planner = planner;
        _gates = gates.ToList();
        _ultras = ultras.ToList();
    }

    public bool HasDemand(ArmyDoAllGate gate, ArmyDoAllAccount account, int month)
    {
        if (gate.Member && !account.IsMember)
            return false;
        if (gate.Months.Length > 0 && !gate.Months.Any(m => m.StartsWith(MonthName(month))))
            return false;
        if (account.Level < MinLevel(gate))
            return false;
        if (gate.Requires.Select(FindGate).Any(r => r != null && !AllConsumersDone(r, account)))
            return false;
        return PendingConsumers(gate.Consumers, account, month).Any();
    }

    /// <summary>Gates to run now for this account, longest remaining chain first.</summary>
    public IReadOnlyList<ArmyDoAllGate> DailyQueue(ArmyDoAllAccount account, int month, Func<ArmyDoAllGate, bool> availableNow) =>
        _gates
            .Where(g => HasDemand(g, account, month) && availableNow(g))
            .OrderByDescending(g => Days(g, account))
            .ThenBy(g => FirstConsumerOrder(g.Consumers))
            .ToList();

    /// <summary>Daily/weekly steps to attempt after their gate ran (e.g. GetVHL after Elders' Blood).</summary>
    public IReadOnlyList<ArmyDoAllStep> GatedSteps(ArmyDoAllGate gate, ArmyDoAllAccount account, int month) =>
        gate.Consumers
            .Select(_planner.Find)
            .OfType<ArmyDoAllStep>()
            .Where(s => s.Mode is "daily" or "weekly" && _planner.Blocker(s, account, month) == ArmyDoAllBlock.None)
            .ToList();

    /// <summary>Minimum days until every demanded gate is exhausted: the account's critical path.</summary>
    public int EtaDays(ArmyDoAllAccount account, int month) =>
        _gates.Where(g => HasDemand(g, account, month) || PendingConsumers(g.Consumers, account, month).Any())
            .Select(g => Days(g, account))
            .DefaultIfEmpty(0)
            .Max();

    /// <summary>Ultras the squad should run: needs exactly four accounts at the boss level and a pending consumer.</summary>
    public IReadOnlyList<ArmyDoAllUltra> UltraQueue(IReadOnlyList<ArmyDoAllAccount> squad, int month, Func<ArmyDoAllUltra, bool> availableNow)
    {
        if (squad.Count != 4)
            return Array.Empty<ArmyDoAllUltra>();
        return _ultras
            .Where(u => squad.All(a => a.Level >= u.MinLevel) && availableNow(u))
            .Where(u => squad.Any(a => PendingConsumers(u.Consumers, a, month).Any()))
            .OrderBy(u => u.Cadence == "weekly" ? 0 : 1)
            .ThenBy(u => FirstConsumerOrder(u.Consumers))
            .ToList();
    }

    /// <summary>Ultras this account still needs (a pending consumer at or above the boss level).</summary>
    public IReadOnlyList<string> UltraDemand(ArmyDoAllAccount account, int month) =>
        _ultras
            .Where(u => account.Level >= u.MinLevel && PendingConsumers(u.Consumers, account, month).Any())
            .Select(u => u.Id)
            .ToList();

    /// <summary>The squad runs ultras when it has four members and at least one of them needs one.</summary>
    public static bool SquadNeedsUltras(IReadOnlyList<IReadOnlyCollection<string>> memberDemands) =>
        memberDemands.Count == 4 && memberDemands.Any(d => d.Count > 0);

    /// <summary>Ultra-mode steps an account can attempt once the squad finished its ultras.</summary>
    public IReadOnlyList<ArmyDoAllStep> UltraSteps(IEnumerable<ArmyDoAllStep> steps, ArmyDoAllAccount account, int month) =>
        steps.Where(s => s.Mode == "ultra" && _planner.Blocker(s, account, month) == ArmyDoAllBlock.None).ToList();

    private IEnumerable<ArmyDoAllStep> PendingConsumers(string[] consumers, ArmyDoAllAccount account, int month) =>
        consumers
            .Select(_planner.Find)
            .OfType<ArmyDoAllStep>()
            .Where(s => Reachable.Contains(_planner.Blocker(s, account, month)));

    private bool AllConsumersDone(ArmyDoAllGate gate, ArmyDoAllAccount account) =>
        gate.Consumers.Select(_planner.Find).OfType<ArmyDoAllStep>().All(s => _planner.IsDone(s, account.Inventory));

    private ArmyDoAllGate? FindGate(string id) => _gates.FirstOrDefault(g => g.Id == id);

    private int MinLevel(ArmyDoAllGate gate) =>
        gate.MinLevel
        ?? gate.Consumers.Select(_planner.Find).OfType<ArmyDoAllStep>().Select(s => s.MinLevel).DefaultIfEmpty(1).Min();

    private static int Days(ArmyDoAllGate gate, ArmyDoAllAccount account) =>
        (account.IsMember ? gate.DaysMember ?? gate.DaysFree : gate.DaysFree) ?? 0;

    private int FirstConsumerOrder(string[] consumers) =>
        consumers.Select(_planner.Find).OfType<ArmyDoAllStep>().Select(s => s.Order).DefaultIfEmpty(int.MaxValue).Min();

    private static string MonthName(int month) =>
        new DateTime(2000, month, 1).ToString("MMMM", System.Globalization.CultureInfo.InvariantCulture);
}
