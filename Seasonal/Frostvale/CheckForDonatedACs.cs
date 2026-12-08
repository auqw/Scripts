/*
name: Donated ACs Checker
description: This will check all of the accounts you provided that stored locally for ACs recieved from the event.
tags: donated-acs-checker, seasonal, frostvale
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/Army/CoreArmyLite.cs
//cs_include Scripts/CoreDailies.cs
//cs_include Scripts/Seasonal/Frostvale/ChillysParticipation.cs
using CommunityToolkit.Mvvm.DependencyInjection;
using Skua.Core.Interfaces;
using Skua.Core.Models;
using Skua.Core.Models.Servers;
using System.Text.RegularExpressions;

public class CheckForDonatedACs
{
    private static CoreArmyLite _Army;
    private static ChillysQuest _CQ;
    private static CoreDailies _Daily;
    private static CoreFarms _Farm;

    // Pulls the AC amount out of the donation line by pattern, not by word position.
    // The exact server wording is unverified, so lines that don't match are logged for review.
    private static readonly Regex DonationRegex = new(@"([\d,]+)\s+AdventureCoins\s+from other players", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private readonly Dictionary<string, int> Months = new()
    {
        ["Jan"] = 1,
        ["Feb"] = 2,
        ["Mar"] = 3,
        ["Apr"] = 4,
        ["May"] = 5,
        ["Jun"] = 6,
        ["Jul"] = 7,
        ["Aug"] = 8,
        ["Sep"] = 9,
        ["Oct"] = 10,
        ["Nov"] = 11,
        ["Dec"] = 12,
    };

    // Setters removed: nothing outside this class assigns these, and ??= covers lazy creation.
    private static CoreArmyLite Army => _Army ??= new();
    private static IScriptInterface Bot => IScriptInterface.Instance;
    private static ChillysQuest CQ => _CQ ??= new();
    private static CoreBots Core => CoreBots.Instance;
    private static CoreDailies Daily => _Daily ??= new();
    private static CoreFarms Farm => _Farm ??= new();

    public void CheckACs()
    {
        Core.OneTimeMessage(
            "Donated ACs Checker",
            "*Warning* this will (wether started from the manager, or from an already logged in account ingame), 100% miss the first acc. as from the manager it will log you into the game, before it compiles and starts the script (non-changeable), or from an already logged in account, well that parts obvious.\n\n"
                + "TLDR: First Acc's checked acs will 99% of the time be missed and theres nothing we can do about it."
        );

        Bot.Options.ReloginServer = "Twilly";

        // Log files live in %appdata%/skua/options
        string skuaOptionsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "skua", "options");
        Directory.CreateDirectory(skuaOptionsPath);
        string logPath = Path.Combine(skuaOptionsPath, "FrostvaleDonationLog.txt");
        string totalACsLogPath = Path.Combine(skuaOptionsPath, "TotalACsLog.txt");

        bool firstTime = !File.Exists(logPath);
        bool firstTimeTotal = !File.Exists(totalACsLogPath);
        List<string> ACs = [];
        List<string> oldACs = [];
        List<string> newACs = [];
        List<string> warnings = [];
        List<string> totalACsLog = [];
        int TotalAcsChecked = 0;

        if (firstTime)
            File.WriteAllText(logPath, string.Empty);
        else
            oldACs = File.ReadAllLines(logPath).ToList();

        if (firstTimeTotal)
            File.WriteAllText(totalACsLogPath, string.Empty);
        else
        {
            totalACsLog = File.ReadAllLines(totalACsLogPath).ToList();
            // Drop last run's grand-total line so the totals don't pile up across runs
            totalACsLog.RemoveAll(x => int.TryParse(x, out _));
        }

        Bot.Events.ExtensionPacketReceived += ACsListener;
        while (Army.doForAll())
        {
            while (!Bot.ShouldExit && !Bot.Player.Loaded)
            {
                Core.Sleep(1000);
                if (Bot.Wait.ForMapLoad("battleon"))
                    break;
            }

            if (!Bot.House.Items.Any(x => x.Equipped))
                Core.Join("whitemap-100000");
            else
            {
                Bot.Send.Packet($"%xt%zm%house%1%{Bot.Player.Username}%");
                Bot.Wait.ForMapLoad("house");
            }

            Daily.WheelofDoom(false);
            Daily.MonthlyTreasureChestKeys(false);

            // Requirement: level 30
            Farm.Experience(30);

            string user = Core.Username();

            // Requirement: account at least 14 days old
            double accountAgeInDays = DateTime.Now.Subtract(ParseCreationDate()).TotalDays;
            if (accountAgeInDays < 14)
            {
                Core.Logger($"Account too young: {user} ({accountAgeInDays:F1}/14 days) - Skipping");
                warnings.Add($"- {user}: account is too young ({accountAgeInDays:F1}/14 days)");
                continue;
            }

            // Requirement: verified email
            if (!Bot.Flash.CallGameFunction<bool>("world.myAvatar.isEmailVerified"))
            {
                string email = Bot.Flash.GetGameObject("world.myAvatar.objData.strEmail")?.Trim('"') ?? "unknown";
                Core.Logger($"Unverified Email: {user} - Skipping");
                warnings.Add($"- {user}: email is unverified ({email})");
                continue;
            }

            // Participation quest (previous years: 9988, 10510, 10970).
            // Update the ID in ChillysParticipation.cs each year.
            CQ.ChillysParticipation(10970);

            int totalACs = int.TryParse(Bot.Flash.GetGameObject("world.myAvatar.objData.intCoins"), out int parsedACs) ? parsedACs : 0;
            Core.Logger($"{user}; ACs:{totalACs}");

            // Legion: they can only join with 1200+ ACs and only if they haven't joined yet
            bool joinedLegion = Core.isCompletedBefore(793, false);
            bool canJoinLegion = !joinedLegion && totalACs > 1200;
            string legionStatus = joinedLegion ? "YES" : canJoinLegion ? "CAN JOIN" : "NO";
            string logEntry = $"{user}:{totalACs}: | JoinedLegion: {legionStatus} "
                + $"| Legion Rev. Owned: {Core.CheckInventory(new[] { "Legion Revenant", "Legion Revenant (IoDA)" }, any: true)}";
            TotalAcsChecked += totalACs;

            // Replace this account's entry if it exists, otherwise add it
            int existingIndex = totalACsLog.FindIndex(x => x.StartsWith($"{user}:"));
            if (existingIndex >= 0)
                totalACsLog[existingIndex] = logEntry;
            else
                totalACsLog.Add(logEntry);

            // Save after each account so progress survives a crash or stop
            Core.WriteFile(totalACsLogPath, totalACsLog);
        }

        totalACsLog.Add($"{TotalAcsChecked}");
        Bot.Events.ExtensionPacketReceived -= ACsListener;

        // This run's results first, then older accounts that weren't checked this run
        List<string> writeACs = [.. newACs];
        foreach (string p in oldACs)
        {
            if (!writeACs.Any(x => NameOf(x) == NameOf(p)))
                writeACs.Add(p);
        }
        Core.WriteFile(logPath, writeACs);
        Core.WriteFile(totalACsLogPath, totalACsLog);

        int checkedCount = Army.doForAllAccountDetails?.Length ?? 0;
        string warningText = warnings.Count > 0 ? "\n\nPlease be aware of the following things:\n" + string.Join('\n', warnings) : string.Empty;

        if (newACs.Count == 0)
            Bot.ShowMessageBox(
                $"We checked {checkedCount} accounts, but none of them have gained any {(firstTime ? "ACs" : "more ACs since last time")}.{warningText}",
                Bot.Random.Next(1, 100) == 100 ? "No Maidens" : "No ACs"
            );
        else
            Bot.ShowMessageBox(
                $"{newACs.Count} out of {checkedCount} accounts received ACs! Below you will find more details:\n\n{string.Join('\n', ACs)}{warningText}",
                "Got ACs!"
            );

        void ACsListener(dynamic packet)
        {
            string type = packet["params"].type;
            dynamic data = packet["params"].dataObj;
            string cmd = data[0];
            if (type != "str" || cmd != "server" || data[2] == null)
                return;

            string text = data[2].ToString();
            if (!text.Contains("from other players", StringComparison.OrdinalIgnoreCase))
                return;

            Match match = DonationRegex.Match(text);
            if (!match.Success)
            {
                Core.Logger($"Could not parse donation line for {Core.Username()}: {text}");
                return;
            }

            string user = Core.Username();
            int ac = int.Parse(match.Groups[1].Value.Replace(",", ""));

            // Build on this run's total if the account already has one, otherwise on the stored total
            string? previous = newACs.Find(x => NameOf(x) == user) ?? oldACs.Find(x => NameOf(x) == user);
            int acLog = (previous is null ? 0 : TotalOf(previous)) + ac;

            // One entry per account, so the "accounts received" count stays accurate
            newACs.RemoveAll(x => NameOf(x) == user);
            newACs.Add($"{user}:{acLog}");
            ACs.Add($"{user}: +{ac} (received {acLog} ACs total)");
            Core.Logger($"{user} has received {ac} ACs!");
        }
    }

    // Log entries are "name:total"
    private static string NameOf(string entry) => entry.Split(':')[0];

    private static int TotalOf(string entry) => int.TryParse(entry.Split(':')[^1], out int total) ? total : 0;

    // Flash's Date.toString() gives "Wed Dec 10 14:22:31 GMT-0500 2025"
    private DateTime ParseCreationDate()
    {
        string[] parts = Bot.Flash.GetGameObject("world.myAvatar.objData.dCreated").Trim('"').Split(' ');
        string[] time = parts[3].Split(':');
        return new(int.Parse(parts[5]), Months[parts[1]], int.Parse(parts[2]), int.Parse(time[0]), int.Parse(time[1]), int.Parse(time[2]));
    }

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.SetOptions();

        CheckACs();

        Core.SetOptions(false);
    }
}