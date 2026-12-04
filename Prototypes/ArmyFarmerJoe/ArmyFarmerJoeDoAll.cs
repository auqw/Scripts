/*
name: Army FarmerJoe DoAll
description: Synchronized 4 to 7 account FarmerJoe progression from Level 1 to Level 100 Endgame.
tags: army, farmerjoe, progression, doall, dailies, DoT, AF, YnR, VDK, VHL, Forge Enhancements, AI, AWESCENDED, HOLLOWBORN REAPER'S SCYTHE
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/CoreDailies.cs
//cs_include Scripts/Prototypes/ArmyFarmerJoe/CoreArmyFJ.cs
//cs_include Scripts/Story/Tutorial.cs
//cs_include Scripts/Story/Mazumi.cs
//cs_include Scripts/Story/Lair.cs
//cs_include Scripts/Other/FreeBoosts/FreeBoostsQuest(10mns)[Rng].cs
//cs_include Scripts/Other/Weapons/BurningBladeOfAbezeth.cs
//cs_include Scripts/Other/Classes/DragonOfTime.cs
//cs_include Scripts/Nation/Various/Archfiend.cs
//cs_include Scripts/Legion/YamiNoRonin/CoreYnR.cs
//cs_include Scripts/Other/Classes/VerusDoomKnight.cs
//cs_include Scripts/Prototypes/InfernalArenaLW.cs
//cs_include Scripts/Enhancement/UnlockForgeEnhancements.cs
//cs_include Scripts/Nation/VHL/CoreVHL.cs
//cs_include Scripts/Other/Classes/ArcanaInvoker[Non-Insignia].cs
//cs_include Scripts/Hollowborn/MergeShops/ShadowRealmMerge.cs
//cs_include Scripts/Good/GearOfAwe/Awescended.cs
//cs_include Scripts/Other/MergeShops/SeaviewSouvenirsMerge.cs
//cs_include Scripts/Other/MergeShops/UndineCommissaryMerge.cs
//cs_include Scripts/Other/MergeShops/TwilightZoneMerge.cs
//cs_include Scripts/Other/MergeShops/MidnightZoneMerge.cs
//cs_include Scripts/Other/MergeShops/TrenchObserveMerge.cs
//cs_include Scripts/Other/MergeShops/AbyssalZoneMerge.cs
//cs_include Scripts/Other/MergeShops/SeaVoiceMerge.cs
//cs_include Scripts/Other/MergeShops/MagnumOpusMerge.cs
//cs_include Scripts/Other/MergeShops/WarwickForestMerge.cs
//cs_include Scripts/Other/MergeShops/FortLumaForgeMerge.cs
//cs_include Scripts/Other/MergeShops/CarcossaCanteenMerge.cs
//cs_include Scripts/Other/MergeShops/ForgeMalenoMerge.cs
//cs_include Scripts/Tools/BankAllItems.cs
//cs_include Scripts/Other/Weapons/ChaorrupterUnlocked.cs
//cs_include Scripts/Other/MergeShops/RemnantsofachampionMerge.cs
//cs_include Scripts/Story/Glacera.cs
//cs_include Scripts/Other/Classes/FrostSpiritReaver.cs
//cs_include Scripts/Story/ShadowsOfWar/CoreSoW.cs
//cs_include Scripts/Story/AgeOfRuin/CoreAOR.cs
//cs_include Scripts/Other/MergeShops/BocklinTreasuryMerge.cs
//cs_include Scripts/Story/Lynaria/CoreLynaria.cs
//cs_include Scripts/Other/MergeShops/BocklinGroveMerge.cs
//cs_include Scripts/Other/MergeShops/BocklinArmoryMerge.cs
//cs_include Scripts/Story/SepulchureSaga/CoreSepulchure.cs
//cs_include Scripts/Story/LordsofChaos/Core13LoC.cs
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Models.Quests;
using Skua.Core.Options;

public class ArmyFarmerJoeDoAll
{
    #region Dependencies & Options
    private static readonly CoreArmyFJ Army = new();
    private static readonly CoreAdvanced Adv = new();
    private static readonly CoreFarms Farm = new();
    private static readonly CoreStory Story = new();
    private static readonly CoreDailies Daily = new();
    private static readonly Tutorial Tutorial = new();
    private static readonly Mazumi Mazumi = new();
    private static readonly Lair Lair = new();
    private static readonly FreeBoosts Boosts = new();
    private static readonly BurningBladeOfAbezeth BBoA = new();
    private static readonly DragonOfTime DoT = new();
    private static readonly ArchFiend AF = new();
    private static readonly CoreYnR YnR = new();
    private static readonly VerusDoomKnightClass VDK = new();
    private static readonly InfernalArenaLW InfernalLW = new();
    private static readonly CelestialArenaQuests CelestialArenaStory = new();
    private static readonly UnlockForgeEnhancements ForgeUnlock = new();
    private static readonly ShadowrealmMerge SRM = new();
    private static readonly Awescended AwescendedCore = new();
    private static readonly SeaviewSouvenirsMerge KASeaviewMerge = new();
    private static readonly UndineCommissaryMerge KAUndineMerge = new();
    private static readonly TwilightZoneMerge KATwilightMerge = new();
    private static readonly MidnightZoneMerge KAMidnightMerge = new();
    private static readonly TrenchObserveMerge KATrenchMerge = new();
    private static readonly AbyssalZoneMerge KAAbyssalMerge = new();
    private static readonly SeaVoiceMerge KASeaVoiceMerge = new();
    private static readonly MagnumOpusMerge SoFMagnumOpusMerge = new();
    private static readonly WarwickForestMerge SoFWarwickMerge = new();
    private static readonly FortLumaForgeMerge SoFFortLumaMerge = new();
    private static readonly CarcossaCanteenMerge SoFCarcossaMerge = new();
    private static readonly ForgeMalenoMerge SoFMalenoMerge = new();
    private static readonly BocklinTreasuryMerge KEBocklinTreasuryMerge = new();
    private static readonly BocklinGroveMerge KEBocklinGroveMerge = new();
    private static readonly BocklinArmoryMerge KEBocklinArmoryMerge = new();
    private static readonly BankAllItems BankAllCore = new();
    private static readonly ChaorrupterUnlocked ChaorrupterCore = new();
    private static readonly RemnantsofachampionMerge ROACCore = new();
    private static readonly CoreBLOD BLoD = new();
    private static readonly CoreDarkon Darkon = new();
    private static readonly Core7DD DD = new();
    private static readonly CoreNation Nation = new();
    private static readonly CoreNSOD NSoD = new();
    // Types reach AFJ through the existing includes (CoreYnR.cs); never add a //cs_include already reachable.
    private static readonly CoreLegion Legion = new();
    private static readonly SwordMaster SM = new();
    // VDK chain pieces; types reach AFJ through the VerusDoomKnight.cs include.
    private static readonly CoreAOR AOR = new();
    private static readonly SRoD SRoDCore = new();
    private static readonly ArchDoomKnight ADKCore = new();
    private static readonly CoreDoomwood DWCore = new();
    private static readonly CoreToD ToDCore = new();
    private static readonly TerminaTempleMerge TTMerge = new();
    private static readonly DoomPirateHaulMerge DPHMerge = new();

    private const int Rank10ClassPoints = 302500;
    // Checked by ID: Praxis checked by name, missed the owned stack and kept farming at max stack.
    private const int DragonShinobiTokenId = 20561;

    public enum PetChoice
    {
        None,
        HotMama,
        Akriloth,
    }

    public enum BoostGearPolicy
    {
        UpgradeIfBetter,
        KeepEquippedGear,
    }

    private static IScriptInterface Bot => IScriptInterface.Instance;

    public string OptionsStorage = "ArmyFarmerJoeDoAll";
    public bool DontPreconfigure = true;
    private const string SyncFilePrefix = "ArmyFarmerJoeDoAll";
    public List<IOption> Options = new()
    {
        Army.player1,
        Army.player2,
        Army.player3,
        Army.player4,
        Army.player5,
        Army.player6,
        Army.player7,
        new Option<string>(
            "RoomNumber",
            "Army Private Room Number",
            "Required. Shared private room number (1001-99999) so all Army accounts join the exact same map instance. Do not leave as 00000.",
            "00000"
        ),
        new Option<bool>(
            "OutFit",
            "Get a Pre-Made Outfit, Curtious of the Community",
            "We are farmers, bum ba dum bum bum bum bum",
            false
        ),
        new Option<bool>(
            "EquipOutfit",
            "Equip our the FarmerJoe outfit at the end?",
            "Yay or Nay",
            false
        ),
        new Option<bool>(
            "SellStarterClasses",
            "SellStarterClasses",
            "Yay or Nay",
            false
        ),
        new Option<bool>(
            "GetBoosts",
            "GetBoosts",
            "Do the \"Free Boosts\" quests to get some 10minute boosts (the droprate is < 1% so itll take awhile)",
            false
        ),
        new Option<bool>(
            "SuppliesViaHydra",
            "Supplies: farm at the Hydras",
            "When a Nation farm uses \"Supplies to Spin the Wheel of Chance\", farm the Relic of Chaos in /hydrachallenge "
                + "(cell h90: 3 Hydra Heads, all drop it) with the whole Army instead of the default Escherion route.",
            true
        ),
        new Option<PetChoice>(
            "PetChoice",
            "Choose Your Pet",
            "Extra stuff to choose",
            PetChoice.None
        ),
        new Option<BoostGearPolicy>(
            "BoostGearPolicy",
            "Boost Gear Policy",
            "UpgradeIfBetter: equips higher-boost Weapon/Armor/Cape/Helm (never downgrades superior equipped items, respects AQW Show/Wearing, treats EXP weight as 0 at Lv 100).\n"
                + "KeepEquippedGear: keeps each player's already-equipped Weapon/Armor/Cape/Helm untouched during Army progression.",
            BoostGearPolicy.UpgradeIfBetter
        ),
        new Option<string>(
            "KeepEquippedGearPlayers",
            "Keep Equipped Gear Players",
            "Comma-separated Army player numbers (e.g. \"1\") or exact usernames that should always keep their currently equipped Weapon/Armor/Cape/Helm (e.g. a full endgame main).\n"
                + "Per-account Skua CBO 'DisableBestGear' is also respected automatically.",
            string.Empty
        ),
        CoreBots.Instance.SkipOptions,
    };
    #endregion Dependencies & Options

    #region Entry point & Startup
    public void ScriptMain(IScriptInterface bot)
    {
        CoreBots core = CoreBots.Instance;
        core.SetOptions();
        AttachRoomFullListener();
        // StallGuard sends an account that sits alone in an overflow room back to its planned room.
        Army.PlannedRoomBeforeOverflow = () => _roomOverflowStep > 0 ? _roomBeforeOverflow : 0;
        Army.RestorePlannedRoom = RestorePlannedRoomAfterOverflow;
        // Map bypasses fake story slots client-side; record the real values before any join.
        Army.InitRealQuestSlotTracking();
        try
        {
            // A teammate that restarts its bot (relogin / manual restart) makes playerOne re-create
            // the session; every account then restarts from the top and the skip gates fast-forward.
            const int MaxSessionRestarts = 25;
            for (int restart = 0; restart <= MaxSessionRestarts && !Bot.ShouldExit; restart++)
            {
                if (restart > 0)
                {
                    core.Logger($"Army FarmerJoe: rejoining the Army session (restart {restart}/{MaxSessionRestarts}).");
                    ResetRunState();
                }

                string failedStage;
                try
                {
                    failedStage = RunArmyProgression(core);
                }
                catch (Exception ex) when (!Bot.ShouldExit)
                {
                    core.Logger($"Army FarmerJoe: unexpected error: {ex.Message}");
                    Bot.Log(ex.ToString());
                    Army.ReportArmyFailure($"{ex.GetType().Name}: {ex.Message}");
                    return;
                }

                if (failedStage.Length == 0 || Bot.ShouldExit)
                    return;

                if (Army.RestartRequested)
                    continue;

                // This account stopped on its own (objective gave up, map unavailable...). Tell everyone.
                Army.ReportArmyFailure($"stopped during {failedStage}");
                return;
            }
        }
        finally
        {
            DetachRoomFullListener();
            Army.StopRealQuestSlotTracking();
            Army.EndArmySession();
            core.SetOptions(false);
        }
    }

    // Returns "" when the run finished, otherwise the name of the stage that returned false.
    private string RunArmyProgression(CoreBots core)
    {
        (string Name, Func<bool> Run)[] stages =
        {
            ("StartArmySync", () => StartArmySync(BuildSyncFileName())),
            ("StartupBankAll", RunStartupBankAll),
            ("StartupDailies", RunStartupUnlockedDailies),
            ("Level1To30", RunLevel1To30),
            ("Bracket30", RunBracket30),
            ("Bracket50", RunBracket50),
            ("Bracket55", RunBracket55),
            ("Bracket60", RunBracket60),
            ("Bracket65", RunBracket65),
            ("Bracket70", RunBracket70),
            ("Step3A", RunStep3A),
            ("Step3B", RunStep3B),
            ("Step3C", RunStep3C),
            ("Step4A", RunStep4A),
            ("SellStarterClasses", RunSellStarterClasses),
            ("FarmerJoeOutfit", RunFarmerJoeOutfit),
        };

        foreach ((string stageName, Func<bool> run) in stages)
        {
            if (!run())
                return stageName;
        }

        if (IsPlayer(1))
        {
            if (StopArmySync("STEP4A_COMPLETE"))
                core.Logger("Army FarmerJoe: player 1 published STEP4A_COMPLETE.");
            return string.Empty;
        }

        WaitForArmyStop();
        return string.Empty;
    }

    // Per-run flags that must not leak into a restarted run.
    private void ResetRunState()
    {
        _startupBracket30DailiesDone = false;
        _startupBracket50DailiesDone = false;
        _startupBracket55DailiesDone = false;
        _loOCheckedDayKey = string.Empty;
        _activeSubgroupMaxPlayers = 0;
        _syncedClassType = ClassType.None;
    }

    // One sync file per Army group, keyed by its player 1, so several groups can run at the
    // same time without sharing (and wiping) each other's session. Every side file (HB, LAYOUT,
    // MAPCAP, flags...) uses the sync path as prefix, so they are split per group too.
    private string BuildSyncFileName()
    {
        string leader = Bot.Config?.Get<string>("player1")?.Trim().ToLowerInvariant() ?? string.Empty;
        string safeLeader = new(leader.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());
        return string.IsNullOrEmpty(safeLeader)
            ? $"{SyncFilePrefix}.sync"
            : $"{SyncFilePrefix}.{safeLeader}.sync";
    }

    public bool StartArmySync(string syncFileName)
    {
        if (Bot.Config == null)
        {
            CoreBots.Instance.Logger(
                "Army player configuration is unavailable.",
                "ArmyFarmerJoeDoAll"
            );
            return false;
        }

        int playerCount = 0;
        bool foundEmptySlot = false;
        for (int playerNumber = 1; playerNumber <= 7; playerNumber++)
        {
            string playerName = Bot.Config.Get<string>($"player{playerNumber}");
            if (string.IsNullOrWhiteSpace(playerName))
            {
                foundEmptySlot = true;
                continue;
            }

            if (foundEmptySlot)
            {
                CoreBots.Instance.Logger(
                    "Army player slots must be filled consecutively starting at Player 1.",
                    "ArmyFarmerJoeDoAll"
                );
                return false;
            }

            playerCount++;
        }

        if (playerCount < 4)
        {
            CoreBots.Instance.Logger(
                "Army FarmerJoe requires at least 4 players. Players 5-7 are optional.",
                "ArmyFarmerJoeDoAll"
            );
            return false;
        }

        if (!ApplyArmyRoomSettings())
            return false;

        return Army.StartArmySync(syncFileName, playerCount);
    }

    private bool RunStartupBankAll()
    {
        CoreBots.Instance.Logger("Startup: Running BankAllItems (AC inventory & house items)...");
        LeaveCombatRoomForEquipmentChange();
        // Dragonoid of Hours is needed again by Iadoa (2519) and LoO 7160: keep it in the bag until
        // both are done, otherwise every run banks it here and unbanks it right before the fight.
        CoreBots bankCore = CoreBots.Instance;
        bool dragonoidStillNeeded = !bankCore.isCompletedBefore(2519, log: false) || !bankCore.isCompletedBefore(7165, log: false);
        BankAllCore.BankAll(inventory: true, house: true, bankNonAc: false, blackList: dragonoidStillNeeded ? "Dragonoid of Hours" : string.Empty);
        CoreBots.Instance.Logger("Startup: Equipping best static boost gear...");
        EnsureBestStaticBoostGearEquipped();
        CoreBots.Instance.Logger("Startup: Setting initial class...");
        SetClass();
        return Army.SyncArmy("STARTUP_BANK_ALL_DONE");
    }

    private bool EvaluateSkipChecks(string gateName, params (string Label, bool Ok)[] checks)
    {
        string[] failed = checks.Where(c => !c.Ok).Select(c => c.Label).ToArray();
        if (failed.Length == 0)
            return true;

        CoreBots.Instance.Logger(
            $"Skip gate '{gateName}' returned false on this account; unmet: {string.Join(", ", failed)}."
        );
        return false;
    }

    private bool _startupBracket30DailiesDone;
    private bool _startupBracket50DailiesDone;
    private bool _startupBracket55DailiesDone;

    private bool RunStartupUnlockedDailies()
    {
        CoreBots core = CoreBots.Instance;
        core.Logger("Startup: Checking and running unlocked Dailies/Weeklies before progression...");

        if (!Army.SyncArmy("STARTUP_DAILIES_START"))
            return false;

        // Light dailies: each account runs only the ones it already qualifies for, solo and in parallel.
        if (!RunStartupLightDailiesParallel())
            return false;

        // When every account qualified, the light pass already covered these brackets' dailies,
        // so progression can skip them. Otherwise progression reruns them as a group (done accounts pass instantly).
        _startupBracket30DailiesDone = Army.AllPlayersSatisfy(
            "STARTUP_DAILIES_LV30_READY",
            () => Bot.Player.Level >= 30
        );

        _startupBracket50DailiesDone = Army.AllPlayersSatisfy(
            "STARTUP_DAILIES_LV50_READY",
            () => Bot.Player.Level >= 50 && core.isCompletedBefore(2084, log: false)
        );

        // Heavy dailies below stay group-only and run only when ALL accounts meet the requirements.
        if (
            Army.AllPlayersSatisfy(
                "STARTUP_DAILIES_LV55_BK_READY",
                () => Bot.Player.Level >= 55 && core.isCompletedBefore(2084, log: false)
            )
        )
        {
            if (!RunBracket55ApprovedDailies())
                return false;
            _startupBracket55DailiesDone = true;
        }

        bool cryoDailyDone = false;
        if (
            Army.AllPlayersSatisfy(
                "STARTUP_DAILIES_CRYO_READY",
                () => Bot.Player.Level >= 55 && core.isCompletedBefore(3937, log: false)
            )
            && !RunCooperativeObjective(
                "STARTUP_CRYO_DAILY",
                () =>
                    cryoDailyDone
                    || Bot.Player.Level < 55
                    || !core.isCompletedBefore(3937, log: false)
                    || core.CheckInventory("Cryomancer", toInv: false)
                    || core.CheckInventory("Glacera Ice Token", 84, toInv: false)
                    || Bot.Quests.IsDailyComplete(3966),
                () =>
                {
                    if (
                        cryoDailyDone
                        || Bot.Player.Level < 55
                        || !core.isCompletedBefore(3937, log: false)
                        || core.CheckInventory("Cryomancer", toInv: false)
                        || core.CheckInventory("Glacera Ice Token", 84, toInv: false)
                        || Bot.Quests.IsDailyComplete(3966)
                    )
                        return;

                    UnbankIfOwned("Glacera Ice Token");
                    SetClass(ClassType.Solo);
                    Daily.Cryomancer();
                    BankIfPresent("Glacera Ice Token");
                    cryoDailyDone = true;
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Solo);
                },
                maxWorkAttempts: 2
            )
        )
            return false;

        if (
            Army.AllPlayersSatisfy(
                "STARTUP_DAILIES_LOO_READY",
                () => Bot.Player.Level >= 65 && core.isCompletedBefore(2084, log: false)
            )
            && !RunLordOfOrderProgression("STARTUP")
        )
            return false;

        if (
            Army.AllPlayersSatisfy(
                "STARTUP_DAILIES_DAGE_READY",
                () => Bot.Player.Level >= 75 && core.isCompletedBefore(2084, log: false)
            )
        )
        {
            if (!RunDagesScrollFragmentDaily())
                return false;
        }

        return Army.SyncArmy("STARTUP_DAILIES_END");
    }
    #endregion Entry point & Startup

    #region Room & Overflow
    private int _activeSubgroupMaxPlayers;

    private int GetLocalPlayerNumber()
    {
        if (Army.ArmyPlayerNumber > 0)
            return Army.ArmyPlayerNumber;

        for (int playerNumber = 1; playerNumber <= 7; playerNumber++)
        {
            if (IsPlayer(playerNumber))
                return playerNumber;
        }

        return 1;
    }

    // Same balanced split CoreArmyFJ uses for helper scoping, so rooms and helpers always agree.
    private int GetSubgroupRoomIndex(int maxPlayersPerRoom)
    {
        // Inside a cooperative objective the dynamic layout decides the room (waiting accounts use room 0).
        if (Army.HasActiveRoomLayout)
            return Math.Max(0, Army.GetLayoutRoom(GetLocalPlayerNumber()));

        if (maxPlayersPerRoom <= 0)
            return 0;

        return CoreArmyFJ.GetSubgroupIndex(GetLocalPlayerNumber(), Army.ArmyPlayerCount, maxPlayersPerRoom);
    }

    private const int MinPrivateRoom = 1001;
    private const int MaxPrivateRoom = 99999;

    // Overflow rooms start far from the planned subgroup rooms (offsets 0..6).
    private const int RoomOverflowBaseOffset = 10;
    private int _roomOverflowStep;
    private int _roomBeforeOverflow;
    private int _lastRejectedRoom;
    private int _lastOverflowTick;
    private int _emptyOverflowStep;
    private readonly HashSet<int> _triedTeamRooms = new();
    // Map the overflow room was taken for (first map landed after the overflow).
    private string? _overflowMapKey;

    // A full planned room used to send the account to an EMPTY overflow room, where it farmed
    // alone while the rest of the Army fought together (P7, 2026-11-29). Teammates' rooms come
    // first (fewest Army members first); an empty overflow room is the last resort.
    private int? PickTeamRoomWithTeammates(int fullRoomIndex)
    {
        List<int> rooms;
        Func<int, int> membersOf;
        if (Army.HasActiveRoomLayout)
        {
            rooms = Enumerable.Range(1, Army.ArmyPlayerCount).Select(p => Army.GetLayoutRoom(p)).Where(r => r >= 0).Distinct().ToList();
            membersOf = r => Army.GetLayoutRoomMembers(r).Count;
        }
        else if (_activeSubgroupMaxPlayers > 0 && Army.ArmyPlayerCount > _activeSubgroupMaxPlayers)
        {
            int count = Army.ArmyPlayerCount;
            int cap = _activeSubgroupMaxPlayers;
            rooms = Enumerable.Range(1, count).Select(p => CoreArmyFJ.GetSubgroupIndex(p, count, cap)).Distinct().ToList();
            membersOf = r => Enumerable.Range(1, count).Count(p => CoreArmyFJ.GetSubgroupIndex(p, count, cap) == r);
        }
        else
        {
            return null;
        }

        _triedTeamRooms.Add(fullRoomIndex);
        int pick = rooms.Where(r => !_triedTeamRooms.Contains(r)).OrderBy(membersOf).ThenBy(r => r).DefaultIfEmpty(-1).First();
        if (pick < 0)
            return null;
        _triedTeamRooms.Add(pick);
        return pick;
    }

    // One join can produce more than one "is full" warning (CoreBots.Join retries while the first
    // answer is still in flight). Counting every warning skipped a room (95962 -> 95972 -> 95973).
    private const int RoomFullEchoWindowMs = 6000;

    // Overflow is decided per join: every new objective starts again from the planned room,
    // otherwise one full map strands the account in an empty overflow room for the rest of the run.
    private void RestorePlannedRoomAfterOverflow()
    {
        if (_roomOverflowStep == 0)
            return;

        CoreBots core = CoreBots.Instance;
        if (_roomBeforeOverflow > 0)
            core.PrivateRoomNumber = _roomBeforeOverflow;
        ResetOverflowState();
    }

    private void ResetOverflowState()
    {
        bool hadOverflow = _roomOverflowStep > 0;
        _roomOverflowStep = 0;
        _emptyOverflowStep = 0;
        _triedTeamRooms.Clear();
        _roomBeforeOverflow = 0;
        _lastRejectedRoom = 0;
        _lastOverflowTick = 0;
        _overflowMapKey = null;
        if (hadOverflow)
            Army.PublishOverflowRoom(0);
    }

    private int? ComputeArmyRoomNumber(int roomOffset)
    {
        string? rawRoom = Bot.Config?.Get<string>("RoomNumber")?.Trim();
        int roomNumber = int.TryParse(rawRoom, out int parsedRoom) ? parsedRoom : 0;

        if (!Army.ValidatePrivateRoomNumber(roomNumber))
            return null;

        int span = MaxPrivateRoom - MinPrivateRoom + 1;
        int normalizedOffset = ((roomOffset % span) + span) % span;
        return MinPrivateRoom + (((roomNumber - MinPrivateRoom) + normalizedOffset) % span);
    }

    private bool ApplyRoomSettingsWithOffset(int roomOffset)
    {
        int? effectiveRoom = ComputeArmyRoomNumber(roomOffset);
        if (effectiveRoom == null)
            return false;

        CoreBots core = CoreBots.Instance;
        ResetOverflowState();
        core.PrivateRooms = true;
        core.PrivateRoomNumber = effectiveRoom.Value;
        core.PublicDifficult = false;
        return true;
    }

    // Safety net for maps whose cap was not planned for: when the server answers a join with
    // "... is full", move this account to the next overflow room. CoreBots.Join rebuilds
    // "map-room" on every retry, so its own retry loop then lands in the overflow room.
    // Overflowing teammates from the same full room pick the same overflow room, so they stay together.
    private void AttachRoomFullListener()
    {
        try
        {
            Bot.Events.ExtensionPacketReceived -= RoomFullListener;
            Bot.Events.ExtensionPacketReceived += RoomFullListener;
            Bot.Events.MapChanged -= RestorePlannedRoomAfterLeavingOverflowMap;
            Bot.Events.MapChanged += RestorePlannedRoomAfterLeavingOverflowMap;
            Bot.Events.MapChanged -= ApplyFakeLevelAfterMapChange;
            Bot.Events.MapChanged += ApplyFakeLevelAfterMapChange;
        }
        catch { }
    }

    // User rule (2026-12-02): no "You should level up before entering this area" on the XP/CP grind
    // maps (/icestormarena, /icestormunder, /battlegrounde); there every account wears a client-side
    // fake Lv 100 (see CoreArmyFJ.EnsureFakeLevelBypass). The player data of the new map can arrive
    // after MapChanged and reset it, so it is checked again shortly after.
    private void ApplyFakeLevelAfterMapChange(string map)
    {
        Army.EnsureFakeLevelBypass();
        System.Threading.Tasks.Task.Run(async () =>
        {
            await System.Threading.Tasks.Task.Delay(1500);
            Army.EnsureFakeLevelBypass();
        });
    }

    // The overflow room belongs to the full map only. A long doWork never reaches the restore at
    // the next objective: after /kingcoal answered "full" for 95962/95963, P2/P6/P7 ran the rest
    // of the DoT chain (thorngarde, techdungeon, stonewooddeep) alone in 95973/95974/95976 (2026-11-30).
    private void RestorePlannedRoomAfterLeavingOverflowMap(string map)
    {
        try
        {
            if (_roomOverflowStep == 0)
                return;

            string? key = string.IsNullOrWhiteSpace(map) ? null : map.Split('-')[0].Trim().ToLowerInvariant();
            if (key == null || key.StartsWith("house", StringComparison.Ordinal) || key == "whitemap")
                return;

            if (_overflowMapKey == null)
            {
                _overflowMapKey = key;
                return;
            }

            if (key == _overflowMapKey)
                return;

            int plannedRoom = _roomBeforeOverflow;
            string overflowMap = _overflowMapKey;
            RestorePlannedRoomAfterOverflow();
            CoreBots.Instance.Logger(
                $"Left '/{overflowMap}' (the map that was full); next joins use the planned room {plannedRoom} again."
            );
        }
        catch { }
    }

    private void DetachRoomFullListener()
    {
        try
        {
            Bot.Events.ExtensionPacketReceived -= RoomFullListener;
            Bot.Events.MapChanged -= RestorePlannedRoomAfterLeavingOverflowMap;
            Bot.Events.MapChanged -= ApplyFakeLevelAfterMapChange;
        }
        catch { }
    }

    private void RoomFullListener(dynamic packet)
    {
        try
        {
            string? text = CoreArmyFJ.GetRoomFullWarningText((object?)packet);
            if (text == null)
                return;

            CoreBots core = CoreBots.Instance;
            if (!core.PrivateRooms || _roomOverflowStep >= 7)
                return;

            // A helper's /goto into a teammate's full room also answers "is full". Moving the helper
            // to an empty overflow room only separates it from the group; CoordinateFollowAndCombat
            // sees the same warning and parks that teammate (MarkTeammateRoomFull) instead.
            if (Army.IsHelpingTeammate)
                return;

            int previousRoom = core.PrivateRoomNumber;

            // Echo of a room we already moved away from: the warning names it -> ignore.
            if (_lastRejectedRoom > 0 && text.Contains(_lastRejectedRoom.ToString(), StringComparison.Ordinal))
                return;

            // Warning without the current room's number arriving right after a move is most likely
            // the late answer to the previous join; a really full overflow room warns again later.
            if (
                _roomOverflowStep > 0
                && !text.Contains(previousRoom.ToString(), StringComparison.Ordinal)
                && unchecked(Environment.TickCount - _lastOverflowTick) < RoomFullEchoWindowMs
            )
                return;

            int fullRoomIndex = _roomOverflowStep == 0 ? GetSubgroupRoomIndex(_activeSubgroupMaxPlayers) : -1;
            if (_roomOverflowStep == 0)
                _triedTeamRooms.Clear();
            int? teamRoomIndex = PickTeamRoomWithTeammates(fullRoomIndex);
            int? overflowRoom = teamRoomIndex != null
                ? ComputeArmyRoomNumber(teamRoomIndex.Value)
                : ComputeArmyRoomNumber(RoomOverflowBaseOffset + _emptyOverflowStep);
            if (overflowRoom == null)
                return;
            if (teamRoomIndex == null)
                _emptyOverflowStep++;

            // Teammates inside the full room learn the map cap from this report.
            Army.ReportRoomFull(previousRoom);

            if (_roomOverflowStep == 0)
                _roomBeforeOverflow = previousRoom;
            _roomOverflowStep++;
            _lastRejectedRoom = previousRoom;
            _lastOverflowTick = Environment.TickCount;
            core.PrivateRoomNumber = overflowRoom.Value;
            // Helpers cannot /goto into this room: publish it so they join "{map}-{room}" directly.
            Army.PublishOverflowRoom(overflowRoom.Value);
            core.Logger(
                (teamRoomIndex != null
                    ? $"Room {previousRoom} is full; joining teammates' room {overflowRoom.Value} instead of an empty overflow room. "
                    : $"Room {previousRoom} is full and so are the teammates' rooms; retrying in overflow room {overflowRoom.Value}. ")
                    + $"Map='{Bot.Map?.Name ?? "?"}', raw: {ShortenWarning(text)}"
            );
        }
        catch { }
    }

    private static string ShortenWarning(string text)
    {
        string flat = string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return flat.Length <= 240 ? flat : flat[..240] + "...";
    }

    private bool ApplyArmyRoomSettings()
    {
        _activeSubgroupMaxPlayers = 0;
        return ApplyRoomSettingsWithOffset(0);
    }

    private bool ApplySubgroupRoomSettings(int maxPlayersPerRoom)
    {
        _activeSubgroupMaxPlayers = Math.Max(0, maxPlayersPerRoom);
        return ApplyCurrentArmyRoomSettings();
    }

    private bool ApplyCurrentArmyRoomSettings() =>
        ApplyRoomSettingsWithOffset(GetSubgroupRoomIndex(_activeSubgroupMaxPlayers));
    #endregion Room & Overflow

    #region Step 1: Level 1-30
    public bool RunLevel1To30()
    {
        if (!Army.SyncArmy("STEP1_START"))
            return false;

        ApplyArmyRoomSettings();
        if (
            Army.AllPlayersSatisfy(
                "SKIP_STEP1_BEGINNER",
                () =>
                    Bot.Player.Level >= 25
                    && HasClassInInventory("Oracle")
                    && HasRank10Class("Oracle")
                    && HasClassInInventory("Ninja")
                    && HasRank10Class("Ninja")
                    && HasClassInInventory("Mage")
                    && HasRank10Class("Mage")
            )
        )
        {
            CoreBots.Instance.Logger("Army FarmerJoe: Step 1 (Level 1-30) already completed on all accounts - skipping.");
            return Army.SyncArmy("STEP1_COMPLETE");
        }

        CoreBots.Instance.Logger("Army FarmerJoe: starting level 1-30 on all accounts.");
        if (!RunBeginnerItems())
            return false;

        if (IScriptInterface.Instance.ShouldExit)
            return false;

        CoreBots.Instance.Logger(
            "Class points may be desynced at Rank 9, if you are stuck at rank 9, please stop the bot & relog if this happens"
        );
        return Army.SyncArmy("STEP1_COMPLETE");
    }

    private bool RunBeginnerItems()
    {
        if (
            !RunCooperativeObjective(
                "BEGINNER_INITIAL_CHECK",
                () => true,
                () => { },
                (targetPlayerNumber, targetPlayerName) => { }
            )
        )
            return false;

        CoreBots.Instance.Logger(
            "Running Step 1 (Level 1-30) with strict per-step verification on all accounts."
        );

        // 1. Tutorial badges
        if (!RunBeginnerTutorialBadges())
            return false;

        // 2. Basic equipment
        if (!RunBeginnerBasicEquipment())
            return false;

        // 2b. Oracle (free 0 AC Healer/Support class in /classhalla shop 299 - bought early so Player 2 can heal from Level 1!)
        if (!RunBeginnerOracle())
            return false;

        // 4. Rogue
        if (!RunBeginnerRogue())
            return false;

        // 5. Ninja (split into granular cooperative barriers)
        if (!RunBeginnerNinja())
            return false;

        // 5e. Rank Ninja to 10 (all accounts rank up Ninja; 1st to finish becomes Support Helper)
        if (!RunBeginnerRankNinja())
            return false;

        // 6. Mage
        if (!RunBeginnerMage())
            return false;

        // 8. Final SetClass (resolves party role Solo/Support/Debuff + Farm + Dodge and ranks to 10)
        if (!RunBeginnerFinalSetClass())
            return false;

        return !Bot.ShouldExit;
    }

    private bool RunBeginnerTutorialBadges()
    {
        bool tutorialComplete = false;
        if (
            !RunCooperativeObjective(
                "BEGINNER_TUTORIAL",
                () => tutorialComplete,
                () =>
                {
                    Tutorial.Badges();
                    tutorialComplete = !Bot.ShouldExit;
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    // Tutorial badges are non-combat; helpers just wait.
                    Bot.Sleep(1000);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunBeginnerBasicEquipment()
    {
        bool basicEquipmentComplete = false;
        Action equipBasicItems = () =>
        {
            LeaveCombatRoomForEquipmentChange();
            foreach (ItemCategory category in Enum.GetValues(typeof(ItemCategory)))
            {
                InventoryItem? equippedItem = Bot.Inventory.Items.Find(item =>
                    item.Equipped && item.Category == category
                );

                switch (category)
                {
                    case ItemCategory.Helm:
                        if (equippedItem == null && !ShouldPreserveEquippedGear())
                        {
                            CoreBots.Instance.BuyItem("classhalla", 299, "Battle Oracle Hood");
                            Bot.Wait.ForItemBuy();
                            CoreBots.Instance.Equip("Battle Oracle Hood");
                        }
                        break;

                    case ItemCategory.Cape:
                        if (equippedItem == null && !ShouldPreserveEquippedGear())
                        {
                            CoreBots.Instance.BuyItem("classhalla", 299, "Battle Oracle Wings");
                            Bot.Wait.ForItemBuy();
                            CoreBots.Instance.Equip("Battle Oracle Wings");
                        }
                        break;

                    case ItemCategory.Staff:
                    case ItemCategory.Axe:
                    case ItemCategory.Bow:
                    case ItemCategory.HandGun:
                    case ItemCategory.Gauntlet:
                    case ItemCategory.Dagger:
                    case ItemCategory.Rifle:
                    case ItemCategory.Sword:
                    case ItemCategory.Whip:
                    case ItemCategory.Wand:
                    case ItemCategory.Mace:
                    case ItemCategory.Polearm:
                        InventoryItem? equippedWeapon = Bot.Inventory.Items.Find(item =>
                            item.Equipped && string.Equals(item.ItemGroup, "Weapon", StringComparison.OrdinalIgnoreCase)
                        );
                        ItemBase? defaultWeapon = Bot.Inventory.Items.Find(item =>
                            item.Name.StartsWith("Default")
                        );

                        if (
                            !ShouldPreserveEquippedGear()
                            && (equippedWeapon == null || equippedWeapon.Name.StartsWith("Default"))
                            && defaultWeapon != null
                            && CoreBots.Instance.CheckInventory(defaultWeapon.ID)
                        )
                        {
                            CoreBots.Instance.BuyItem(
                                "classhalla",
                                299,
                                "Battle Oracle Battlestaff"
                            );
                            Bot.Wait.ForItemBuy();
                            CoreBots.Instance.Equip("Battle Oracle Battlestaff");
                            Bot.Shops.SellItem(defaultWeapon.ID);
                            Bot.Wait.ForTrue(
                                () => !Bot.Inventory.Contains(defaultWeapon.ID),
                                20
                            );
                        }
                        break;
                }
            }

            EnsureBestStaticBoostGearEquipped();
            basicEquipmentComplete = !Bot.ShouldExit;
        };

        if (
            !RunCooperativeObjective(
                "BEGINNER_BASIC_EQUIPMENT",
                () => basicEquipmentComplete,
                equipBasicItems,
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        return true;
    }

    private bool RunBeginnerOracle()
    {
        bool HasOracle() => HasClassInInventory("Oracle");
        bool HasOracleRank10() => HasOracle() && HasRank10Class("Oracle");

        if (
            !RunCooperativeObjective(
                "BEGINNER_ORACLE_BUY",
                HasOracle,
                () =>
                {
                    if (HasOracle())
                        return;

                    CoreBots.Instance.Logger("Getting Starter Support/Healer class (Oracle - 0 AC)");
                    LeaveCombatRoomForEquipmentChange();
                    CoreBots.Instance.BuyItem("classhalla", 299, "Oracle");
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        SetClass();

        // 3. Level 10
        CoreBots.Instance.Logger("Starting out acc:\n\tGoals: Oracle, Ninja & Mage Classes");
        if (
            !RunCooperativeObjective(
                "BEGINNER_LEVEL_10",
                () => Bot.Player.Level >= 10,
                () =>
                {
                    if (Bot.Player.Level >= 10)
                        return;

                    SetClass(ClassType.Farm);
                    Farm.Experience(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(
                        targetPlayerName,
                        "Bone Berserker",
                        compositionType: ClassType.Farm
                    );
                }
            )
        )
            return false;

        // 3b. Rank Oracle to 10 right after Level 10 so our Healer is full power for Rogue/Ninja/Mazumi
        if (
            !RunCooperativeObjective(
                "BEGINNER_ORACLE_RANK_10",
                HasOracleRank10,
                () =>
                {
                    if (HasOracleRank10())
                        return;

                    RankUpClassForArmy("Oracle");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        SetClass();

        return true;
    }

    private bool RunBeginnerRogue()
    {
        CoreBots.Instance.Logger("Getting Started: Beginner Levels/Equipment");
        bool HasRogue() => HasAnyClassInInventory("Rogue (Rare)", "Rogue");

        if (
            !RunCooperativeObjective(
                "BEGINNER_ROGUE",
                HasRogue,
                () =>
                {
                    if (HasRogue())
                        return;

                    CoreBots.Instance.Logger(
                        "Getting rogue.. so we can get ninja (there's a 10k hp \"boss\" to kill during the \"Hit Job\" quest.)"
                    );
                    LeaveCombatRoomForEquipmentChange();
                    Adv.BuyItem("classhalla", 172, "Rogue");
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        return true;
    }

    private bool RunBeginnerNinja()
    {
        bool HasNinja() => HasAnyClassInInventory("Assassin", "Ninja Warrior", "Ninja");

        bool HasRank10Rogue() =>
            HasRank10Class("Rogue") || HasRank10Class("Rogue (Rare)");

        // 5a. Rank up Rogue to 10
        if (
            !RunCooperativeObjective(
                "BEGINNER_NINJA_RANK_ROGUE",
                () => HasNinja() || HasRank10Rogue(),
                () =>
                {
                    if (HasNinja() || HasRank10Rogue())
                        return;

                    CoreBots.Instance.Logger("Getting starter Dodge class (Ninja) - Ranking Rogue");
                    string rogueClass = HasClassInInventory("Rogue (Rare)")
                        ? "Rogue (Rare)"
                        : "Rogue";
                    RankUpClassForArmy(rogueClass);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        // 5b. Level to 25 + SetClass
        if (
            !RunCooperativeObjective(
                "BEGINNER_NINJA_LEVEL_25",
                () => Bot.Player.Level >= 25,
                () =>
                {
                    if (Bot.Player.Level >= 25)
                        return;

                    SetClass(ClassType.Farm);
                    Farm.Experience(25);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(
                        targetPlayerName,
                        compositionType: ClassType.Farm
                    );
                }
            )
        )
            return false;

        // 5c. Mazumi quests (coordinated quest by quest and monster by monster)
        if (!RunCoordinatedMazumiQuests(HasNinja))
            return false;

        // 5d. Buy Ninja
        if (
            !RunCooperativeObjective(
                "BEGINNER_NINJA_BUY",
                HasNinja,
                () =>
                {
                    if (HasNinja())
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    CoreBots.Instance.BuyItem("classhalla", 178, "Ninja");
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        return true;
    }

    private bool RunBeginnerRankNinja()
    {
        bool HasRank10Ninja() =>
            HasRank10Class("Ninja") || HasRank10Class("Assassin") || HasRank10Class("Ninja Warrior");

        if (
            !RunCooperativeObjective(
                "BEGINNER_NINJA_RANK_10",
                HasRank10Ninja,
                () =>
                {
                    if (HasRank10Ninja())
                        return;

                    string ninjaClass =
                        HasClassInInventory("Assassin") ? "Assassin"
                        : HasClassInInventory("Ninja Warrior") ? "Ninja Warrior"
                        : "Ninja";
                    RankUpClassForArmy(ninjaClass);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        SetClass();

        return true;
    }

    private bool RunBeginnerMage()
    {
        bool HasMage() => HasAnyClassInInventory("Mage (Rare)", "Mage");

        bool HasRank10Mage() =>
            HasRank10Class("Mage") || HasRank10Class("Mage (Rare)");

        if (
            !RunCooperativeObjective(
                "BEGINNER_MAGE",
                HasMage,
                () =>
                {
                    if (HasMage())
                        return;

                    CoreBots.Instance.Logger("Getting Starter Farm class (Mage)");
                    LeaveCombatRoomForEquipmentChange();
                    Adv.BuyItem("classhalla", 174, 15653, shopItemID: 9845);
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        // 6b. Rank Mage to 10 (all accounts rank up Mage; 1st to finish becomes Support Helper)
        if (
            !RunCooperativeObjective(
                "BEGINNER_MAGE_RANK_10",
                HasRank10Mage,
                () =>
                {
                    if (HasRank10Mage())
                        return;

                    string mageClass = HasClassInInventory("Mage (Rare)")
                        ? "Mage (Rare)"
                        : "Mage";
                    RankUpClassForArmy(mageClass);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunBeginnerFinalSetClass() => RankCompositionForArmy("BEGINNER_FINAL_SET_CLASS");

    private bool RunCoordinatedMazumiQuests(Func<bool> skipCondition)
    {
        CoreBots core = CoreBots.Instance;

        // 5c-1. Quest 90: Ninja Grudge (Fishman Soldier in /pirates)
        if (
            !RunCooperativeObjective(
                "BEGINNER_NINJA_MAZUMI_90",
                () => skipCondition() || core.isCompletedBefore(92, log: false) || core.isCompletedBefore(90, log: false),
                () =>
                {
                    if (skipCondition() || core.isCompletedBefore(92, log: false) || core.isCompletedBefore(90, log: false))
                        return;

                    SetClass();
                    Story.KillQuest(90, "pirates", "Fishman Soldier");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Fishman Soldier");
                }
            )
        )
            return false;

        // 5c-2. Quest 91: Without a Trace (5 targets in /greenguardwest)
        bool IsQuest91Done() =>
            skipCondition() || core.isCompletedBefore(92, log: false) || core.isCompletedBefore(91, log: false);

        (string Suffix, string Monster, string Item, int Quant, string? Cell, string? Pad)[] q91Targets =
        {
            ("KITTARIAN", "Kittarian", "Kittarian's Wallet", 2, null, null),
            ("FISHMAN", "River Fishman", "River Fishman's Wallet", 2, null, null),
            ("SLIME", "Slime", "Slime-Soaked Wallet", 2, null, null),
            ("FROGZARD", "Frogzard", "Frogzard's Lint Hoard", 2, "West3", "Up"),
            ("BOAR", "Big Bad Boar", "Big Bad Boar's Wallet", 1, "West12", "Up"),
        };

        foreach (var target in q91Targets)
        {
            if (
                !RunCooperativeObjective(
                    $"BEGINNER_NINJA_MAZUMI_91_{target.Suffix}",
                    () => IsQuest91Done() || core.CheckInventory(target.Item, target.Quant, toInv: false),
                    () =>
                    {
                        if (IsQuest91Done() || core.CheckInventory(target.Item, target.Quant))
                            return;

                        SetClass();
                        core.EnsureAccept(91);
                        if (target.Cell != null && target.Pad != null)
                            core.KillMonster("greenguardwest", target.Cell, target.Pad, target.Monster, target.Item, target.Quant);
                        else
                            core.HuntMonster("greenguardwest", target.Monster, target.Item, target.Quant);
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        Army.CoordinateFollowAndCombat(targetPlayerName, target.Monster);
                    }
                )
            )
                return false;
        }

        if (
            !RunCooperativeObjective(
                "BEGINNER_NINJA_MAZUMI_91_COMPLETE",
                IsQuest91Done,
                () =>
                {
                    if (IsQuest91Done())
                        return;

                    core.EnsureComplete(91);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        // 5c-3. Quest 92: Hit Job (2 10k HP bosses in /greenguardwest)
        bool IsQuest92Done() => skipCondition() || core.isCompletedBefore(92, log: false);

        if (
            !RunCooperativeObjective(
                "BEGINNER_NINJA_MAZUMI_92_BREKEN",
                () => IsQuest92Done() || core.CheckInventory("Breken the Vile's Sword", 1, toInv: false),
                () =>
                {
                    if (IsQuest92Done() || core.CheckInventory("Breken the Vile's Sword", 1))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(92);
                    core.HuntMonster("greenguardwest", "Breken the Vile", "Breken the Vile's Sword", 1);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Breken the Vile");
                }
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BEGINNER_NINJA_MAZUMI_92_OGUG",
                () => IsQuest92Done() || core.CheckInventory("Ogug Stoneaxe's Helmet", 1, toInv: false),
                () =>
                {
                    if (IsQuest92Done() || core.CheckInventory("Ogug Stoneaxe's Helmet", 1))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(92);
                    core.HuntMonster("greenguardwest", "Ogug Stoneaxe", "Ogug Stoneaxe's Helmet", 1);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Ogug Stoneaxe");
                }
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BEGINNER_NINJA_MAZUMI_92_COMPLETE",
                IsQuest92Done,
                () =>
                {
                    if (IsQuest92Done())
                        return;

                    core.EnsureComplete(92);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        return !Bot.ShouldExit;
    }
    #endregion Step 1: Level 1-30

    #region Step 2A: Bracket 30
    public bool RunBracket30()
    {
        if (!Army.SyncArmy("STEP2A_START"))
            return false;

        ApplyArmyRoomSettings();
        CoreBots core = CoreBots.Instance;
        // 2. GetBoosts (only if enabled in options; runs before skip so GetBoosts=true doesn't block Bracket 30 skip)
        if (
            !Army.AllPlayersSatisfy(
                "SKIP_BRACKET30_GET_BOOSTS",
                () => Bot.Config?.Get<bool>("GetBoosts") != true
            )
        )
        {
            bool getBoostsEnabled = Bot.Config?.Get<bool>("GetBoosts") == true;
            bool boostsDone = false;
            if (
                !RunCooperativeObjective(
                    "BRACKET30_GET_BOOSTS",
                    () => !getBoostsEnabled || boostsDone,
                    () =>
                    {
                        if (!getBoostsEnabled)
                        {
                            boostsDone = true;
                            return;
                        }

                        SetClass(ClassType.Farm);
                        Farm.GetBoost("REP", 10, true);
                        Farm.GetBoost("XP", Bot.Player.Level >= 100 ? 0 : 10, true);
                        Boosts.GetBoostsSelect(10, 10, 0);
                        boostsDone = !Bot.ShouldExit;
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        Army.CoordinateFollowAndCombat(
                            targetPlayerName,
                            compositionType: ClassType.Farm
                        );
                    }
                )
            )
                return false;
        }

        if (
            Army.AllPlayersSatisfy(
                "SKIP_STEP2A_BRACKET30",
                () =>
                    EvaluateSkipChecks(
                        "SKIP_STEP2A_BRACKET30",
                        ("Level>=30", Bot.Player.Level >= 30),
                        ("Master Ranger", HasClassInInventory("Master Ranger")),
                        ("Master Ranger R10", HasRank10Class("Master Ranger")),
                        ("Darkblood StormKing", HasClassInInventory("Darkblood StormKing")),
                        ("Darkblood StormKing R10", HasRank10Class("Darkblood StormKing")),
                        (
                            "Chunin/IC R10",
                            (HasClassInInventory("Imperial Chunin") && HasRank10Class("Imperial Chunin"))
                                || (HasClassInInventory("Chunin") && HasRank10Class("Chunin"))
                        ),
                        ("Shaman", HasClassInInventory("Shaman")),
                        ("Shaman R10", HasRank10Class("Shaman")),
                        ("Evolved Shaman", HasClassInInventory("Evolved Shaman")),
                        ("Evolved Shaman R10", HasRank10Class("Evolved Shaman")),
                        ("Bard", HasClassInInventory("Bard")),
                        ("Bard R10", HasRank10Class("Bard")),
                        ("BoA Rep>=10", Farm.FactionRank("Blade of Awe") >= 10),
                        ("Awethur's Accoutrements", core.CheckInventory("Awethur's Accoutrements", toInv: false)),
                        ("Quest 8828", core.isCompletedBefore(8828, log: false))
                    )
            )
        )
        {
            core.Logger("Army FarmerJoe: Step 2A (Bracket 30) already completed on all accounts - skipping.");
            EnsureBestStaticBoostGearEquipped();
            return Army.SyncArmy("STEP2A_COMPLETE");
        }

        core.Logger("Army FarmerJoe: starting Step 2A (Bracket 30) on all accounts.");

        // 0. Initial SetClass setup
        if (!RunBracket30InitialSetClass())
            return false;

        // 3. Level 30 + post-level-up SmartEnhance
        if (!RunBracketLevelAndEnhance("BRACKET30_LEVEL_30", 30))
            return false;

        // 3b. Elders' Blood Daily, after Level 30 so new accounts actually qualify for it here.
        if (!_startupBracket30DailiesDone && !RunEldersBloodDaily("BRACKET30"))
            return false;

        // 4. Master Ranger (Sandsea Rep 10 -> Buy & Rank 10)
        if (!RunBracket30MasterRanger(core))
            return false;

        // 5. Dragonslayer (Galanoth 4 quests coordinated 1 by 1 -> Buy -> Rank 10)
        if (!RunBracket30Dragonslayer(core))
            return false;

        // 5d. Imperial Chunin (Yokai Rep 10 in /dragonkoiz - room limit is 3 players, so split the
        // Army into <=3-player sub-rooms for farming Pockey Chew and buying from Shop 95, then
        // restore the shared private room before ranking Imperial Chunin in /icestormarena).
        if (!RunBracket30ImperialChunin(core))
            return false;

        // 5e. Shaman & Evolved Shaman (Arcangrove Rep 10 in /arcangrove - No boss, Gorillaphant & Seed Spitter ~2k HP, unlocks 2 unique classes for Player 4 & Player 5 from the same Rep!)
        if (!RunBracket30Shaman(core))
            return false;

        // 5f. Bard (Non-Member Support - Kimberly Story + Mythsong Rep 4 -> Buy in /mythsong shop 186 & Rank 10)
        if (!RunBracket30Bard(core))
            return false;

        // 6. Blade of Awe Progression (5 UnlockBoA quests coordinated 1 by 1 -> BoA Rep 10 -> Awethur's Accoutrements)
        if (!RunBracket30BladeOfAweUnlock(core))
            return false;

        // 6b. Blade of Awe Rep 10 & Blade of Awe purchase
        if (!RunBracket30BladeOfAweRep(core))
            return false;

        // 6c. Buy Awethur's Accoutrements
        if (!RunBracket30AwethursAccoutrements(core))
            return false;

        // 6d. Equip best available static boost gear (Awethur's Accoutrements / Blade of Awe unless superior gear is owned)
        if (!SyncBoostGearForArmy("BRACKET30_BOOST_GEAR_EQUIP"))
            return false;

        // 7. Unlock Forge Helm Enhancement (Quest 8828 coordinated boss by boss)
        if (!RunBracket30ForgeHelmUnlock(core))
            return false;

        return Army.SyncArmy("STEP2A_COMPLETE");
    }

    private bool RunBracket30InitialSetClass()
    {
        bool initialSetupDone = false;
        if (
            !RunCooperativeObjective(
                "BRACKET30_INITIAL_SETUP",
                () => initialSetupDone,
                () =>
                {
                    SetClass();
                    EnsureBestStaticBoostGearEquipped();
                    initialSetupDone = !Bot.ShouldExit;
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName);
                }
            )
        )
            return false;

        if (!_startupBracket30DailiesDone)
        {
            // 1b. Approved Bracket 30 Weeklies & Early Daily (Design Notes 1213, Wheel of Doom 3076/3075, Odd's 'n' Ends 6187)
            if (!RunBracket30ApprovedDailiesAndWeeklies())
                return false;
        }

        return true;
    }

    private bool RunBracket30MasterRanger(CoreBots core)
    {
        bool HasMasterRanger() => HasClassInInventory("Master Ranger");
        bool HasMasterRangerRank10() => HasMasterRanger() && HasRank10Class("Master Ranger");

        // 4a. Sandsea Rep 10
        if (
            !RunCooperativeObjective(
                "BRACKET30_MR_SANDSEA_REP",
                () => HasMasterRanger() || Farm.FactionRank("Sandsea") >= 10,
                () =>
                {
                    if (HasMasterRanger() || Farm.FactionRank("Sandsea") >= 10)
                        return;

                    if (core.CheckInventory("Venom Head"))
                        core.SellItem("Venom Head");

                    core.Logger("Level 30: Farming Sandsea Rep 10 for Master Ranger");
                    SetClass(ClassType.Farm);
                    Farm.SandseaREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, compositionType: ClassType.Farm);
                }
            )
        )
            return false;

        // 4b. Buy Master Ranger
        if (
            !RunCooperativeObjective(
                "BRACKET30_MR_BUY",
                HasMasterRanger,
                () =>
                {
                    if (HasMasterRanger())
                        return;

                    if (core.CheckInventory("Venom Head"))
                        core.SellItem("Venom Head");

                    core.Logger("Level 30: Buying Master Ranger");
                    LeaveCombatRoomForEquipmentChange();
                    Adv.BuyItem("sandsea", 242, 7260, shopItemID: 5682);
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        // 4c. Rank Master Ranger to 10 & SetClass
        if (
            !RunCooperativeObjective(
                "BRACKET30_MR_RANK_10",
                HasMasterRangerRank10,
                () =>
                {
                    if (HasMasterRangerRank10())
                        return;

                    RankUpClassForArmy("Master Ranger");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;
        SetClass();

        return true;
    }

    private bool RunBracket30Dragonslayer(CoreBots core)
    {
        bool HasDragonslayer() => HasClassInInventory("Dragonslayer");
        bool HasDragonslayerRank10() => HasDragonslayer() && HasRank10Class("Dragonslayer");

        (int QuestId, string Monster)[] galanothQuests =
        {
            (165, "Wyvern"),
            (166, "Bronze Draconian"),
            (167, "Dark Draconian"),
            (168, "Red Dragon"),
        };

        // 5a. Galanoth quests 165, 166, 167, 168 coordinated quest by quest
        foreach (var gQuest in galanothQuests)
        {
            if (
                !RunCooperativeObjective(
                    $"BRACKET30_DS_QUEST_{gQuest.QuestId}",
                    () =>
                        HasDragonslayer()
                        || core.isCompletedBefore(169, log: false)
                        || core.isCompletedBefore(gQuest.QuestId, log: false),
                    () =>
                    {
                        if (
                            HasDragonslayer()
                            || core.isCompletedBefore(169, log: false)
                            || core.isCompletedBefore(gQuest.QuestId, log: false)
                        )
                            return;

                        SetClass();
                        Story.KillQuest(gQuest.QuestId, "lair", gQuest.Monster);
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        Army.CoordinateFollowAndCombat(targetPlayerName, gQuest.Monster);
                    }
                )
            )
                return false;
        }

        // 5b. Buy Dragonslayer
        if (
            !RunCooperativeObjective(
                "BRACKET30_DS_BUY",
                HasDragonslayer,
                () =>
                {
                    if (HasDragonslayer())
                        return;

                    core.Logger("Level 30: Buying Dragonslayer");
                    LeaveCombatRoomForEquipmentChange();
                    core.BuyItem("lair", 38, "Dragonslayer");
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        // 5c. Rank Dragonslayer to 10 & SetClass
        if (
            !RunCooperativeObjective(
                "BRACKET30_DS_RANK_10",
                HasDragonslayerRank10,
                () =>
                {
                    if (HasDragonslayerRank10())
                        return;

                    RankUpClassForArmy("Dragonslayer");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;
        SetClass();

        return true;
    }

    private bool RunBracket30ImperialChunin(CoreBots core)
    {
        const int DragonkoiMaxPlayers = 3;
        bool HasImperialChunin() => HasClassInInventory("Imperial Chunin");
        bool HasImperialChuninRank10() =>
            HasImperialChunin() && HasRank10Class("Imperial Chunin");
        void LeaveDragonkoizIfPresent()
        {
            if (string.Equals(Bot.Map?.Name, "dragonkoiz", StringComparison.OrdinalIgnoreCase))
                LeaveCombatRoomForEquipmentChange();
        }

        LeaveDragonkoizIfPresent();
        if (!ApplySubgroupRoomSettings(DragonkoiMaxPlayers))
            return false;

        core.Logger(
            $"Level 30: /dragonkoiz capped at {DragonkoiMaxPlayers} players; Player {GetLocalPlayerNumber()} (subgroup {GetSubgroupRoomIndex(DragonkoiMaxPlayers) + 1}) using private room {core.PrivateRoomNumber}."
        );

        try
        {
            if (
                !RunCooperativeObjective(
                    "BRACKET30_CHUNIN_YOKAI_REP",
                    () => HasImperialChunin() || Farm.FactionRank("Yokai") >= 10,
                    () =>
                    {
                        if (HasImperialChunin() || Farm.FactionRank("Yokai") >= 10)
                            return;

                        core.Logger("Level 30: Farming Yokai Rep 10 for Imperial Chunin");
                        SetClass(ClassType.Farm);
                        Farm.YokaiREP(10);
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        if (
                            targetPlayerNumber <= 0
                            || string.IsNullOrWhiteSpace(targetPlayerName)
                        )
                        {
                            LeaveDragonkoizIfPresent();
                            Bot.Sleep(1000);
                            return;
                        }

                        Army.CoordinateFollowAndCombat(
                            targetPlayerName,
                            "Pockey Chew",
                            compositionType: ClassType.Farm
                        );
                    },
                    maxPlayersPerSubgroup: DragonkoiMaxPlayers,
                    resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("dragonkoiz")
                )
            )
                return false;

            if (
                !RunCooperativeObjective(
                    "BRACKET30_CHUNIN_BUY",
                    HasImperialChunin,
                    () =>
                    {
                        if (HasImperialChunin())
                            return;

                        core.Logger("Level 30: Buying Imperial Chunin");
                        LeaveCombatRoomForEquipmentChange();
                        Adv.BuyItem("dragonkoiz", 95, "Imperial Chunin");
                        Bot.Wait.ForItemBuy();
                        LeaveDragonkoizIfPresent();
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        LeaveDragonkoizIfPresent();
                        Bot.Sleep(1000);
                    },
                    maxWorkAttempts: 3,
                    maxPlayersPerSubgroup: DragonkoiMaxPlayers,
                    resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("dragonkoiz")
                )
            )
                return false;

            LeaveDragonkoizIfPresent();
        }
        finally
        {
            ApplyArmyRoomSettings();
        }

        core.Logger(
            $"Level 30: Restored shared private room {core.PrivateRoomNumber} after /dragonkoiz."
        );

        if (
            !RunCooperativeObjective(
                "BRACKET30_CHUNIN_RANK_10",
                HasImperialChuninRank10,
                () =>
                {
                    if (HasImperialChuninRank10())
                        return;

                    RankUpClassForArmy("Imperial Chunin");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;
        SetClass();

        return true;
    }

    private bool RunBracket30Shaman(CoreBots core)
    {
        bool HasShaman() => HasClassInInventory("Shaman");
        bool HasShamanRank10() => HasShaman() && HasRank10Class("Shaman");
        bool HasEvolvedShaman() => HasClassInInventory("Evolved Shaman");
        bool HasEvolvedShamanRank10() =>
            HasEvolvedShaman() && HasRank10Class("Evolved Shaman");

        if (
            !RunSubgroupCooperativeObjective(
                4,
                "BRACKET30_SHAMAN_ARCANGROVE_REP",
                () =>
                    (HasShaman() && HasEvolvedShaman())
                    || Farm.FactionRank("Arcangrove") >= 10,
                () =>
                {
                    if (
                        (HasShaman() && HasEvolvedShaman())
                        || Farm.FactionRank("Arcangrove") >= 10
                    )
                        return;

                    core.Logger("Level 30: Farming Arcangrove Rep 10 for Shaman & Evolved Shaman");
                    SetClass(ClassType.Farm);
                    Farm.ArcangroveREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, compositionType: ClassType.Farm);
                },
                targetMap: "arcangrove"
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET30_SHAMAN_BUY",
                HasShaman,
                () =>
                {
                    if (HasShaman())
                        return;

                    core.Logger("Level 30: Buying Shaman");
                    LeaveCombatRoomForEquipmentChange();
                    Adv.BuyItem("arcangrove", 214, 5765, shopItemID: 4799);
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET30_SHAMAN_RANK_10",
                HasShamanRank10,
                () =>
                {
                    if (HasShamanRank10())
                        return;

                    RankUpClassForArmy("Shaman");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;
        SetClass();

        if (
            !RunCooperativeObjective(
                "BRACKET30_EVOLVED_SHAMAN_BUY",
                HasEvolvedShaman,
                () =>
                {
                    if (HasEvolvedShaman())
                        return;

                    core.Logger("Level 30: Buying Evolved Shaman (same Arcangrove Rep 10)");
                    LeaveCombatRoomForEquipmentChange();
                    Adv.BuyItem("arcangrove", 214, "Evolved Shaman", shopItemID: 6396);
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET30_EVOLVED_SHAMAN_RANK_10",
                HasEvolvedShamanRank10,
                () =>
                {
                    if (HasEvolvedShamanRank10())
                        return;

                    RankUpClassForArmy("Evolved Shaman");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;
        SetClass();

        return true;
    }

    private bool RunBracket30Bard(CoreBots core)
    {
        bool HasBard() => HasClassInInventory("Bard");
        bool HasBardRank10() => HasBard() && HasRank10Class("Bard");
        bool IsBardMythsongDone() => HasBard() || Farm.FactionRank("Mythsong") >= 4;

        if (!RunCoordinatedKimberlyStory(() => IsBardMythsongDone() || core.isCompletedBefore(710, log: false), "BRACKET30_BARD_KIMBERLY"))
            return false;

        if (
            !RunSubgroupCooperativeObjective(
                4,
                "BRACKET30_BARD_MYTHSONG_REP4",
                IsBardMythsongDone,
                () =>
                {
                    if (IsBardMythsongDone())
                        return;

                    PrepareCombatLoadoutForArmy(ClassType.Farm);
                    Farm.MythsongREP(4);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm);
                },
                prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Farm),
                targetMap: "beehive"
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET30_BARD_BUY",
                HasBard,
                () =>
                {
                    if (HasBard())
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    Adv.BuyItem("mythsong", 186, "Bard");
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET30_BARD_RANK_10",
                HasBardRank10,
                () =>
                {
                    if (HasBardRank10())
                        return;

                    RankUpClassForArmy("Bard");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;
        SetClass();

        return true;
    }

    private bool RunBracket30BladeOfAweUnlock(CoreBots core)
    {
        core.Logger("Level 30: Farming Blade of Awe Rep for enhancements & sword");

        // 6a-1. Quest 2933: Find the Stonewrit! (Sketchy Dragon in /j6)
        if (
            !RunCooperativeObjective(
                "BRACKET30_BOA_2933_STONEWRIT",
                () => core.isCompletedBefore(2937, log: false) || core.isCompletedBefore(2933, log: false),
                () =>
                {
                    if (core.isCompletedBefore(2937, log: false) || core.isCompletedBefore(2933, log: false))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(2933);
                    core.HuntMonster("j6", "Sketchy Dragon", "Stonewrit Found!", isTemp: false);
                    core.EnsureComplete(2933);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Sketchy Dragon");
                }
            )
        )
            return false;

        // 6a-2. Quest 2934: Find the Handle! (Fire Elemental in /gilead)
        if (
            !RunCooperativeObjective(
                "BRACKET30_BOA_2934_HANDLE",
                () => core.isCompletedBefore(2937, log: false) || core.isCompletedBefore(2934, log: false),
                () =>
                {
                    if (core.isCompletedBefore(2937, log: false) || core.isCompletedBefore(2934, log: false))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(2934);
                    core.HuntMonster("gilead", "Fire Elemental", "Handle Found!", isTemp: false);
                    core.EnsureComplete(2934);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Fire Elemental");
                }
            )
        )
            return false;

        // 6a-3. Quest 2935: Find the Hilt! (Skeletal Viking in /castleundead)
        if (
            !RunCooperativeObjective(
                "BRACKET30_BOA_2935_HILT",
                () => core.isCompletedBefore(2937, log: false) || core.isCompletedBefore(2935, log: false),
                () =>
                {
                    if (core.isCompletedBefore(2937, log: false) || core.isCompletedBefore(2935, log: false))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(2935);
                    core.HuntMonster("castleundead", "Skeletal Viking", "Hilt Found!", isTemp: false);
                    core.EnsureComplete(2935);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Skeletal Viking", compositionType: ClassType.Farm);
                }
            )
        )
            return false;

        // 6a-4. Quest 2936: Find the Blade! (Hydra Head in /hydra)
        if (
            !RunCooperativeObjective(
                "BRACKET30_BOA_2936_BLADE",
                () => core.isCompletedBefore(2937, log: false) || core.isCompletedBefore(2936, log: false),
                () =>
                {
                    if (core.isCompletedBefore(2937, log: false) || core.isCompletedBefore(2936, log: false))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(2936);
                    core.HuntMonster("hydra", "Hydra Head", "Blade Found!", isTemp: false);
                    core.EnsureComplete(2936);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Hydra Head", compositionType: ClassType.Farm);
                }
            )
        )
            return false;

        // 6a-5. Quest 2937: Find the Runes! (Escherion in /escherion)
        if (
            !RunSubgroupCooperativeObjective(
                0,
                "BRACKET30_BOA_2937_RUNES",
                () => core.isCompletedBefore(2937, log: false),
                () =>
                {
                    if (core.isCompletedBefore(2937, log: false))
                        return;

                    SetClass(ClassType.Solo);
                    core.ResetQuest(2937);
                    core.EnsureAccept(2937);
                    core.KillEscherion("Runes Found!");
                    core.EnsureComplete(2937);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, targetMap: "escherion");
                },
                targetMap: "escherion"
            )
        )
            return false;

        return true;
    }

    private bool RunBracket30BladeOfAweRep(CoreBots core)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET30_BOA_REP_10",
                () => Farm.FactionRank("Blade of Awe") >= 10 && core.CheckInventory(17585, toInv: false),
                () =>
                {
                    SetClass(ClassType.Farm);
                    Farm.BladeofAweREP(10, farmBoA: true);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Skeletal Viking", compositionType: ClassType.Farm);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunBracket30AwethursAccoutrements(CoreBots core)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET30_AWETHUR_BUY",
                () => core.CheckInventory("Awethur's Accoutrements", toInv: false),
                () =>
                {
                    if (core.CheckInventory("Awethur's Accoutrements", toInv: false))
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    Adv.BuyItem("museum", 631, "Awethur's Accoutrements");
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        return true;
    }

    private bool RunBracket30ForgeHelmUnlock(CoreBots core)
    {
        bool IsForgeHelmDone() => core.isCompletedBefore(8828, log: false);

        // 7a. Blacksmithing Rep 4
        if (!RunBlacksmithingRank4Step("BRACKET30_FORGE_BLACKSMITH_REP_4", IsForgeHelmDone))
            return false;

        // 7b-1. Quest 8828 Boss 1: Escherion (1st Lord Of Chaos Staff)
        if (
            !RunSubgroupCooperativeObjective(
                4,
                "BRACKET30_FORGE_HELM_ESCHERION",
                () => IsForgeHelmDone() || core.CheckInventory("1st Lord Of Chaos Staff", 1, toInv: false),
                () =>
                {
                    if (IsForgeHelmDone() || core.CheckInventory("1st Lord Of Chaos Staff", 1))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(8828);
                    if (!Army.TryJoinWorkMap("escherion"))
                        return;
                    core.KillEscherion("1st Lord Of Chaos Staff");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, targetMap: "escherion");
                },
                targetMap: "escherion"
            )
        )
            return false;

        // 7b-2. Quest 8828 Boss 2: Vath (Chaos Dragonlord Axe)
        if (
            !RunSubgroupCooperativeObjective(
                4,
                "BRACKET30_FORGE_HELM_VATH",
                () => IsForgeHelmDone() || core.CheckInventory("Chaos Dragonlord Axe", 1, toInv: false),
                () =>
                {
                    if (IsForgeHelmDone() || core.CheckInventory("Chaos Dragonlord Axe", 1))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(8828);
                    if (!Army.TryJoinWorkMap("stalagbite"))
                        return;
                    core.KillVath("Chaos Dragonlord Axe");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, targetMap: "stalagbite");
                },
                targetMap: "stalagbite"
            )
        )
            return false;

        // 7b-3. Quest 8828 Boss 3: Kitsune (Hanzamune Dragon Koi Blade)
        if (
            !RunSubgroupCooperativeObjective(
                4,
                "BRACKET30_FORGE_HELM_KITSUNE",
                () => IsForgeHelmDone() || core.CheckInventory("Hanzamune Dragon Koi Blade", 1, toInv: false),
                () =>
                {
                    if (IsForgeHelmDone() || core.CheckInventory("Hanzamune Dragon Koi Blade", 1))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(8828);
                    if (!Army.TryJoinWorkMap("kitsune"))
                        return;
                    core.KillKitsune("Hanzamune Dragon Koi Blade");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, targetMap: "kitsune");
                },
                targetMap: "kitsune"
            )
        )
            return false;

        // 7b-4. Quest 8828 Boss 4: Wolfwing (Wrath of the Werepyre)
        if (
            !RunSubgroupCooperativeObjective(
                4,
                "BRACKET30_FORGE_HELM_WOLFWING",
                () => IsForgeHelmDone() || core.CheckInventory("Wrath of the Werepyre", 1, toInv: false),
                () =>
                {
                    if (IsForgeHelmDone() || core.CheckInventory("Wrath of the Werepyre", 1))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(8828);
                    core.HuntMonster("wolfwing", "Wolfwing", "Wrath of the Werepyre", isTemp: false);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Wolfwing", targetMap: "wolfwing");
                },
                targetMap: "wolfwing"
            )
        )
            return false;

        // 7b-5. Complete Quest 8828
        if (
            !RunCooperativeObjective(
                "BRACKET30_FORGE_HELM_COMPLETE",
                IsForgeHelmDone,
                () =>
                {
                    if (IsForgeHelmDone())
                        return;

                    core.EnsureComplete(8828);
                    core.Logger("Enhancement Unlocked: Forge (Helm)");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        return true;
    }
    #endregion Step 2A: Bracket 30

    #region Step 2B: Bracket 50
    public bool RunBracket50()
    {
        if (!Army.SyncArmy("STEP2B_START"))
            return false;

        ApplyArmyRoomSettings();
        CoreBots core = CoreBots.Instance;
        if (
            Army.AllPlayersSatisfy(
                "SKIP_STEP2B_BRACKET50",
                () =>
                    Bot.Player.Level >= 50
                    && HasClassInInventory("Scarlet Sorceress")
                    && HasRank10Class("Scarlet Sorceress")
                    && HasClassInInventory("Dragonslayer General")
                    && HasRank10Class("Dragonslayer General")
                    && HasOwnedBoostWeaponAtLeast(0.15)
            )
        )
        {
            core.Logger("Army FarmerJoe: Step 2B (Bracket 50) already completed on all accounts - skipping.");
            EnsureBestStaticBoostGearEquipped();
            return Army.SyncArmy("STEP2B_COMPLETE");
        }

        core.Logger("Army FarmerJoe: starting Step 2B (Bracket 50) on all accounts.");
        EnsureBestStaticBoostGearEquipped();

        // 1. Level 50 + post-level-up SmartEnhance
        if (!RunBracketLevelAndEnhance("BRACKET50_LEVEL_50", 50))
            return false;

        // 2. Scarlet Sorceress (ShatterGlassMaze -> TowerOfMirrors -> Blood Sorceress drop -> 1 CP + unequip -> Quest 6236 -> Rank 10)
        if (!RunBracket50ScarletSorceress(core))
            return false;

        // 3. Dragonslayer General (30k Gold + 75 Enchanted Scale via Quest 5294 + 100 Dragon Claw in /dragontown -> Buy -> Rank 10)
        if (!RunBracket50DragonslayerGeneral(core))
            return false;

        // 4. Burning Blade (+15% All Damage weapon from Diabolical Warlord in /lostruinswar)
        if (!RunBracket50BurningBlade(core))
            return false;

        // 8. Approved Bracket 50 Dailies (Unlock "A Loyal Follower" 2084 -> Mine Crafting 2091 -> ShadowScythe General 3828/3827)
        if (!_startupBracket50DailiesDone && !RunBracket50ApprovedDailies())
            return false;

        return Army.SyncArmy("STEP2B_COMPLETE");
    }

    private bool RunBracket50ScarletSorceress(CoreBots core)
    {
        bool HasScarletSorceress() => HasClassInInventory("Scarlet Sorceress");
        bool HasScarletSorceressRank10() =>
            HasScarletSorceress() && HasRank10Class("Scarlet Sorceress");

        // 2a. Coordinated ShatterGlassMaze (/hedgemaze, Quests 5298-5313)
        if (!RunCoordinatedShatterGlassMaze(HasScarletSorceress))
            return false;

        // 2b. Coordinated TowerOfMirrors (/towerofmirrors, Quests 5314-5332)
        if (!RunCoordinatedTowerOfMirrors(HasScarletSorceress))
            return false;

        // 2c. Drop Blood Sorceress (ItemID 36298) from Scarletta in /towerofmirrors
        if (!RunBracket50DropBloodSorceress(HasScarletSorceress, core))
            return false;

        // 2d. Upgrade Blood Sorceress (36298) -> Scarlet Sorceress (42992) via Quest 6236
        // Wiki / Server requirements:
        // 1) Blood Sorceress drops at EnhancementLevel == 0 (unenhanced) and iQty == 0 on the server,
        //    even though the Flash client sets bloodSorc.Quantity == 1 in memory upon pickup.
        //    Therefore, checking Quantity < 1 is a trap; we must check Quantity <= 1 (or fallback to Rank 10 if 1 CP turn-in is rejected).
        // 2) Blood Sorceress MUST be unequipped when turning in Quest 6236 (the quest consumes it).
        // 2d. Rank Blood Sorceress to Rank 10 when Scarlet Sorceress is not yet owned (Quest 6236 requires Rank 10 Blood Sorceress)
        if (!RunBracket50RankBloodSorceress(HasScarletSorceress))
            return false;

        // 2e. Upgrade Blood Sorceress (ID 36298) -> Scarlet Sorceress (ID 42992) via Quest 6236 (Drop the Blood Sorceress)
        // Note: Quest 6236 consumes Blood Sorceress (36298) on turn-in, so Blood Sorceress MUST be unequipped first.
        if (!RunBracket50UpgradeToScarletSorceress(HasScarletSorceress, core))
            return false;

        // 2f. Rank Scarlet Sorceress to 10 & SetClass
        if (!RunBracket50RankScarletSorceress(HasScarletSorceressRank10))
            return false;

        return true;
    }

    private bool RunBracket50DropBloodSorceress(Func<bool> HasScarletSorceress, CoreBots core)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET50_SS_BLOOD_DROP",
                () => HasScarletSorceress() || HasClassInInventory(36298),
                () =>
                {
                    if (HasScarletSorceress() || HasClassInInventory(36298))
                        return;

                    core.Logger("Level 50: Farming Blood Sorceress drop from Scarletta");
                    core.AddDrop(36298, 42992);
                    SetClass(ClassType.Solo);
                    core.KillMonster(
                        "towerofmirrors",
                        "r16",
                        "Top",
                        "Scarletta",
                        "Blood Sorceress",
                        isTemp: false
                    );
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Scarletta");
                }
            )
        )
            return false;

        return true;
    }

    private bool RunBracket50RankBloodSorceress(Func<bool> HasScarletSorceress)
    {
        bool HasBloodSorceressReadyFor6236() =>
            HasScarletSorceress() || (HasClassInInventory(36298) && HasRank10Class("Blood Sorceress"));

        if (
            !RunCooperativeObjective(
                "BRACKET50_SS_BLOOD_RANK_10",
                HasBloodSorceressReadyFor6236,
                () =>
                {
                    if (HasBloodSorceressReadyFor6236() || !HasClassInInventory(36298))
                        return;

                    RankUpClassForArmy("Blood Sorceress");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunBracket50UpgradeToScarletSorceress(Func<bool> HasScarletSorceress, CoreBots core)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET50_SS_UPGRADE_6236",
                HasScarletSorceress,
                () =>
                {
                    if (HasScarletSorceress())
                        return;

                    if (!HasClassInInventory(36298))
                        return;

                    core.AddDrop(42992);

                    if (!HasRank10Class("Blood Sorceress"))
                        RankUpClassForArmy("Blood Sorceress");

                    bool WearingBloodSorceress() =>
                        Bot.Inventory.IsEquipped("Blood Sorceress")
                        || string.Equals(
                            Bot.Player.CurrentClass?.Name,
                            "Blood Sorceress",
                            StringComparison.OrdinalIgnoreCase
                        );

                    // Ensure Blood Sorceress is UNEQUIPPED before turning in Quest 6236
                    if (WearingBloodSorceress())
                    {
                        SetClass();
                        if (WearingBloodSorceress())
                        {
                            string fallbackClass =
                                new[] { "Master Ranger", "Mage (Rare)", "Mage", "Oracle", "Rogue", "Healer", "Warrior" }
                                    .FirstOrDefault(HasClassInInventory)
                                ?? string.Empty;
                            if (!string.IsNullOrEmpty(fallbackClass))
                            {
                                LeaveCombatRoomForEquipmentChange();
                                core.Equip(fallbackClass);
                                Bot.Wait.ForTrue(() => !Bot.Inventory.IsEquipped("Blood Sorceress"), 20);
                            }
                        }
                    }

                    core.Logger("Level 50: Turning in Quest 6236 for Scarlet Sorceress");
                    core.EnsureAccept(6236);
                    core.EnsureComplete(6236);
                    Bot.Wait.ForPickup(42992);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                },
                maxWorkAttempts: 4
            )
        )
            return false;

        return true;
    }

    private bool RunBracket50RankScarletSorceress(Func<bool> HasScarletSorceressRank10)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET50_SS_RANK_10",
                HasScarletSorceressRank10,
                () =>
                {
                    if (HasScarletSorceressRank10())
                        return;

                    RankUpClassForArmy("Scarlet Sorceress");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;
        SetClass();

        return true;
    }

    private bool RunBracket50DragonslayerGeneral(CoreBots core)
    {
        bool HasDSG() => HasClassInInventory(35996);
        bool HasDSGRank10() => HasDSG() && HasRank10Class("Dragonslayer General");

        // 3a. 30,000 Gold for Dragonslayer General
        if (!RunBracket50DSGGold(HasDSG))
            return false;

        // 3b. Farm 75 Enchanted Scale (Quest 5294) & 100 Dragon Claw from Tempest Dracolich in /dragontown
        if (!RunBracket50DSGScalesAndClaws(HasDSG, core))
            return false;

        // 3c. Buy Dragonslayer General
        if (!RunBracket50BuyDSG(HasDSG, core))
            return false;

        // 3d. Rank Dragonslayer General to 10 & SetClass
        if (!RunBracket50RankDSG(HasDSGRank10))
            return false;

        return true;
    }

    private bool RunBracket50DSGGold(Func<bool> HasDSG)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET50_DSG_GOLD",
                () => HasDSG() || Bot.Player.Gold >= 30000,
                () =>
                {
                    if (HasDSG() || Bot.Player.Gold >= 30000)
                        return;

                    SetClass(ClassType.Farm);
                    Farm.Gold(30000);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, compositionType: ClassType.Farm);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunBracket50DSGScalesAndClaws(Func<bool> HasDSG, CoreBots core)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET50_DSG_MATS",
                () =>
                    HasDSG()
                    || (
                        core.CheckInventory("Enchanted Scale", 75)
                        && core.CheckInventory("Dragon Claw", 100)
                    ),
                () =>
                {
                    if (
                        HasDSG()
                        || (
                            core.CheckInventory("Enchanted Scale", 75)
                            && core.CheckInventory("Dragon Claw", 100)
                        )
                    )
                        return;

                    // Quest 5294 requires Dragonslayer Rank 10 in inventory
                    core.Logger(
                        "Level 50: Farming Enchanted Scale (75) & Dragon Claw (100) for Dragonslayer General"
                    );
                    core.AddDrop("Enchanted Scale", "Dragon Claw");
                    SetClass(ClassType.Farm);
                    try
                    {
                        core.RegisterQuests(5294);
                        while (
                            !Bot.ShouldExit
                            && (
                                !core.CheckInventory("Enchanted Scale", 75)
                                || !core.CheckInventory("Dragon Claw", 100)
                            )
                        )
                        {
                            core.KillMonster(
                                "dragontown",
                                "r4",
                                "Right",
                                "Tempest Dracolich",
                                log: false
                            );
                        }
                    }
                    finally
                    {
                        core.CancelRegisteredQuests();
                    }
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Tempest Dracolich", compositionType: ClassType.Farm);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunBracket50BuyDSG(Func<bool> HasDSG, CoreBots core)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET50_DSG_BUY",
                HasDSG,
                () =>
                {
                    if (HasDSG())
                        return;

                    core.Logger("Level 50: Buying Dragonslayer General");
                    LeaveCombatRoomForEquipmentChange();
                    core.BuyItem("dragontown", 1286, 35996, shopItemID: 3937);
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        return true;
    }

    private bool RunBracket50RankDSG(Func<bool> HasDSGRank10)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET50_DSG_RANK_10",
                HasDSGRank10,
                () =>
                {
                    if (HasDSGRank10())
                        return;

                    RankUpClassForArmy("Dragonslayer General");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;
        SetClass();

        return true;
    }

    private bool RunBracket50BurningBlade(CoreBots core)
    {
        bool HasBurningBladeOrBetter() => HasOwnedBoostWeaponAtLeast(0.15);

        if (
            !RunCooperativeObjective(
                "BRACKET50_BURNING_BLADE",
                HasBurningBladeOrBetter,
                () =>
                {
                    if (HasBurningBladeOrBetter())
                        return;

                    core.Logger("Level 50: Farming Burning Blade (+15% All Damage) from Diabolical Warlord");
                    core.AddDrop("Burning Blade");
                    PrepareCombatLoadoutForArmy(ClassType.Solo, "lostruinswar");
                    core.KillMonster(
                        "lostruinswar",
                        "r7",
                        "Left",
                        "Diabolical Warlord",
                        "Burning Blade",
                        isTemp: false
                    );
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Diabolical Warlord");
                },
                prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Solo, "lostruinswar")
            )
        )
            return false;

        if (!SyncBoostGearForArmy("BRACKET50_BURNING_BLADE_EQUIP"))
            return false;

        return true;
    }

    private bool RunCoordinatedShatterGlassMaze(Func<bool> skipCondition)
    {
        CoreBots core = CoreBots.Instance;
        if (
            Army.AllPlayersSatisfy(
                "SKIP_HEDGEMAZE_STORY",
                () =>
                    skipCondition()
                    || core.isCompletedBefore(5332, log: false)
                    || core.isCompletedBefore(5313, log: false)
            )
        )
            return true;

        core.EnsureLoad(Enumerable.Range(5298, 16).ToArray());

        bool IsHedgeQuestDone(int questId) =>
            skipCondition()
            || core.isCompletedBefore(5332, log: false)
            || core.isCompletedBefore(5313, log: false)
            || core.isCompletedBefore(questId, log: false);

        // /hedgemaze does not fit the whole Army: detect the map cap and split rooms
        // (without it all 7 accounts joined one room and overflowed at random).
        bool RunHedgeMazeObjective(
            string objectiveName,
            Func<bool> isComplete,
            Action doWork,
            Action<int, string> help,
            int maxWorkAttempts = 0
        ) => RunSubgroupCooperativeObjective(0, objectiveName, isComplete, doWork, help, maxWorkAttempts, targetMap: "hedgemaze");

        // Quest 5298: Find the Hedge Maze
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5298",
                () => IsHedgeQuestDone(5298),
                () =>
                {
                    if (IsHedgeQuestDone(5298))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5298);
                    core.GetMapItem(4678, 1, "hedgemaze");
                    core.HuntMonster(
                        "hedgemaze",
                        "Knight's Reflection",
                        "Knight's Reflection Dispersed",
                        1
                    );
                    core.EnsureComplete(5298);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Knight's Reflection", compositionType: ClassType.Farm, targetMap: "hedgemaze");
                }
            )
        )
            return false;

        // Quest 5299: Clear the Hedges
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5299",
                () => IsHedgeQuestDone(5299),
                () =>
                {
                    if (IsHedgeQuestDone(5299))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5299);
                    core.HuntMonster("hedgemaze", "Mirrored Shard", "Mirror Shard Slain", 4);
                    core.HuntMonsterMapID("hedgemaze", 48, "Hedge Goblin Slain", 4);
                    core.HuntMonsterMapID("hedgemaze", 20, "Minotaur Slain", 3);
                    Story.MapItemQuest(5299, "hedgemaze", 4679);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, compositionType: ClassType.Farm, targetMap: "hedgemaze");
                }
            )
        )
            return false;

        // Quest 5300: Un-Mirror the Knights
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5300",
                () => IsHedgeQuestDone(5300),
                () =>
                {
                    if (IsHedgeQuestDone(5300))
                        return;

                    SetClass(ClassType.Farm);
                    Story.KillQuest(5300, "hedgemaze", "Knight's Reflection");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Knight's Reflection", compositionType: ClassType.Farm, targetMap: "hedgemaze");
                }
            )
        )
            return false;

        // Quest 5301: Find the Goblin Camp
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5301",
                () => IsHedgeQuestDone(5301),
                () =>
                {
                    if (IsHedgeQuestDone(5301))
                        return;

                    Story.MapItemQuest(5301, "hedgemaze", 4680);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        // Quest 5302:Wait, Those Aren't Redcaps!
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5302",
                () => IsHedgeQuestDone(5302),
                () =>
                {
                    if (IsHedgeQuestDone(5302))
                        return;

                    SetClass(ClassType.Farm);
                    Story.KillQuest(5302, "hedgemaze", "Hedge Goblin");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Hedge Goblin", compositionType: ClassType.Farm, targetMap: "hedgemaze");
                }
            )
        )
            return false;

        // Quest 5303: Pick the Glass Flowers
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5303",
                () => IsHedgeQuestDone(5303),
                () =>
                {
                    if (IsHedgeQuestDone(5303))
                        return;

                    Story.MapItemQuest(5303, "hedgemaze", 4681, 12);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        // Quest 5304: Polish the Mirror Shards
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5304",
                () => IsHedgeQuestDone(5304),
                () =>
                {
                    if (IsHedgeQuestDone(5304))
                        return;

                    SetClass(ClassType.Farm);
                    Story.KillQuest(5304, "hedgemaze", "Mirrored Shard");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Mirrored Shard", compositionType: ClassType.Farm, targetMap: "hedgemaze");
                }
            )
        )
            return false;

        // Quest 5305: Hone the Guerilla Tactic
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5305",
                () => IsHedgeQuestDone(5305),
                () =>
                {
                    if (IsHedgeQuestDone(5305))
                        return;

                    Story.MapItemQuest(5305, "hedgemaze", 4682);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        // Quest 5306: Slay the Minotaur Prime (Boss)
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5306_MINOTAUR_PRIME",
                () => IsHedgeQuestDone(5306),
                () =>
                {
                    if (IsHedgeQuestDone(5306))
                        return;

                    SetClass(ClassType.Solo);
                    Story.KillQuest(5306, "hedgemaze", "Minotaur Prime");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Minotaur Prime", targetMap: "hedgemaze");
                }
            )
        )
            return false;

        // Quests 5307, 5308, 5309: MapItems 4683, 4684, 4685 x5
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5307_5309",
                () => IsHedgeQuestDone(5309),
                () =>
                {
                    if (IsHedgeQuestDone(5309))
                        return;

                    if (!IsHedgeQuestDone(5307))
                        Story.MapItemQuest(5307, "hedgemaze", 4683);
                    if (!IsHedgeQuestDone(5308))
                        Story.MapItemQuest(5308, "hedgemaze", 4684);
                    if (!IsHedgeQuestDone(5309))
                        Story.MapItemQuest(5309, "hedgemaze", 4685, 5);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        // Quest 5310: Defend the Maze
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5310",
                () => IsHedgeQuestDone(5310),
                () =>
                {
                    if (IsHedgeQuestDone(5310))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5310);
                    core.KillMonster("hedgemaze", "r21", "Right", "*", "Maze Monster Killed", 8);
                    core.EnsureComplete(5310);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, compositionType: ClassType.Farm, targetMap: "hedgemaze");
                }
            )
        )
            return false;

        // Quest 5311: Find the Center
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5311",
                () => IsHedgeQuestDone(5311),
                () =>
                {
                    if (IsHedgeQuestDone(5311))
                        return;

                    Story.MapItemQuest(5311, "hedgemaze", 4686);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        // Quest 5312: Shattered Knight (54.3k HP Boss)
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5312_SHATTERED_KNIGHT",
                () => IsHedgeQuestDone(5312),
                () =>
                {
                    if (IsHedgeQuestDone(5312))
                        return;

                    SetClass(ClassType.Solo);
                    Story.KillQuest(5312, "hedgemaze", "Shattered Knight");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Shattered Knight", targetMap: "hedgemaze");
                }
            )
        )
            return false;

        // Quest 5313: Resurrected Minotaur (79.1k HP Boss)
        if (
            !RunHedgeMazeObjective(
                "BRACKET50_HEDGEMAZE_5313_RESURRECTED_MINOTAUR",
                () => IsHedgeQuestDone(5313),
                () =>
                {
                    if (IsHedgeQuestDone(5313))
                        return;

                    SetClass(ClassType.Solo);
                    Story.KillQuest(5313, "hedgemaze", "Resurrected Minotaur");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Resurrected Minotaur", targetMap: "hedgemaze");
                }
            )
        )
            return false;

        return !Bot.ShouldExit;
    }

    private bool RunCoordinatedTowerOfMirrors(Func<bool> skipCondition)
    {
        CoreBots core = CoreBots.Instance;
        if (
            Army.AllPlayersSatisfy(
                "SKIP_TOWER_OF_MIRRORS_STORY",
                () => skipCondition() || core.isCompletedBefore(5332, log: false)
            )
        )
            return true;

        core.EnsureLoad(Enumerable.Range(5314, 19).ToArray());

        bool IsTowerQuestDone(int questId) =>
            skipCondition()
            || core.isCompletedBefore(5332, log: false)
            || core.isCompletedBefore(questId, log: false);

        // Same as Hedge Maze: split rooms by the real /towerofmirrors cap.
        bool RunTowerObjective(
            string objectiveName,
            Func<bool> isComplete,
            Action doWork,
            Action<int, string> help,
            int maxWorkAttempts = 0
        ) => RunSubgroupCooperativeObjective(0, objectiveName, isComplete, doWork, help, maxWorkAttempts, targetMap: "towerofmirrors");

        // Quest 5314: Drink Me
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5314_DRINK_ME",
                () => IsTowerQuestDone(5314),
                () =>
                {
                    if (IsTowerQuestDone(5314))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5314);
                    core.HuntMonster("towerofmirrors", "Glassgoyle", "Glass Powder", 8);
                    core.HuntMonster("towerofmirrors", "Glass Serpent", "Reflective Venom", 4);
                    core.EnsureComplete(5314);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, compositionType: ClassType.Farm, targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5315: The Key To Success
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5315_KEY_SUCCESS",
                () => IsTowerQuestDone(5315),
                () =>
                {
                    if (IsTowerQuestDone(5315))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5315);
                    core.GetMapItems(new[] { (4691, 1), (4692, 1) }, "towerofmirrors");
                    core.HuntMonster("towerofmirrors", "Silver Elemental", "Mirror Key", 1);
                    core.EnsureComplete(5315);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Silver Elemental", compositionType: ClassType.Farm, targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5316: Phanatics
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5316_PHANATICS",
                () => IsTowerQuestDone(5316),
                () =>
                {
                    if (IsTowerQuestDone(5316))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5316);
                    core.HuntMonster("towerofmirrors", "Phans", "Mosh Past the Phans", 8);
                    core.HuntMonster("towerofmirrors", "Phans", "Backstage Pass", 1);
                    core.EnsureComplete(5316);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Phans", compositionType: ClassType.Farm, targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5317: But I Have A Backstage Pass! (Boss: Lathannos the Reversed, MapID 36)
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5317_LATHANNOS",
                () => IsTowerQuestDone(5317),
                () =>
                {
                    if (IsTowerQuestDone(5317))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(5317);
                    core.HuntMonsterMapID(
                        "towerofmirrors",
                        36,
                        "Lathannos the Reversed Defeated"
                    );
                    core.EnsureComplete(5317);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "36", targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5318: True Love
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5318_TRUE_LOVE",
                () => IsTowerQuestDone(5318),
                () =>
                {
                    if (IsTowerQuestDone(5318))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5318);
                    core.GetMapItems(new[] { (4687, 1), (4693, 1) }, "towerofmirrors");
                    core.HuntMonster("towerofmirrors", "Silver Elemental", "Andres' Mirror Key", 1);
                    core.EnsureComplete(5318);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Silver Elemental", compositionType: ClassType.Farm, targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5319: Turn to the Left
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5319_TURN_LEFT",
                () => IsTowerQuestDone(5319),
                () =>
                {
                    if (IsTowerQuestDone(5319))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5319);
                    core.HuntMonster("towerofmirrors", "Runway Wraith", "Runway Wraith Defeated", 6);
                    core.HuntMonster("towerofmirrors", "Runway Wraith", "Avant-Garde Footwear", 1);
                    core.HuntMonster("towerofmirrors", "Runway Wraith", "Retro Wig", 1);
                    core.HuntMonster(
                        "towerofmirrors",
                        "Runway Wraith",
                        "Someone's Wearable Art Project",
                        1
                    );
                    core.EnsureComplete(5319);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Runway Wraith", compositionType: ClassType.Farm, targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5320: Now Turn to the Right (Boss: Lukrisio the Buffed, MapID 40)
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5320_LUKRISIO",
                () => IsTowerQuestDone(5320),
                () =>
                {
                    if (IsTowerQuestDone(5320))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(5320);
                    core.HuntMonsterMapID("towerofmirrors", 40, "Lukrisio the Buffed Defeated");
                    core.EnsureComplete(5320);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "40", targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5321: Or Maybe THIS Is True Love
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5321_MAYBE_TRUE_LOVE",
                () => IsTowerQuestDone(5321),
                () =>
                {
                    if (IsTowerQuestDone(5321))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5321);
                    core.GetMapItems(new[] { (4688, 1), (4694, 1) }, "towerofmirrors");
                    core.HuntMonster(
                        "towerofmirrors",
                        "Silver Elemental",
                        "Gisele's Mirror Key",
                        1
                    );
                    core.EnsureComplete(5321);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Silver Elemental", compositionType: ClassType.Farm, targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5322: Those Harpies!
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5322_HARPIES",
                () => IsTowerQuestDone(5322),
                () =>
                {
                    if (IsTowerQuestDone(5322))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5322);
                    core.HuntMonster("towerofmirrors", "Pageant Mom", "Pageant Mom Defeated", 8);
                    core.HuntMonster("towerofmirrors", "Pageant Mom", "Pageant Sash", 1);
                    core.EnsureComplete(5322);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Pageant Mom", compositionType: ClassType.Farm, targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5323: Drink your Go-Go Juice (Boss: Mendeskar the Smudged, MapID 45)
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5323_MENDESKAR",
                () => IsTowerQuestDone(5323),
                () =>
                {
                    if (IsTowerQuestDone(5323))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(5323);
                    core.HuntMonsterMapID("towerofmirrors", 45, "Mendeskar the Smudged Defeated");
                    core.EnsureComplete(5323);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "45", targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5324: Oh Sure, Why Not
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5324_SURE_WHY_NOT",
                () => IsTowerQuestDone(5324),
                () =>
                {
                    if (IsTowerQuestDone(5324))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5324);
                    core.GetMapItems(new[] { (4689, 1), (4695, 1) }, "towerofmirrors");
                    core.HuntMonster(
                        "towerofmirrors",
                        "Silver Elemental",
                        "Emilia's Mirror Key",
                        1
                    );
                    core.EnsureComplete(5324);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Silver Elemental", compositionType: ClassType.Farm, targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5325: Behind the Scenes
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5325_BEHIND_SCENES",
                () => IsTowerQuestDone(5325),
                () =>
                {
                    if (IsTowerQuestDone(5325))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5325);
                    core.HuntMonster("towerofmirrors", "Stage Tech", "Stage Tech Defeated", 9);
                    core.HuntMonster("towerofmirrors", "Stage Tech", "Rope Ladder");
                    core.EnsureComplete(5325);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Stage Tech", compositionType: ClassType.Farm, targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5326: In the Spotlight (Boss: Atticus the Warped, MapID 49)
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5326_ATTICUS",
                () => IsTowerQuestDone(5326),
                () =>
                {
                    if (IsTowerQuestDone(5326))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(5326);
                    core.HuntMonsterMapID("towerofmirrors", 49, "Atticus the Warped Defeated");
                    core.EnsureComplete(5326);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "49", targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5327: Oh, I Give Up
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5327_I_GIVE_UP",
                () => IsTowerQuestDone(5327),
                () =>
                {
                    if (IsTowerQuestDone(5327))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5327);
                    core.GetMapItems(new[] { (4690, 1), (4696, 1) }, "towerofmirrors");
                    core.HuntMonster("towerofmirrors", "Silver Elemental", "Dora's Mirror Key", 1);
                    core.EnsureComplete(5327);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Silver Elemental", compositionType: ClassType.Farm, targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5328: We Gotta Wendi-GO
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5328_WENDIGO",
                () => IsTowerQuestDone(5328),
                () =>
                {
                    if (IsTowerQuestDone(5328))
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5328);
                    core.HuntMonster("towerofmirrors", "Sasquatch", "Sasquatches Defeated", 10);
                    core.HuntMonster("towerofmirrors", "Sasquatch", "Tracking Tag", 5);
                    core.EnsureComplete(5328);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Sasquatch", compositionType: ClassType.Farm, targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5329: Kick His- Wait, Did We Already Use That Pun? (Boss: Leofire the Shattered, MapID 52)
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5329_LEOFIRE",
                () => IsTowerQuestDone(5329),
                () =>
                {
                    if (IsTowerQuestDone(5329))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(5329);
                    core.HuntMonsterMapID("towerofmirrors", 52, "Leofire the Shattered Defeated");
                    core.EnsureComplete(5329);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "52", targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5330: Fiend Zoned
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5330_FIEND_ZONED",
                () => IsTowerQuestDone(5330),
                () =>
                {
                    if (IsTowerQuestDone(5330))
                        return;

                    SetClass(ClassType.Farm);
                    Story.KillQuest(5330, "towerofmirrors", "Fervent Suitor");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Fervent Suitor", compositionType: ClassType.Farm, targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        // Quest 5331: Find Scarletta (Cutscene Cut4 -> Jump back to Enter)
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5331_FIND_SCARLETTA",
                () => IsTowerQuestDone(5331),
                () =>
                {
                    if (IsTowerQuestDone(5331))
                        return;

                    Story.MapItemQuest(5331, "towerofmirrors", 4697);
                    Bot.Wait.ForCellChange("Cut4");
                    while (!Bot.ShouldExit && Bot.Player.Cell != "Enter")
                    {
                        core.Jump();
                        core.Sleep();
                    }
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        // Quest 5332: Defeat ... Wait. What? (Final Boss: Scarletta / Groglurk, MapID 32)
        if (
            !RunTowerObjective(
                "BRACKET50_TOWER_5332_GROGLURK",
                () => IsTowerQuestDone(5332),
                () =>
                {
                    if (IsTowerQuestDone(5332))
                        return;

                    core.AddDrop("Blood Sorceress");
                    SetClass(ClassType.Solo);
                    core.EnsureAccept(5332);
                    core.HuntMonsterMapID("towerofmirrors", 32, "Defeat the Groglurk");
                    core.EnsureComplete(5332);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "32", targetMap: "towerofmirrors");
                }
            )
        )
            return false;

        return !Bot.ShouldExit;
    }
    #endregion Step 2B: Bracket 50

    #region Step 2C: Brackets 55, 60, and 65
    /// <summary>
    /// Step 2C (Part 1 - Bracket 55):
    /// 1. Level 55 + SmartEnhance
    /// 2. Blaze Binder (Pyromancer -> 1 CP -> DoomWood REP 10 -> Embersea REP 10 -> Blaze Binder Rank 10)
    /// 3. Cryomancer (Coordinated /frozentower 3907-3937 -> Daily 3966/3965 -> Buy & Rank 10 if 84x tokens reached)
    /// 4. Arachnomancer (Coordinated /twilightedge 3428 + /weaverwar 3429-3439 -> Ravenloss REP 10 -> Buy & Rank 10)
    /// 5. Cape of Awe (+25% CP/EXP/Gold/Rep from Binky in /doomvault)
    /// 6. Approved Bracket 55 Dailies (Seal of Light 3826 & Seal of Darkness 3825)
    /// </summary>
    public bool RunBracket55()
    {
        CoreBots core = CoreBots.Instance;
        ApplyArmyRoomSettings();

        // Entry barrier for Bracket 55
        if (!Army.SyncArmy("STEP2C_55_START"))
            return false;

        if (
            Army.AllPlayersSatisfy(
                "SKIP_STEP2C_55_BRACKET55",
                () =>
                    EvaluateSkipChecks(
                        "SKIP_STEP2C_55_BRACKET55",
                        ("Level>=55", Bot.Player.Level >= 55),
                        ("Blaze Binder", HasClassInInventory("Blaze Binder")),
                        ("Blaze Binder R10", HasRank10Class("Blaze Binder")),
                        ("Cryomancer", HasClassInInventory("Cryomancer")),
                        ("Cryomancer R10", HasRank10Class("Cryomancer")),
                        ("Arachnomancer", HasClassInInventory("Arachnomancer")),
                        ("Arachnomancer R10", HasRank10Class("Arachnomancer")),
                        ("Cape of Awe", core.CheckInventory("Cape of Awe", toInv: false))
                    )
            )
        )
        {
            core.Logger("Army FarmerJoe: Step 2C (Bracket 55) already completed on all accounts - skipping.");
            EnsureBestStaticBoostGearEquipped();
            return Army.SyncArmy("STEP2C_55_COMPLETE") && !Bot.ShouldExit;
        }

        if (!RankCompositionForArmy("STEP2C_55_COMPOSITION_START"))
            return false;
        EnsureBestStaticBoostGearEquipped();

        // 1. Level 55 + post-level-up SmartEnhance
        if (!RunBracketLevelAndEnhance("BRACKET55_LEVEL_55", 55))
            return false;

        // 2. Blaze Binder (Pyromancer -> 1 CP -> DoomWood REP 10 -> Embersea REP 10 -> Blaze Binder Rank 10)
        if (!RunBracket55BlazeBinder(core))
            return false;

        // 3. Cryomancer (Coordinated /frozentower 3907-3937 -> Daily 3966/3965 -> Buy & Rank 10 if acquired)
        if (!RunBracket55Cryomancer(core))
            return false;

        // 4. Arachnomancer (Coordinated /twilightedge 3428 + /weaverwar 3429-3439 -> Ravenloss REP 10 -> Buy & Rank 10)
        if (!RunBracket55Arachnomancer(core))
            return false;

        // 5. Cape of Awe (+25% CP/EXP/Gold/Rep from Binky in /doomvault r5)
        if (!RunBracket55CapeOfAwe())
            return false;

        // 6. Approved Bracket 55 Dailies (Seal of Light 3826 & Seal of Darkness 3825)
        if (!_startupBracket55DailiesDone && !RunBracket55ApprovedDailies())
            return false;

        if (!RankCompositionForArmy("STEP2C_55_COMPOSITION_END"))
            return false;
        return Army.SyncArmy("STEP2C_55_COMPLETE") && !Bot.ShouldExit;
    }

    private bool RunBracket55BlazeBinder(CoreBots core)
    {
        bool HasBB() => HasClassInInventory("Blaze Binder");
        bool HasBBRank10() => HasBB() && HasRank10Class("Blaze Binder");
        bool HasPyro() => HasBB() || HasAnyClassInInventory(12811, 12812) || HasClassInInventory("Pyromancer");
        // Note: When a class is freshly bought/dropped in the current session, the Flash client sets item.Quantity = 1 in memory
        // even though it has 0 Class Points (iQty = 0) on the server. Killing 1 monster awards >= 50 CP, so Quantity > 1 guarantees >= 1 real CP synced on the server.
        bool HasPyro1CP() =>
            HasBB()
            || Bot.Inventory.Items.Any(item =>
                item != null
                && (
                    item.ID == 12811
                    || item.ID == 12812
                    || string.Equals(item.Name?.Trim(), "Pyromancer", StringComparison.OrdinalIgnoreCase)
                )
                && item.Category == ItemCategory.Class
                && item.Quantity > 1
            );

        // 2a. Farm 84x Shurpu Blaze Token from Shurpu Ring Guardian in /xancave
        if (!RunBracket55ShurpuBlazeTokens(HasPyro, core))
            return false;

        // 2b. Buy Pyromancer (ItemID 12812) in /xancave Shop 447 and sell leftover tokens
        if (!RunBracket55BuyPyromancer(HasPyro, core))
            return false;

        // 2c. Ensure Pyromancer has >= 1 Class Point (1 CP) so Firestorm Merge Shop (1140) accepts it
        if (!RunBracket55PyromancerClassPoint(HasPyro1CP, core))
            return false;

        // 2d. DoomWood REP Rank 10 in /shadowfallwar (Garden1, Left, Quests 1151, 1152, 1153)
        if (!RunBracket55DoomWoodRep(HasBB))
            return false;

        // 2e. Embersea REP Rank 10 in /fireforge (Quest 4228, Blazebinder MapID 4)
        if (!RunBracket55EmberseaRep(HasBB))
            return false;

        // 2f. Buy Darkness Sigil, Flame Sigil, and Blaze Binder in /fireforge
        if (!RunBracket55BuyBlazeBinder(HasBB))
            return false;

        // 2g. Rank Blaze Binder to Rank 10 and update SetClass()
        if (!RunBracket55RankBlazeBinder(HasBBRank10, HasBB))
            return false;

        return true;
    }

    private bool RunBracket55ShurpuBlazeTokens(Func<bool> HasPyro, CoreBots core)
    {
        if (
            !RunSubgroupCooperativeObjective(
                4,
                "BRACKET55_BB_PYRO_TOKENS",
                () => HasPyro() || core.CheckInventory("Shurpu Blaze Token", 84, toInv: false),
                () =>
                {
                    if (HasPyro() || core.CheckInventory("Shurpu Blaze Token", 84))
                        return;

                    core.AddDrop("Shurpu Blaze Token");
                    PrepareCombatLoadoutForArmy(ClassType.Solo, "xancave");
                    if (!ShouldSkipMapVerification("xancave") && !JoinMapVerified("xancave"))
                    {
                        core.Logger("Map '/xancave' is currently unavailable for 'BRACKET55_BB_PYRO_TOKENS'.");
                        return;
                    }
                    core.HuntMonster(
                        "xancave",
                        "Shurpu Ring Guardian",
                        "Shurpu Blaze Token",
                        84,
                        isTemp: false
                    );
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Shurpu Ring Guardian", targetMap: "xancave");
                },
                prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Solo, "xancave"),
                targetMap: "xancave"
            )
        )
            return false;

        return true;
    }

    private bool RunBracket55BuyPyromancer(Func<bool> HasPyro, CoreBots core)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET55_BB_PYRO_BUY",
                HasPyro,
                () =>
                {
                    if (HasPyro())
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    core.BuyItem("xancave", 447, 12812, shopItemID: 1278);
                    Bot.Wait.ForItemBuy();
                    if (core.CheckInventory("Shurpu Blaze Token"))
                        core.SellItem("Shurpu Blaze Token", all: true);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        return true;
    }

    private bool RunBracket55PyromancerClassPoint(Func<bool> HasPyro1CP, CoreBots core)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET55_BB_PYRO_1CP",
                HasPyro1CP,
                () =>
                {
                    if (HasPyro1CP())
                        return;

                    if (!Bot.Inventory.IsEquipped("Pyromancer"))
                    {
                        LeaveCombatRoomForEquipmentChange();
                        EnhanceClassForArmyRespectingGearPolicy("Pyromancer", allowFullGearEnhance: false);
                        core.Equip("Pyromancer");
                        Bot.Wait.ForTrue(() => Bot.Inventory.IsEquipped("Pyromancer"), 20);
                    }
                    Bot.Skills.StartAdvanced("Pyromancer", false, ClassUseMode.Base);
                    core.KillMonster("noobshire", "Enter", "Spawn", "*", log: false);
                    SetClass();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*");
                }
            )
        )
            return false;

        return true;
    }

    private bool RunBracket55DoomWoodRep(Func<bool> HasBB)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET55_BB_DOOMWOOD_REP",
                () => HasBB() || Farm.FactionRank("DoomWood") >= 10,
                () =>
                {
                    if (HasBB() || Farm.FactionRank("DoomWood") >= 10)
                        return;

                    EnsureBestStaticBoostGearEquipped(BoostObjective.Rep);
                    SetClass(ClassType.Farm);
                    Farm.DoomWoodREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunBracket55EmberseaRep(Func<bool> HasBB)
    {
        if (
            !RunSubgroupCooperativeObjective(
                4,
                "BRACKET55_BB_EMBERSEA_REP",
                () => HasBB() || Farm.FactionRank("Embersea") >= 10,
                () =>
                {
                    if (HasBB() || Farm.FactionRank("Embersea") >= 10)
                        return;

                    EnsureBestStaticBoostGearEquipped(BoostObjective.Rep);
                    SetClass(ClassType.Farm);
                    Farm.EmberseaREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm);
                },
                targetMap: "fireforge"
            )
        )
            return false;

        return true;
    }

    private bool RunBracket55BuyBlazeBinder(Func<bool> HasBB)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET55_BB_BUY",
                HasBB,
                () =>
                {
                    if (HasBB())
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    if (Bot.Inventory.IsEquipped("Pyromancer"))
                    {
                        SetClass(ClassType.Solo);
                    }

                    Adv.BuyItem("fireforge", 1142, "Darkness Sigil");
                    Adv.BuyItem("fireforge", 1142, "Flame Sigil");
                    Adv.BuyItem("fireforge", 1140, "Blaze Binder");
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        return true;
    }

    private bool RunBracket55RankBlazeBinder(Func<bool> HasBBRank10, Func<bool> HasBB)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET55_BB_RANK_10",
                HasBBRank10,
                () =>
                {
                    if (!HasBB())
                        return;

                    if (!HasBBRank10())
                        RankUpClassForArmy("Blaze Binder");

                    SetClass();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunBracket55Cryomancer(CoreBots core)
    {
        bool HasCryoAnywhere() => core.CheckInventory("Cryomancer", toInv: false);
        bool HasCryo() => HasClassInInventory("Cryomancer");
        bool HasCryoRank10() => HasCryo() && HasRank10Class("Cryomancer");
        bool cryoDailyAvailable =
            !HasCryoAnywhere()
            && (
                CanRunPeriodicQuest(3966)
                || (core.IsMember && CanRunPeriodicQuest(3965))
                || core.CheckInventory("Glacera Ice Token", 84, toInv: false)
            );
        bool IsCryoDailyDone() =>
            !cryoDailyAvailable
            || HasCryoAnywhere()
            || (
                Bot.Quests.IsDailyComplete(3966)
                && (!core.IsMember || Bot.Quests.IsDailyComplete(3965))
                && !core.CheckInventory("Glacera Ice Token", 84, toInv: false)
            );

        ApplySubgroupRoomSettings(4);
        try
        {
            if (!RunCoordinatedFrozenTower(HasCryoAnywhere))
                return false;
        }
        finally
        {
            ApplyArmyRoomSettings();
        }

        if (
            !RunSubgroupCooperativeObjective(
                4,
                "BRACKET55_CRYO_DAILY",
                IsCryoDailyDone,
                () =>
                {
                    if (IsCryoDailyDone())
                        return;

                    UnbankIfOwned("Glacera Ice Token");
                    if (!HasCryoAnywhere() && core.CheckInventory("Glacera Ice Token", 84))
                    {
                        LeaveCombatRoomForEquipmentChange();
                        core.BuyItem("frozenruins", 1056, 27525, shopItemID: 2603, index: 1);
                        Bot.Wait.ForItemBuy();
                    }

                    if (!HasCryoAnywhere())
                    {
                        SetClass(ClassType.Farm);
                        Daily.Cryomancer();

                        if (!HasCryoAnywhere() && core.CheckInventory("Glacera Ice Token", 84, toInv: false))
                        {
                            UnbankIfOwned("Glacera Ice Token");
                            LeaveCombatRoomForEquipmentChange();
                            core.BuyItem("frozenruins", 1056, 27525, shopItemID: 2603, index: 1);
                            Bot.Wait.ForItemBuy();
                        }
                    }

                    BankIfPresent("Glacera Ice Token");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frost Invader", compositionType: ClassType.Farm);
                },
                targetMap: "frozentower"
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET55_CRYO_RANK_10",
                () => !HasCryo() || HasCryoRank10(),
                () =>
                {
                    if (!HasCryo())
                        return;

                    if (!HasCryoRank10())
                        RankUpClassForArmy("Cryomancer");

                    SetClass();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunBracket55Arachnomancer(CoreBots core)
    {
        bool HasArach() => HasClassInInventory("Arachnomancer");
        bool HasArachRank10() => HasArach() && HasRank10Class("Arachnomancer");
        bool IsWeaverWarDone() =>
            HasArach() || Farm.FactionRank("Ravenloss") >= 10 || core.isCompletedBefore(3439, log: false);

        if (!RunCoordinatedWeaverWar(IsWeaverWarDone))
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET55_ARACH_RAVENLOSS_REP",
                () => HasArach() || Farm.FactionRank("Ravenloss") >= 10,
                () =>
                {
                    if (HasArach() || Farm.FactionRank("Ravenloss") >= 10)
                        return;

                    SetClass(ClassType.Farm);
                    Farm.RavenlossREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "ChaosWeaver Mage", compositionType: ClassType.Farm);
                }
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET55_ARACH_BUY",
                HasArach,
                () =>
                {
                    if (HasArach())
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    core.BuyItem("ravenloss", 850, "Arachnomancer", shopItemID: 14837);
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET55_ARACH_RANK_10",
                HasArachRank10,
                () =>
                {
                    if (!HasArach())
                        return;

                    if (!HasArachRank10())
                        RankUpClassForArmy("Arachnomancer");

                    SetClass();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        return true;
    }

    /// <summary>
    /// Coordinates /frozentower Quests 3907-3937 (Slot 185, Value 1..31) for Cryomancer and Glacera Story.
    /// </summary>
    private bool RunCoordinatedFrozenTower(Func<bool> skipCondition)
    {
        CoreBots core = CoreBots.Instance;
        if (
            Army.AllPlayersSatisfy(
                "SKIP_FROZEN_TOWER_STORY",
                () => skipCondition() || core.isCompletedBefore(3937, log: false)
            )
        )
            return true;

        core.EnsureLoad(Enumerable.Range(3907, 31).ToArray());

        bool IsFTQuestDone(int questId) =>
            skipCondition() || core.isCompletedBefore(3937, log: false) || core.isCompletedBefore(questId, log: false);

        // 3907: Seek the Tower
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3907",
                () => IsFTQuestDone(3907),
                () =>
                {
                    if (IsFTQuestDone(3907))
                        return;
                    Story.MapItemQuest(3907, "frozentower", 3022);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3,
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3908: A n-Ice Beginning
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3908",
                () => IsFTQuestDone(3908),
                () =>
                {
                    if (IsFTQuestDone(3908))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3908, "frozentower", "Polar Elemental");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Polar Elemental", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3909: Search for Syrrus
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3909",
                () => IsFTQuestDone(3909),
                () =>
                {
                    if (IsFTQuestDone(3909))
                        return;
                    Story.MapItemQuest(3909, "frozentower", 3019);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3,
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3910: Building the Base
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3910",
                () => IsFTQuestDone(3910),
                () =>
                {
                    if (IsFTQuestDone(3910))
                        return;
                    Story.MapItemQuest(3910, "frozentower", 3004, 13);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3,
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3911: Refugee Roundup
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3911",
                () => IsFTQuestDone(3911),
                () =>
                {
                    if (IsFTQuestDone(3911))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(3911);
                    core.HuntMonster("frozentower", "Frostwyrm", "Refugee Saved", 7);
                    core.EnsureComplete(3911);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frostwyrm", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3912: Retrieve the Water Starstone
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3912",
                () => IsFTQuestDone(3912),
                () =>
                {
                    if (IsFTQuestDone(3912))
                        return;
                    SetClass(ClassType.Solo);
                    Story.KillQuest(3912, "frozentower", "FrostDeep Dweller");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "FrostDeep Dweller"),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3913: Magical Attraction
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3913",
                () => IsFTQuestDone(3913),
                () =>
                {
                    if (IsFTQuestDone(3913))
                        return;
                    Story.MapItemQuest(3913, "frozentower", 3005, 13);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3,
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3914: Frozen Blood
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3914",
                () => IsFTQuestDone(3914),
                () =>
                {
                    if (IsFTQuestDone(3914))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3914, "frozentower", "Twisted Ice");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Twisted Ice", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3915: Retrieve the Fire Starstone
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3915",
                () => IsFTQuestDone(3915),
                () =>
                {
                    if (IsFTQuestDone(3915))
                        return;
                    Story.MapItemQuest(3915, "frozentower", 3006);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3,
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3916: Defend the Tower!
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3916",
                () => IsFTQuestDone(3916),
                () =>
                {
                    if (IsFTQuestDone(3916))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3916, "frozentower", "Polar Elemental");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Polar Elemental", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3917: Refugee Rescue Run
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3917",
                () => IsFTQuestDone(3917),
                () =>
                {
                    if (IsFTQuestDone(3917))
                        return;
                    Story.MapItemQuest(3917, "frozentower", 3007, 6);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3,
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3918: Retrieve the Earth Starstone
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3918",
                () => IsFTQuestDone(3918),
                () =>
                {
                    if (IsFTQuestDone(3918))
                        return;
                    Story.MapItemQuest(3918, "frozentower", 3013);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3,
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3919: Polar Penetration and Progress
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3919",
                () => IsFTQuestDone(3919),
                () =>
                {
                    if (IsFTQuestDone(3919))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(3919);
                    core.GetMapItem(3008, 6, "frozentower");
                    core.HuntMonster("frozentower", "Polar Elemental", "Ice Sample", 6);
                    core.EnsureComplete(3919);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Polar Elemental", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3920: Save the Astronomer Apprentice
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3920",
                () => IsFTQuestDone(3920),
                () =>
                {
                    if (IsFTQuestDone(3920))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(3920);
                    core.GetMapItem(3020, 1, "frozentower");
                    core.HuntMonster("frozentower", "Polar Elemental", "Polar Elemental Guard Defeated", 4);
                    core.HuntMonster("frozentower", "Ice Wolf", "Ice Wolf Guard Defeated", 5);
                    core.EnsureComplete(3920);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3921: Glacial Elixir
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3921",
                () => IsFTQuestDone(3921),
                () =>
                {
                    if (IsFTQuestDone(3921))
                        return;
                    SetClass(ClassType.Solo);
                    core.EnsureAccept(3921);
                    core.GetMapItem(3017, 6, "frozentower");
                    core.HuntMonster("frozentower", "FrostDeep Dweller", "FrostDeep Venom", 1);
                    core.EnsureComplete(3921);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "FrostDeep Dweller"),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3922: Retrieve the Energy Starstone
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3922",
                () => IsFTQuestDone(3922),
                () =>
                {
                    if (IsFTQuestDone(3922))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3922, "frozentower", "Polar Elemental");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Polar Elemental", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3923: Marking the Future
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3923",
                () => IsFTQuestDone(3923),
                () =>
                {
                    if (IsFTQuestDone(3923))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3923, "frozentower", "Frostwyrm");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frostwyrm", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3924: Glacial Shift
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3924",
                () => IsFTQuestDone(3924),
                () =>
                {
                    if (IsFTQuestDone(3924))
                        return;
                    Story.MapItemQuest(3924, "frozentower", 3009, 6);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3,
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3925: Divination Draft
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3925",
                () => IsFTQuestDone(3925),
                () =>
                {
                    if (IsFTQuestDone(3925))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(3925);
                    core.GetMapItem(3012, 4, "frozentower");
                    core.GetMapItem(3011, 4, "frozentower");
                    core.HuntMonster("frozentower", "Frostwyrm", "Frozen Tail", 5);
                    core.HuntMonster("frozentower", "Arctic Eel", "Frozen Scale", 5);
                    core.EnsureComplete(3925);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3926: Retrieve the Light StarStone
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3926",
                () => IsFTQuestDone(3926),
                () =>
                {
                    if (IsFTQuestDone(3926))
                        return;
                    Story.MapItemQuest(3926, "frozentower", 3021);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3,
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3927: The Future is Bright
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3927",
                () => IsFTQuestDone(3927),
                () =>
                {
                    if (IsFTQuestDone(3927))
                        return;
                    Story.MapItemQuest(3927, "frozentower", 3014, 7);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3,
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3928: Bled Bone Dry
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3928",
                () => IsFTQuestDone(3928),
                () =>
                {
                    if (IsFTQuestDone(3928))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3928, "frozentower", "Arctic Eel");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Arctic Eel", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3929: Chill of Fear
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3929",
                () => IsFTQuestDone(3929),
                () =>
                {
                    if (IsFTQuestDone(3929))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3929, "frozentower", "Polar Elemental");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Polar Elemental", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3930: Retrieve the Darkness Starstone
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3930",
                () => IsFTQuestDone(3930),
                () =>
                {
                    if (IsFTQuestDone(3930))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3930, "frozentower", "Twisted Ice");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Twisted Ice", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3931: Web of Fear
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3931",
                () => IsFTQuestDone(3931),
                () =>
                {
                    if (IsFTQuestDone(3931))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3931, "frozentower", "Frostwyrm");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frostwyrm", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3932: Frozen in Time
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3932",
                () => IsFTQuestDone(3932),
                () =>
                {
                    if (IsFTQuestDone(3932))
                        return;
                    Story.MapItemQuest(3932, "frozentower", 3016, 13);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3,
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3933: Heart of the Matter
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3933",
                () => IsFTQuestDone(3933),
                () =>
                {
                    if (IsFTQuestDone(3933))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3933, "frozentower", "Ice Wolf");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Ice Wolf", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3934: Retrieve the Wind Starstone (Boss: Rotten Ice, 29,280 HP)
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3934",
                () => IsFTQuestDone(3934),
                () =>
                {
                    if (IsFTQuestDone(3934))
                        return;
                    SetClass(ClassType.Solo);
                    Story.KillQuest(3934, "frozentower", "Rotten Ice");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Rotten Ice"),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3935: Create the Gate
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3935",
                () => IsFTQuestDone(3935),
                () =>
                {
                    if (IsFTQuestDone(3935))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(3935);
                    core.GetMapItem(3018, 13, "frozentower");
                    core.HuntMonster("frozentower", "Ice Wolf", "Blood of the Ice Wolf", 1);
                    core.EnsureComplete(3935);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Ice Wolf", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3936: Drive Back the Invaders
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3936",
                () => IsFTQuestDone(3936),
                () =>
                {
                    if (IsFTQuestDone(3936))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(3936);
                    core.HuntMonster("frozentower", "Frost Invader", "FrostSpawn Invader defeated", 10);
                    core.EnsureComplete(3936);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frost Invader", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        // 3937: Defeat the FrostSpawn Invaders
        if (
            !RunCooperativeObjective(
                "BRACKET55_FT_3937",
                () => IsFTQuestDone(3937),
                () =>
                {
                    if (IsFTQuestDone(3937))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(3937);
                    core.HuntMonster("frozentower", "Frost Fangbeast", "Fangbeasts defeated", 15);
                    core.EnsureComplete(3937);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frost Fangbeast", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("frozentower")
            )
        )
            return false;

        return !Bot.ShouldExit;
    }

    /// <summary>
    /// Coordinates /twilightedge Quest 3428 and /weaverwar Quests 3429-3439 to unlock Quest 3445 (Ravenloss REP).
    /// </summary>
    private bool RunCoordinatedWeaverWar(Func<bool> skipCondition)
    {
        CoreBots core = CoreBots.Instance;

        bool IsWWQuestDone(int questId) =>
            skipCondition() || core.isCompletedBefore(3439, log: false) || core.isCompletedBefore(questId, log: false);

        // 3428: Clear Twilight's Edge
        if (
            !RunCooperativeObjective(
                "BRACKET55_WW_3428",
                () => IsWWQuestDone(3428),
                () =>
                {
                    if (IsWWQuestDone(3428))
                        return;
                    Story.MapItemQuest(3428, "twilightedge", 2577);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3
            )
        )
            return false;

        (int QuestId, int MapItemId, string Cell, string Monster, string TempItem, int Quant)[] weaverQuests =
        {
            (3429, 2578, "s1", "Weaver Queen's Hound", "Weaver Hounds Slain", 6),
            (3430, 2579, "f1", "ChaosWeaver Mage", "Spider Slain", 6),
            (3431, 2580, "d1", "Dread Arysa", "Arysa Slain", 6),
            (3432, 2581, "do1", "Weaver Queen's Hound", "Weaver Hound Slain", 6),
            (3433, 2582, "fr1", "ChaosWeaver Mage", "Weaver Slain", 6),
            (3434, 2583, "n1", "Evolved Dreadspider", "Spider Slain", 6),
            (3435, 2584, "b1", "Dread Arysa", "Arysa Slain", 6),
            (3436, 2585, "g1", "ChaosWeaver Mage", "Weaver Slain", 6),
            (3437, 2586, "sl1", "ChaosWeaver Mage", "Weaver Slain", 6),
            (3438, 2587, "ba1", "Evolved Dreadspider", "Spider Slain", 6),
        };

        foreach (var wq in weaverQuests)
        {
            if (
                !RunCooperativeObjective(
                    $"BRACKET55_WW_{wq.QuestId}",
                    () => IsWWQuestDone(wq.QuestId),
                    () =>
                    {
                        if (IsWWQuestDone(wq.QuestId))
                            return;

                        SetClass(ClassType.Farm);
                        core.EnsureAccept(wq.QuestId);
                        core.GetMapItem(wq.MapItemId, 1, "weaverwar");
                        core.KillMonster("weaverwar", wq.Cell, "Spawn", wq.Monster, wq.TempItem, wq.Quant);
                        core.EnsureComplete(wq.QuestId);
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                        Army.CoordinateFollowAndCombat(targetPlayerName, wq.Monster, compositionType: ClassType.Farm)
                )
            )
                return false;
        }

        // 3439: Save the SoulWeaver (Boss: ChaosWeaver Warrior, 132,840 HP in /twilightedge)
        if (
            !RunCooperativeObjective(
                "BRACKET55_WW_3439_BOSS",
                () => IsWWQuestDone(3439),
                () =>
                {
                    if (IsWWQuestDone(3439))
                        return;

                    SetClass(ClassType.Solo);
                    Story.KillQuest(3439, "twilightedge", "ChaosWeaver Warrior");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "ChaosWeaver Warrior"),
                prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Solo, "twilightedge")
            )
        )
            return false;

        return !Bot.ShouldExit;
    }

    private bool RunBracket55CapeOfAwe(string objectivePrefix = "BRACKET55")
    {
        CoreBots core = CoreBots.Instance;

        bool isGuardian = IsAweGuardian();
        int questId = isGuardian ? 4179 : core.IsMember ? 4178 : 4180;
        int passId = isGuardian ? 29403 : core.IsMember ? 29402 : 29404;
        int passShopItemId = isGuardian ? 18569 : core.IsMember ? 18580 : 18579;
        string passName = isGuardian
            ? "Guardian Awe Pass"
            : core.IsMember
                ? "Legendary Awe Pass"
                : "Armor of Awe Pass";
        string passMap = isGuardian ? "tower" : "museum";
        int passShopId = isGuardian ? 53 : 1130;
        int minRep = isGuardian ? 5 : 10;

        bool HasCapeMaterialOrDone() =>
            HasOwnedCapeOfAweOrBetter()
            || core.CheckInventory("Cape of Awe", toInv: false)
            || core.CheckInventory("Cape Relic", toInv: false)
            || core.CheckInventory("Cape Fragment", toInv: false)
            || core.CheckInventory("Cape Shard", toInv: false);

        // Ensure Blade of Awe prerequisite rank if an account entered Bracket 55 without it.
        if (
            !RunCooperativeObjective(
                $"{objectivePrefix}_COA_REP",
                () =>
                    HasCapeMaterialOrDone()
                    || (
                        Farm.FactionRank("Blade of Awe") >= minRep
                        && (isGuardian || core.CheckInventory(17585, toInv: false))
                    ),
                () =>
                {
                    bool needBladeOfAwe = !isGuardian && !core.CheckInventory(17585, toInv: false);
                    if (
                        HasCapeMaterialOrDone()
                        || (Farm.FactionRank("Blade of Awe") >= minRep && !needBladeOfAwe)
                    )
                        return;

                    SetClass(ClassType.Farm);
                    Farm.BladeofAweREP(minRep, farmBoA: needBladeOfAwe);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Skeletal Viking", compositionType: ClassType.Farm);
                }
            )
        )
            return false;

        // Prep: acquire Awe Pass & accept quest on all pending accounts before entering /doomvault r5.
        if (
            !RunCooperativeObjective(
                $"{objectivePrefix}_COA_PREP",
                () =>
                    HasCapeMaterialOrDone()
                    || (Bot.Quests.IsInProgress(questId) && core.CheckInventory(passId, toInv: true)),
                () =>
                {
                    UnbankIfOwned(passName, "Cape Shard", "Cape Fragment", "Cape Relic", "Cape of Awe");
                    if (HasCapeMaterialOrDone())
                        return;

                    if (!core.CheckInventory(passId, toInv: true))
                    {
                        LeaveCombatRoomForEquipmentChange();
                        Adv.BuyItem(passMap, passShopId, passId, shopItemID: passShopItemId);
                        Bot.Wait.ForItemBuy();
                    }

                    core.AddDrop("Cape Shard", "Cape Fragment", "Cape Relic", "Cape of Awe");
                    core.EnsureAccept(questId);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        // Coordinated Binky fight (/doomvault r5 Left -> Cape Shard, room cap 5 -> subgroup 4).
        ApplySubgroupRoomSettings(4);
        try
        {
            if (
                !RunCooperativeObjective(
                    $"{objectivePrefix}_COA_BINKY",
                    HasCapeMaterialOrDone,
                    () =>
                    {
                        UnbankIfOwned(passName, "Cape Shard", "Cape Fragment", "Cape Relic", "Cape of Awe");
                        if (HasCapeMaterialOrDone())
                            return;

                        ApplyCurrentArmyRoomSettings();
                        core.Logger("Level 55: Farming Cape Shard from Binky in /doomvault (Cape of Awe)");
                        core.AddDrop("Cape Shard", "Cape Fragment");
                        core.EnsureAccept(questId);
                        SetClass(ClassType.Solo);
                        core.KillMonster("doomvault", "r5", "Left", "Binky", "Cape Shard", isTemp: false);
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        ApplyCurrentArmyRoomSettings();
                        Army.CoordinateFollowAndCombat(
                            targetPlayerName,
                            "Binky",
                            compositionType: ClassType.Solo,
                            targetMap: "doomvault"
                        );
                    },
                    maxPlayersPerSubgroup: 4,
                    resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("doomvault"),
                    prepareForCombat: () =>
                    {
                        ApplyCurrentArmyRoomSettings();
                        PrepareCombatLoadoutForArmy(ClassType.Solo, "doomvault");
                    }
                )
            )
                return false;
        }
        finally
        {
            ApplyArmyRoomSettings();
        }

        // Turn in quest -> buy Cape Relic -> buy Cape of Awe -> bank pass.
        if (
            !RunCooperativeObjective(
                $"{objectivePrefix}_COA_BUY",
                HasOwnedCapeOfAweOrBetter,
                () =>
                {
                    if (HasOwnedCapeOfAweOrBetter())
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    UnbankIfOwned(passName, "Cape Shard", "Cape Fragment", "Cape Relic", "Cape of Awe");
                    core.AddDrop("Cape Fragment", "Cape Relic", "Cape of Awe");

                    if (!core.CheckInventory("Cape of Awe", toInv: false))
                    {
                        if (!core.CheckInventory("Cape Relic", toInv: false))
                        {
                            if (!core.CheckInventory("Cape Fragment", toInv: false) && core.CheckInventory("Cape Shard", toInv: false))
                            {
                                core.EnsureComplete(questId);
                                Bot.Wait.ForPickup("Cape Fragment");
                            }

                            if (core.CheckInventory("Cape Fragment", toInv: false))
                            {
                                Adv.BuyItem("museum", 1129, "Cape Relic");
                                Bot.Wait.ForItemBuy();
                            }
                        }

                        if (core.CheckInventory("Cape Relic", toInv: false))
                        {
                            Adv.BuyItem("museum", 1129, "Cape of Awe");
                            Bot.Wait.ForItemBuy();
                        }
                    }

                    BankIfPresent("Legendary Awe Pass", "Guardian Awe Pass", "Armor of Awe Pass");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        return SyncBoostGearForArmy($"{objectivePrefix}_COA_EQUIP");
    }

    /// <summary>
    /// Step 2C (Part 2 - Bracket 60):
    /// 1. Level 60 + SmartEnhance
    /// 2. DragonSoul Shinobi (Coordinated Yokai Story: /shogunwar, /shinringrove, /greenshell, /heiwavalley, /shadowfortress -> 300x Dragon Shinobi Token -> Buy & Rank 10)
    /// 3. Unlock Forge Weapon Enhancement: Lacerate (Quest 8739)
    /// </summary>
    public bool RunBracket60()
    {
        CoreBots core = CoreBots.Instance;
        ApplyArmyRoomSettings();

        // Entry barrier for Bracket 60
        if (!Army.SyncArmy("STEP2C_60_START"))
            return false;

        if (
            Army.AllPlayersSatisfy(
                "SKIP_STEP2C_60_BRACKET60",
                () =>
                    Bot.Player.Level >= 60
                    && (HasClassInInventory(59476) || HasClassInInventory("DragonSoul Shinobi"))
                    && HasRank10Class("DragonSoul Shinobi")
                    && core.isCompletedBefore(8739, log: false)
                    && core.isCompletedBefore(8740, log: false)
            )
        )
        {
            core.Logger("Army FarmerJoe: Step 2C (Bracket 60) already completed on all accounts - skipping.");
            EnsureBestStaticBoostGearEquipped();
            return Army.SyncArmy("STEP2C_60_COMPLETE") && !Bot.ShouldExit;
        }

        if (!RankCompositionForArmy("STEP2C_60_COMPOSITION_START"))
            return false;
        EnsureBestStaticBoostGearEquipped();

        // 1. Level 60 + post-level-up SmartEnhance
        if (!RunBracketLevelAndEnhance("BRACKET60_LEVEL_60", 60))
            return false;

        // 2. DragonSoul Shinobi (ItemID 59476)
        if (!RunBracket60DragonSoulShinobi(core))
            return false;

        // 3. Unlock Forge Weapon Enhancement: Lacerate (Quest 8739)
        if (!RunBracket60ForgeLacerate(core))
            return false;

        // 4. Unlock Forge Weapon Enhancement: Smite (Quest 8740, Level 60)
        if (!RunCoordinatedSmiteForge("BRACKET60_SMITE"))
            return false;

        if (!RankCompositionForArmy("STEP2C_60_COMPOSITION_END"))
            return false;
        return Army.SyncArmy("STEP2C_60_COMPLETE") && !Bot.ShouldExit;
    }

    private bool RunBracket60DragonSoulShinobi(CoreBots core)
    {
        bool HasDSS() =>
            HasClassInInventory(59476) || HasClassInInventory("DragonSoul Shinobi");
        bool HasDSSRank10() => HasRank10Class("DragonSoul Shinobi");

        if (!RunCoordinatedYokaiStory(HasDSS))
            return false;

        // 2a. Farm 300x Dragon Shinobi Token (ItemID 20561) via Quest 7924 from 1st Head of Orochi in /shadowfortress
        if (
            !RunCooperativeObjective(
                "BRACKET60_DSS_TOKENS",
                () => HasDSS() || core.CheckInventory(DragonShinobiTokenId, 300, toInv: false),
                () =>
                {
                    if (HasDSS() || core.CheckInventory(DragonShinobiTokenId, 300))
                        return;

                    core.AddDrop(DragonShinobiTokenId);
                    SetClass(ClassType.Solo);
                    core.FarmingLogger("Dragon Shinobi Token", 300);
                    try
                    {
                        core.RegisterQuests(7924);
                        while (!Bot.ShouldExit && !core.CheckInventory(DragonShinobiTokenId, 300))
                            core.HuntMonster("shadowfortress", "1st Head of Orochi", log: false);
                    }
                    finally
                    {
                        core.CancelRegisteredQuests();
                    }
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "1st Head of Orochi");
                }
            )
        )
            return false;

        // 2b. Buy DragonSoul Shinobi (ItemID 59476) in /shadowfortress Shop 1968
        if (
            !RunCooperativeObjective(
                "BRACKET60_DSS_BUY",
                HasDSS,
                () =>
                {
                    if (HasDSS())
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    Adv.BuyItem("shadowfortress", 1968, 59476, shopItemID: 8078);
                    Bot.Wait.ForItemBuy();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        // 2c. Rank DragonSoul Shinobi to Rank 10
        if (
            !RunCooperativeObjective(
                "BRACKET60_DSS_RANK_10",
                HasDSSRank10,
                () =>
                {
                    if (!HasDSS())
                        return;

                    if (!HasDSSRank10())
                        RankUpClassForArmy("DragonSoul Shinobi");

                    SetClass();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunBracket60ForgeLacerate(CoreBots core)
    {
        bool IsLacerateDone() => core.isCompletedBefore(8739, log: false);
        bool HasBlacksmithRank5() => IsLacerateDone() || Farm.FactionRank("Blacksmithing") >= 5;

        // 3a. Ensure Prerequisite Quest 92 (Mazumi) is completed
        if (!RunBracket60LacerateMazumiPrereq(IsLacerateDone, core))
            return false;

        // 3b. Blacksmithing Rank 5 (Traditional Rank 4 via Quest 2777 + 6 shared rounds of Quest 8736)
        if (!RunBracket60LacerateBlacksmithingRank5(HasBlacksmithRank5, core))
            return false;

        // 3c. Coordinate the 6 required items for Quest 8739 (Lacerate)
        // Item 1: Undead Plague Spear (Big Jack Sprat in /graveyard)
        if (!RunBracket60LacerateItems(IsLacerateDone, core))
            return false;

        // 3d. Turn in Quest 8739 to unlock Lacerate
        if (!RunBracket60LacerateTurnIn(IsLacerateDone, core))
            return false;

        return true;
    }

    private bool RunBracket60LacerateMazumiPrereq(Func<bool> IsLacerateDone, CoreBots core)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET60_LACERATE_PREREQ_92",
                () => IsLacerateDone() || Bot.Quests.IsUnlocked(8739) || core.isCompletedBefore(92, log: false),
                () =>
                {
                    if (IsLacerateDone() || Bot.Quests.IsUnlocked(8739) || core.isCompletedBefore(92, log: false))
                        return;

                    SetClass(ClassType.Solo);
                    if (!Bot.Quests.IsUnlocked(92))
                    {
                        if (!Bot.Quests.IsUnlocked(91))
                        {
                            core.EnsureAccept(90);
                            core.HuntMonster("pirates", "Shark Bait", "Pirate Medallion", 12);
                            core.EnsureComplete(90);
                        }
                        core.EnsureAccept(91);
                        core.KillMonster("greenguardwest", "West1", "Left", "Kittarian", "Kittarian's Wallet", 2);
                        core.KillMonster("greenguardwest", "West9", "Left", "River Fishman", "River Fishman's Wallet", 2);
                        core.KillMonster("greenguardwest", "West10", "Left", "Slime", "Slime-Soaked Wallet", 2);
                        core.KillMonster("greenguardwest", "West3", "Left", "Frogzard", "Frogzard's Lint Hoard", 2);
                        core.KillMonster("greenguardwest", "West12", "Up", "Big Bad Boar", "Big Bad Boar's Wallet");
                        core.EnsureComplete(91);
                    }
                    if (!core.isCompletedBefore(92, log: false))
                    {
                        core.EnsureAccept(92);
                        core.HuntMonster("greenguardwest", "Breken the Vile", "Breken the Vile's Sword", 1);
                        core.HuntMonster("greenguardwest", "Ogug Stoneaxe", "Ogug Stoneaxe's Helmet", 1);
                        core.EnsureComplete(92);
                    }
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*");
                }
            )
        )
            return false;

        return true;
    }

    private bool RunBracket60LacerateBlacksmithingRank5(Func<bool> HasBlacksmithRank5, CoreBots core)
    {
        if (!RunBlacksmithingRank4Step("BRACKET60_LACERATE_BLACKSMITH_REP_4", HasBlacksmithRank5))
            return false;

        // Coordinate Quest 8736 (Intensive Metallic Mastery: 2,500 Rep per turn-in, 12,500 Rep from Rank 4 to Rank 5)
        // Split across its 3 maps per round so the entire army fights Hydra Head 25, Creature Creation, and Dread Klunk together!
        for (int round = 1; round <= 6; round++)
        {
            int currentRound = round;
            bool roundCompleted = false;

            if (
                !RunSubgroupCooperativeObjective(
                    0,
                    $"BRACKET60_LACERATE_BS8736_R{currentRound}_HYDRA",
                    () => HasBlacksmithRank5() || core.CheckInventory("Hydra Scale Piece", 75, toInv: false),
                    () =>
                    {
                        if (HasBlacksmithRank5() || core.CheckInventory("Hydra Scale Piece", 75))
                            return;

                        core.AddDrop("Hydra Scale Piece", "Creature Shard", "Monster Trophy");
                        core.EnsureAccept(8736);
                        SetClass(ClassType.Solo);
                        core.HuntMonster(
                            "hydrachallenge",
                            "Hydra Head 25",
                            "Hydra Scale Piece",
                            75,
                            isTemp: false,
                            log: false
                        );
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        Army.CoordinateFollowAndCombat(
                            targetPlayerName,
                            "Hydra Head 25",
                            targetMap: "hydrachallenge"
                        );
                    },
                targetMap: "hydrachallenge"
                )
            )
                return false;

            if (
                !RunSubgroupCooperativeObjective(
                    4,
                    $"BRACKET60_LACERATE_BS8736_R{currentRound}_MAUL",
                    () => HasBlacksmithRank5() || core.CheckInventory("Creature Shard", 1, toInv: false),
                    () =>
                    {
                        if (HasBlacksmithRank5() || core.CheckInventory("Creature Shard", 1))
                            return;

                        core.AddDrop("Hydra Scale Piece", "Creature Shard", "Monster Trophy");
                        core.EnsureAccept(8736);
                        SetClass(ClassType.Solo);
                        core.HuntMonster(
                            "maul",
                            "Creature Creation",
                            "Creature Shard",
                            1,
                            isTemp: false,
                            log: false
                        );
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        Army.CoordinateFollowAndCombat(
                            targetPlayerName,
                            "Creature Creation",
                            targetMap: "maul"
                        );
                    },
                    targetMap: "maul"
                )
            )
                return false;

            ApplySubgroupRoomSettings(4);
            try
            {
                if (
                    !RunCooperativeObjective(
                        $"BRACKET60_LACERATE_BS8736_R{currentRound}_KLUNK",
                        () => HasBlacksmithRank5() || roundCompleted,
                        () =>
                        {
                            if (HasBlacksmithRank5() || roundCompleted)
                                return;

                            ApplyCurrentArmyRoomSettings();
                            core.AddDrop("Hydra Scale Piece", "Creature Shard", "Monster Trophy");
                            core.EnsureAccept(8736);
                            SetClass(ClassType.Solo);
                            core.HuntMonster(
                                "towerofdoom",
                                "Dread Klunk",
                                "Monster Trophy",
                                15,
                                isTemp: false,
                                log: false
                            );
                            LeaveCombatRoomForEquipmentChange();
                            core.EnsureComplete(8736);
                            roundCompleted = true;
                        },
                        (targetPlayerNumber, targetPlayerName) =>
                        {
                            ApplyCurrentArmyRoomSettings();
                            Army.CoordinateFollowAndCombat(
                                targetPlayerName,
                                "Dread Klunk",
                                targetMap: "towerofdoom"
                            );
                        },
                        prepareForCombat: () => ApplyCurrentArmyRoomSettings(),
                        resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("towerofdoom"),
                        targetMap: "towerofdoom"
                    )
                )
                    return false;
            }
            finally
            {
                ApplyArmyRoomSettings();
            }
        }

        return true;
    }

    private bool RunBracket60LacerateItems(Func<bool> IsLacerateDone, CoreBots core)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET60_LACERATE_SPEAR",
                () => IsLacerateDone() || core.CheckInventory("Undead Plague Spear", toInv: false),
                () =>
                {
                    if (IsLacerateDone() || core.CheckInventory("Undead Plague Spear"))
                        return;

                    core.AddDrop("Undead Plague Spear");
                    core.EnsureAccept(8739);
                    SetClass(ClassType.Solo);
                    core.HuntMonster("graveyard", "Big Jack Sprat", "Undead Plague Spear", isTemp: false);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Big Jack Sprat");
                }
            )
        )
            return false;

        // Item 2: Kuro's Wrath (Kuro in /river)
        if (
            !RunCooperativeObjective(
                "BRACKET60_LACERATE_KURO",
                () => IsLacerateDone() || core.CheckInventory("Kuro's Wrath", toInv: false),
                () =>
                {
                    if (IsLacerateDone() || core.CheckInventory("Kuro's Wrath"))
                        return;

                    core.AddDrop("Kuro's Wrath");
                    core.EnsureAccept(8739);
                    SetClass(ClassType.Solo);
                    core.HuntMonster("river", "Kuro", "Kuro's Wrath", isTemp: false);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Kuro");
                }
            )
        )
            return false;

        // Item 3: Massive Horc Cleaver (Quest 279 -> Horc Master in /warhorc)
        if (
            !RunCooperativeObjective(
                "BRACKET60_LACERATE_CLEAVER",
                () => IsLacerateDone() || core.CheckInventory("Massive Horc Cleaver", toInv: false),
                () =>
                {
                    if (IsLacerateDone() || core.CheckInventory("Massive Horc Cleaver"))
                        return;

                    core.AddDrop("Massive Horc Cleaver");
                    core.EnsureAccept(8739);
                    core.EnsureAccept(279);
                    SetClass(ClassType.Solo);
                    core.HuntMonster("warhorc", "Horc Master", "Boss Prize");
                    core.EnsureComplete(279);
                    Bot.Wait.ForPickup("Massive Horc Cleaver");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Horc Master");
                }
            )
        )
            return false;

        // Item 4: Sword in the Stone (Quest 316 -> 7x MapItem 54 + Spider in /greenguardeast)
        if (
            !RunCooperativeObjective(
                "BRACKET60_LACERATE_SWORD_STONE",
                () => IsLacerateDone() || core.CheckInventory("Sword in the Stone", toInv: false),
                () =>
                {
                    if (IsLacerateDone() || core.CheckInventory("Sword in the Stone"))
                        return;

                    core.AddDrop("Sword in the Stone");
                    core.EnsureAccept(8739);
                    core.EnsureAccept(316);
                    SetClass(ClassType.Farm);
                    core.GetMapItem(54, 7, "greenguardeast");
                    core.HuntMonster("greenguardeast", "Spider", "Tiny Sword");
                    core.EnsureComplete(316);
                    Bot.Wait.ForPickup("Sword in the Stone");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Spider", compositionType: ClassType.Farm);
                }
            )
        )
            return false;

        // Item 5: Forest Axe (Quest 301 -> 4x MapItem 55 + Mosquito in /farm)
        if (
            !RunCooperativeObjective(
                "BRACKET60_LACERATE_FOREST_AXE",
                () => IsLacerateDone() || core.CheckInventory("Forest Axe", toInv: false),
                () =>
                {
                    if (IsLacerateDone() || core.CheckInventory("Forest Axe"))
                        return;

                    core.AddDrop("Forest Axe");
                    core.EnsureAccept(8739);
                    core.EnsureAccept(301);
                    SetClass(ClassType.Farm);
                    core.GetMapItem(55, 4, "farm");
                    core.HuntMonster("farm", "Mosquito", "Mosquito Juice");
                    core.EnsureComplete(301);
                    Bot.Wait.ForPickup("Forest Axe");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Mosquito", compositionType: ClassType.Farm);
                }
            )
        )
            return false;

        // Item 6: Black Knight Orb (Quest 318 across 4 bosses)
        bool HasBKO() => IsLacerateDone() || core.CheckInventory("Black Knight Orb", toInv: false);

        if (
            !RunSubgroupCooperativeObjective(
                4,
                "BRACKET60_LACERATE_BKO_WELL",
                () => HasBKO() || Bot.TempInv.Contains("Black Knight Leg Piece"),
                () =>
                {
                    if (HasBKO() || Bot.TempInv.Contains("Black Knight Leg Piece"))
                        return;

                    core.AddDrop("Black Knight Orb");
                    core.EnsureAccept(8739);
                    core.EnsureAccept(318);
                    SetClass(ClassType.Solo);
                    core.HuntMonster("well", "Gell Oh No", "Black Knight Leg Piece");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Gell Oh No");
                },
                targetMap: "well"
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_LACERATE_BKO_DRAGON",
                () => HasBKO() || Bot.TempInv.Contains("Black Knight Chest Piece"),
                () =>
                {
                    if (HasBKO() || Bot.TempInv.Contains("Black Knight Chest Piece"))
                        return;

                    core.AddDrop("Black Knight Orb");
                    core.EnsureAccept(8739);
                    core.EnsureAccept(318);
                    SetClass(ClassType.Solo);
                    core.HuntMonster("greendragon", "Greenguard Dragon", "Black Knight Chest Piece");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Greenguard Dragon");
                }
            )
        )
            return false;

        if (
            !RunSubgroupCooperativeObjective(
                4,
                "BRACKET60_LACERATE_BKO_DEATHGAZER",
                () => HasBKO() || Bot.TempInv.Contains("Black Knight Shoulder Piece"),
                () =>
                {
                    if (HasBKO() || Bot.TempInv.Contains("Black Knight Shoulder Piece"))
                        return;

                    core.AddDrop("Black Knight Orb");
                    core.EnsureAccept(8739);
                    core.EnsureAccept(318);
                    SetClass(ClassType.Solo);
                    core.HuntMonster("deathgazer", "Deathgazer", "Black Knight Shoulder Piece");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Deathgazer");
                },
                targetMap: "deathgazer"
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_LACERATE_BKO_TRUNK",
                () => HasBKO() || Bot.TempInv.Contains("Black Knight Arm Piece"),
                () =>
                {
                    if (HasBKO() || Bot.TempInv.Contains("Black Knight Arm Piece"))
                        return;

                    core.AddDrop("Black Knight Orb");
                    core.EnsureAccept(8739);
                    core.EnsureAccept(318);
                    SetClass(ClassType.Solo);
                    core.HuntMonster("trunk", "GreenGuard Basilisk", "Black Knight Arm Piece");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "GreenGuard Basilisk");
                }
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_LACERATE_BKO_COMPLETE",
                HasBKO,
                () =>
                {
                    if (HasBKO())
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    core.AddDrop("Black Knight Orb");
                    core.EnsureComplete(318);
                    Bot.Wait.ForPickup("Black Knight Orb");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        return true;
    }

    private bool RunBracket60LacerateTurnIn(Func<bool> IsLacerateDone, CoreBots core)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET60_LACERATE_COMPLETE",
                IsLacerateDone,
                () =>
                {
                    if (IsLacerateDone())
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    core.EnsureAccept(8739);
                    core.EnsureComplete(8739);

                    if (IsLacerateDone() && !ShouldPreserveEquippedGear() && !IsDisableAutoEnhanceEnabled())
                    {
                        string? currentClass = Bot.Player.CurrentClass?.Name;
                        if (!string.IsNullOrWhiteSpace(currentClass))
                        {
                            ApplyAndRecordSmartEnhance(currentClass);
                            Army.StartClassSkills(currentClass);
                        }
                    }
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        return true;
    }

    /// <summary>
    /// Coordinates the Yokai Storyline (/shogunwar, /shinringrove, /greenshell, /heiwavalley, /shadowfortress)
    /// up to Quest 6494 (Defeat Jaaku!) to unlock Quest 7924 for DragonSoul Shinobi.
    /// Skips optional side-quests 6460, 6461, and 6473, and fixes the Quest 6494 completion bug.
    /// </summary>
    private bool RunCoordinatedYokaiStory(Func<bool> skipCondition)
    {
        CoreBots core = CoreBots.Instance;
        if (
            Army.AllPlayersSatisfy(
                "SKIP_YOKAI_STORY",
                () => skipCondition() || core.isCompletedBefore(6494, log: false)
            )
        )
            return true;

        core.EnsureLoad(
            Enumerable.Range(6450, 10)
                .Concat(Enumerable.Range(6460, 13))
                .Concat(Enumerable.Range(6488, 7))
                .ToArray()
        );

        bool IsShogunDone(int questId) =>
            skipCondition()
            || core.isCompletedBefore(6494, log: false)
            || core.isCompletedBefore(6459, log: false)
            || core.isCompletedBefore(questId, log: false);

        bool IsShinrinDone(int questId) =>
            skipCondition()
            || core.isCompletedBefore(6494, log: false)
            || core.isCompletedBefore(6472, log: false)
            || core.isCompletedBefore(questId, log: false);

        bool IsShadowFortressDone(int questId) =>
            skipCondition() || core.isCompletedBefore(6494, log: false) || core.isCompletedBefore(questId, log: false);

        // --- Part 1: ShogunWar (Quests 6450-6459) ---
        if (!RunYokaiShogunWar(IsShogunDone, core, skipCondition))
            return false;

        // --- Part 2: ShinrinGrove & GreenShell (Quests 6462-6472) ---
        if (!RunYokaiShinrinGrove(IsShinrinDone, core, skipCondition))
            return false;

        // --- Part 3: HeiwaValley & ShadowFortress (Quests 6474-6483 & 6485-6494) ---
        if (!RunYokaiShadowFortress(IsShadowFortressDone, core, skipCondition))
            return false;

        return !Bot.ShouldExit;
    }

    private bool RunYokaiShogunWar(Func<int, bool> IsShogunDone, CoreBots core, Func<bool> skipCondition)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6450",
                () => IsShogunDone(6450),
                () =>
                {
                    if (IsShogunDone(6450))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(6450);
                    core.HuntMonster("shogunwar", "Shadow Samurai", "Shadow Medallions", 5);
                    core.EnsureComplete(6450);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Shadow Samurai", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6451",
                () => IsShogunDone(6451),
                () =>
                {
                    if (IsShogunDone(6451))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(6451);
                    core.HuntMonsterMapID("shogunwar", 8, "Kijimuna Pollen", 4);
                    core.HuntMonsterMapID("shogunwar", 7, "Reishi Spores", 4);
                    core.EnsureComplete(6451);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6452",
                () => IsShogunDone(6452),
                () =>
                {
                    if (IsShogunDone(6452))
                        return;
                    Story.MapItemQuest(6452, "shogunwar", 5956, 5);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6453",
                () => IsShogunDone(6453),
                () =>
                {
                    if (IsShogunDone(6453))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6453, "shogunwar", "Shadow Samurai");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Shadow Samurai", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6454",
                () => IsShogunDone(6454),
                () =>
                {
                    if (IsShogunDone(6454))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6454, "shogunwar", "Bamboo Treeant");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Bamboo Treeant", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6455",
                () => IsShogunDone(6455),
                () =>
                {
                    if (IsShogunDone(6455))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6455, "shogunwar", "Shadow Samurai");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Shadow Samurai", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6456",
                () => IsShogunDone(6456),
                () =>
                {
                    if (IsShogunDone(6456))
                        return;
                    Story.MapItemQuest(6456, "shogunwar", new[] { 5957, 5958, 5959, 5960 });
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6457",
                () => IsShogunDone(6457),
                () =>
                {
                    if (IsShogunDone(6457))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6457, "shogunwar", "Reishi");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Reishi", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6458",
                () => IsShogunDone(6458),
                () =>
                {
                    if (IsShogunDone(6458))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6458, "shogunwar", "Bamboo Treeant");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Bamboo Treeant", compositionType: ClassType.Farm)
            )
        )
            return false;

        // 6459: Defeat the Beast (Boss: Orochi, MapID 25)
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6459_OROCHI",
                () => IsShogunDone(6459),
                () =>
                {
                    if (IsShogunDone(6459))
                        return;
                    SetClass(ClassType.Solo);
                    core.EnsureAccept(6459);
                    core.HuntMonsterMapID("shogunwar", 25, "Orochi Defeated");
                    core.EnsureComplete(6459);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "25")
            )
        )
            return false;

        return true;
    }

    private bool RunYokaiShinrinGrove(Func<int, bool> IsShinrinDone, CoreBots core, Func<bool> skipCondition)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6462",
                () => IsShinrinDone(6462),
                () =>
                {
                    if (IsShinrinDone(6462))
                        return;
                    SetClass(ClassType.Solo);
                    core.EnsureAccept(6462);
                    core.HuntMonster("shinringrove", "Kame", "Kame Defeated");
                    core.EnsureComplete(6462);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Kame")
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6463",
                () => IsShinrinDone(6463),
                () =>
                {
                    if (IsShinrinDone(6463))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(6463);
                    core.HuntMonster("shinringrove", "Reishi", "Reishi Caps", 6);
                    core.HuntMonster("shinringrove", "Tsurubebi", "Tsurubebi Flame", 3);
                    core.EnsureComplete(6463);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm)
            )
        )
            return false;

        // 6464: Summon Otoroshi (Boss: Otoroshi, 84,920 HP in /shinringrove r4a, Left)
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6464_OTOROSHI",
                () => IsShinrinDone(6464),
                () =>
                {
                    if (IsShinrinDone(6464))
                        return;
                    SetClass(ClassType.Solo);
                    core.EnsureAccept(6464);
                    core.GetMapItem(5962, 1, "shinringrove");
                    core.Sleep();
                    core.KillMonster("shinringrove", "r4a", "Left", "Otoroshi", "Otoroshi Defeated");
                    core.EnsureComplete(6464);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Otoroshi")
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6465",
                () => IsShinrinDone(6465),
                () =>
                {
                    if (IsShinrinDone(6465))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(6465);
                    core.GetMapItem(5964, 5, "greenshell");
                    core.HuntMonster("greenshell", "Tsurubebi", "Tsurubebi Extinguished", 5);
                    core.EnsureComplete(6465);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Tsurubebi", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6466",
                () => IsShinrinDone(6466),
                () =>
                {
                    if (IsShinrinDone(6466))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6466, "greenshell", "Tsukumogami");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Tsukumogami", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6467",
                () => IsShinrinDone(6467),
                () =>
                {
                    if (IsShinrinDone(6467))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6467, "shinringrove", "Kodama");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Kodama", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6468",
                () => IsShinrinDone(6468),
                () =>
                {
                    if (IsShinrinDone(6468))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6468, "shinringrove", "Moglinberry Bush");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Moglinberry Bush", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6469",
                () => IsShinrinDone(6469),
                () =>
                {
                    if (IsShinrinDone(6469))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(6469);
                    core.GetMapItem(5965, 8, "greenshell");
                    core.HuntMonster("shinringrove", "Reishi", "Luminous Spores", 6);
                    core.EnsureComplete(6469);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Reishi", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6470",
                () => IsShinrinDone(6470),
                () =>
                {
                    if (IsShinrinDone(6470))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(6470);
                    core.GetMapItem(5966, 1, "greenshell");
                    core.HuntMonster("greenshell", "Merdraconian", "Merdraconians Slain", 3);
                    core.EnsureComplete(6470);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Merdraconian", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6471",
                () => IsShinrinDone(6471),
                () =>
                {
                    if (IsShinrinDone(6471))
                        return;
                    Story.MapItemQuest(6471, "greenshell", 5967);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3
            )
        )
            return false;

        // 6472: Battle for the Shinrin Do (Boss: Nagami, 129,050 HP in /greenshell)
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6472_NAGAMI",
                () => IsShinrinDone(6472),
                () =>
                {
                    if (IsShinrinDone(6472))
                        return;
                    SetClass(ClassType.Solo);
                    core.EnsureAccept(6472);
                    core.HuntMonster("greenshell", "Nagami", "Nagami Defeated");
                    core.EnsureComplete(6472);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Nagami")
            )
        )
            return false;

        return true;
    }

    private bool RunYokaiShadowFortress(Func<int, bool> IsShadowFortressDone, CoreBots core, Func<bool> skipCondition)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6474",
                () => IsShadowFortressDone(6474),
                () =>
                {
                    if (IsShadowFortressDone(6474))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6474, "heiwavalley", "Abumi Guchi");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Abumi Guchi", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6475",
                () => IsShadowFortressDone(6475),
                () =>
                {
                    if (IsShadowFortressDone(6475))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(6475);
                    core.HuntMonster("heiwavalley", "Shadow Samurai", "Pilfered Armor", 5);
                    core.HuntMonster("heiwavalley", "Shadow Samurai", "Stolen Sword", 5);
                    core.EnsureComplete(6475);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Shadow Samurai", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6476",
                () => IsShadowFortressDone(6476),
                () =>
                {
                    if (IsShadowFortressDone(6476))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(6476);
                    core.GetMapItem(5968, 6, "heiwavalley");
                    core.HuntMonster("heiwavalley", "Kosenjobi", "Kosenjobi Flame", 6);
                    core.EnsureComplete(6476);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Kosenjobi", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6477",
                () => IsShadowFortressDone(6477),
                () =>
                {
                    if (IsShadowFortressDone(6477))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6477, "heiwavalley", "Goryo");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Goryo", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6478",
                () => IsShadowFortressDone(6478),
                () =>
                {
                    if (IsShadowFortressDone(6478))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(6478);
                    core.HuntMonster("heiwavalley", "Kosenjobi", "Spectral Heat", 5);
                    Story.BuyQuest(6478, "heiwavalley", 1608, "Wasabi");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Kosenjobi", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6479",
                () => IsShadowFortressDone(6479),
                () =>
                {
                    if (IsShadowFortressDone(6479))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6479, "heiwavalley", "Abumi Guchi");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Abumi Guchi", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6480",
                () => IsShadowFortressDone(6480),
                () =>
                {
                    if (IsShadowFortressDone(6480))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6480, "heiwavalley", "Inugami");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Inugami", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6481",
                () => IsShadowFortressDone(6481),
                () =>
                {
                    if (IsShadowFortressDone(6481))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(6481);
                    core.HuntMonster("heiwavalley", "Inugami", "Spirit Eyes", 4);
                    Story.MapItemQuest(6481, "heiwavalley", 5970, 8);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Inugami", compositionType: ClassType.Farm)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6482",
                () => IsShadowFortressDone(6482),
                () =>
                {
                    if (IsShadowFortressDone(6482))
                        return;
                    Story.MapItemQuest(6482, "heiwavalley", 5971);
                    Story.MapItemQuest(6482, "heiwavalley", 5972, 8);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3
            )
        )
            return false;

        // 6483: Defeat the Onryo (Boss: Onryo, MapID 15 in /heiwavalley)
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6483_ONRYO",
                () => IsShadowFortressDone(6483),
                () =>
                {
                    if (IsShadowFortressDone(6483))
                        return;
                    SetClass(ClassType.Solo);
                    core.EnsureAccept(6483);
                    core.HuntMonsterMapID("heiwavalley", 15, "Onryo Slain");
                    core.EnsureComplete(6483);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "15")
            )
        )
            return false;

        // 6485: Calm the Spirits
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6485",
                () => IsShadowFortressDone(6485),
                () =>
                {
                    if (IsShadowFortressDone(6485))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6485, "shadowfortress", "Restless Spirit");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Restless Spirit", compositionType: ClassType.Farm)
            )
        )
            return false;

        // 6486: Disarm the Samurai
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6486",
                () => IsShadowFortressDone(6486),
                () =>
                {
                    if (IsShadowFortressDone(6486))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6486, "shadowfortress", "Shadow Samurai");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Shadow Samurai", compositionType: ClassType.Farm)
            )
        )
            return false;

        // 6487: Find the Throne Room
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6487",
                () => IsShadowFortressDone(6487),
                () =>
                {
                    if (IsShadowFortressDone(6487))
                        return;
                    Story.MapItemQuest(6487, "shadowfortress", 5973);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3
            )
        )
            return false;

        // 6488: Shadow Essences
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6488",
                () => IsShadowFortressDone(6488),
                () =>
                {
                    if (IsShadowFortressDone(6488))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(6488);
                    core.GetMapItem(5974, 1, "shadowfortress");
                    core.HuntMonster("shadowfortress", "Living Shadow", "Shadow Essence", 7);
                    core.EnsureComplete(6488);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Living Shadow", compositionType: ClassType.Farm)
            )
        )
            return false;

        // 6489: New Recruits
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6489",
                () => IsShadowFortressDone(6489),
                () =>
                {
                    if (IsShadowFortressDone(6489))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(6489, "shadowfortress", "Shadow Samurai");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Shadow Samurai", compositionType: ClassType.Farm)
            )
        )
            return false;

        // 6490: Shadow Heads
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6490",
                () => IsShadowFortressDone(6490),
                () =>
                {
                    if (IsShadowFortressDone(6490))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(6490);
                    core.GetMapItem(5975, 7, "shadowfortress");
                    core.HuntMonster("shadowfortress", "Creeping Shadow", "Shadows Slain", 7);
                    core.EnsureComplete(6490);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Creeping Shadow", compositionType: ClassType.Farm)
            )
        )
            return false;

        // 6491: A Head has Woken (Boss: 7th Head of Orochi)
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6491",
                () => IsShadowFortressDone(6491),
                () =>
                {
                    if (IsShadowFortressDone(6491))
                        return;
                    SetClass(ClassType.Solo);
                    Story.KillQuest(6491, "shadowfortress", "7th Head of Orochi");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "7th Head of Orochi")
            )
        )
            return false;

        // 6492: Get to the Roof
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6492",
                () => IsShadowFortressDone(6492),
                () =>
                {
                    if (IsShadowFortressDone(6492))
                        return;
                    Story.MapItemQuest(6492, "shadowfortress", new[] { 5976, 5979 });
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3
            )
        )
            return false;

        // 6493: Find Jaaku! (Coordinate each of the 6 Heads of Orochi + MapItem 5977)
        (string Label, string Monster, string TempDrop)[] orochiHeads =
        {
            ("6TH", "6th Head of Orochi", "6th Head Defeated"),
            ("5TH", "5th Head of Orochi", "5th Head Defeated"),
            ("4TH", "4th Head of Orochi", "4th Head Defeated"),
            ("3RD", "3rd Head of Orochi", "3rd Head Defeated"),
            ("2ND", "2nd Head of Orochi", "2nd Head Defeated"),
            ("1ST", "1st Head of Orochi", "1st Head Defeated"),
        };

        foreach (var head in orochiHeads)
        {
            if (
                !RunCooperativeObjective(
                    $"BRACKET60_YOKAI_6493_HEAD_{head.Label}",
                    () => IsShadowFortressDone(6493) || Bot.TempInv.Contains(head.TempDrop),
                    () =>
                    {
                        if (IsShadowFortressDone(6493) || Bot.TempInv.Contains(head.TempDrop))
                            return;

                        SetClass(ClassType.Solo);
                        core.EnsureAccept(6493);
                        core.HuntMonster("shadowfortress", head.Monster, head.TempDrop);
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                        Army.CoordinateFollowAndCombat(targetPlayerName, head.Monster)
                )
            )
                return false;
        }

        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6493_COMPLETE",
                () => IsShadowFortressDone(6493),
                () =>
                {
                    if (IsShadowFortressDone(6493))
                        return;

                    core.EnsureAccept(6493);
                    Story.MapItemQuest(6493, "shadowfortress", 5977);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3
            )
        )
            return false;

        // 6494: Defeat Jaaku! (Boss: Jaaku, MapID 31, 175,880 HP - fixes EnsureComplete(6494))
        if (
            !RunCooperativeObjective(
                "BRACKET60_YOKAI_6494_JAAKU",
                () => IsShadowFortressDone(6494),
                () =>
                {
                    if (IsShadowFortressDone(6494))
                        return;

                    SetClass(ClassType.Solo);
                    core.EnsureAccept(6494);
                    core.HuntMonsterMapID("shadowfortress", 31, "Jaaku Defeated");
                    core.EnsureComplete(6494);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "31")
            )
        )
            return false;

        return true;
    }

    private bool RunCoordinatedSmiteForge(string objectivePrefix)
    {
        CoreBots core = CoreBots.Instance;
        bool IsSmiteDone() => core.isCompletedBefore(8740, log: false);

        if (Army.AllPlayersSatisfy($"SKIP_{objectivePrefix}", IsSmiteDone))
            return true;

        if (!RunCoordinatedBlacksmithingRankStep($"{objectivePrefix}_BS6", 6, 8, IsSmiteDone))
            return false;

        bool IsShadowfallRiseDone() => IsSmiteDone() || core.isCompletedBefore(6592, log: false);
        CoordinatedStoryStep[] shadowfallRiseSteps =
        {
            new(6539, "noxustower", "Slimeskull", c => Story.KillQuest(6539, "noxustower", "Slimeskull")),
            new(6540, "noxustower", "Doomwood Treeant", c => Story.KillQuest(6540, "noxustower", "Doomwood Treeant")),
            new(6541, "noxustower", "Sanguine Souleater", c => Story.KillQuest(6541, "noxustower", "Sanguine Souleater")),
            new(6542, "noxustower", "Lightguard Caster", c => Story.KillQuest(6542, "noxustower", "Lightguard Caster")),
            new(6543, "noxustower", "Lightguard Caster", c => Story.KillQuest(6543, "noxustower", "Lightguard Caster")),
            new(
                6544,
                "noxustower",
                "Lightguard Caster",
                c =>
                {
                    c.EnsureAccept(6544);
                    c.GetMapItem(6018, 4, "noxustower");
                    c.HuntMonster("noxustower", "Lightguard Caster", "Lightguard Scroll", 4);
                    c.EnsureComplete(6544);
                }
            ),
            new(6545, "noxustower", "Lightguard Wolf", c => Story.KillQuest(6545, "noxustower", "Lightguard Wolf")),
            new(6546, "noxustower", "Lightguard Paladin", c => Story.KillQuest(6546, "noxustower", "Lightguard Paladin")),
            new(
                6547,
                "noxustower",
                "*",
                c =>
                {
                    c.EnsureAccept(6547);
                    c.HuntMonster("noxustower", "Slimeskull", "Necrotic Ooze", 3);
                    c.HuntMonster("noxustower", "Lightguard Caster", "Lightguard Armor", 4);
                    c.HuntMonster("noxustower", "Doomwood Treeant", "Arcane Energy", 3);
                    c.EnsureComplete(6547);
                }
            ),
            new(6548, "noxustower", "*", c => Story.MapItemQuest(6548, "noxustower", 6019), isCombat: false),
            new(6549, "noxustower", "*", c => Story.MapItemQuest(6549, "noxustower", 6020), isCombat: false),
            new(6550, "noxustower", "General Goldhammer", c => Story.KillQuest(6550, "noxustower", "General Goldhammer"), ClassType.Solo),
            new(6560, "lightguardwar", "Citadel Crusader", c => Story.KillQuest(6560, "lightguardwar", "Citadel Crusader")),
            new(6561, "lightguardwar", "Citadel Crusader", c => Story.KillQuest(6561, "lightguardwar", "Citadel Crusader")),
            new(6562, "lightguardwar", "Citadel Crusader", c => Story.KillQuest(6562, "lightguardwar", "Citadel Crusader")),
            new(6563, "lightguardwar", "Slimeskull", c => Story.KillQuest(6563, "lightguardwar", "Slimeskull")),
            new(6564, "lightguardwar", "Lightguard Engine", c => Story.KillQuest(6564, "lightguardwar", "Lightguard Engine")),
            new(6565, "lightguardwar", "Scorching Flame", c => Story.KillQuest(6565, "lightguardwar", "Scorching Flame")),
            new(6566, "lightguardwar", "Citadel Crusader", c => Story.KillQuest(6566, "lightguardwar", "Citadel Crusader")),
            new(6567, "lightguardwar", "Sigrid Sunshield", c => Story.KillQuest(6567, "lightguardwar", "Sigrid Sunshield"), ClassType.Solo),
            new(
                6581,
                "lumafortress",
                "Invasive Shadow",
                c =>
                {
                    c.EnsureAccept(6581);
                    c.GetMapItem(6098, 8, "lumafortress");
                    c.HuntMonster("lumafortress", "Invasive Shadow", "Shadows Defeated", 8);
                    c.EnsureComplete(6581);
                }
            ),
            new(
                6582,
                "lumafortress",
                "Light Treeant",
                c =>
                {
                    c.EnsureAccept(6582);
                    c.GetMapItem(6099, 7, "lumafortress");
                    c.HuntMonster("lumafortress", "Light Treeant", "Glowmoss", 6);
                    c.EnsureComplete(6582);
                }
            ),
            new(6583, "lumafortress", "Light Elemental", c => Story.KillQuest(6583, "lumafortress", "Light Elemental")),
            new(6584, "lumafortress", "Hapless Skeleton", c => Story.KillQuest(6584, "lumafortress", "Hapless Skeleton")),
            new(6585, "lumafortress", "Light Treeant", c => Story.KillQuest(6585, "lumafortress", "Light Treeant")),
            new(
                6586,
                "lumafortress",
                "Lightwing",
                c =>
                {
                    c.EnsureAccept(6586);
                    c.GetMapItem(6100, 1, "lumafortress");
                    c.HuntMonster("lumafortress", "Lightwing", "Brilliant Feather", 1);
                    c.EnsureComplete(6586);
                }
            ),
            new(6587, "lumafortress", "*", c => Story.MapItemQuest(6587, "lumafortress", 6101), isCombat: false),
            new(6588, "lumafortress", "Light Elemental", c => Story.KillQuest(6588, "lumafortress", "Light Elemental")),
            new(6589, "lumafortress", "Living Shadow", c => Story.KillQuest(6589, "lumafortress", "Living Shadow")),
            new(6590, "lumafortress", "Skeleton Minion", c => Story.KillQuest(6590, "lumafortress", "Skeleton Minion")),
            new(
                6591,
                "lumafortress",
                "Corrupted Luma",
                c =>
                {
                    c.EnsureAccept(6591);
                    c.KillMonster("lumafortress", "r4", "Left", "Corrupted Luma", "Luma Defeated");
                    c.EnsureComplete(6591);
                },
                ClassType.Solo
            ),
            new(6592, "lumafortress", "Light Elemental", c => Story.KillQuest(6592, "lumafortress", "Light Elemental")),
        };

        if (!RunCoordinatedStoryChain($"{objectivePrefix}_SR", shadowfallRiseSteps, isEnabled: () => !IsShadowfallRiseDone()))
            return false;

        return
            RunCoordinatedHuntStep(
                $"{objectivePrefix}_DEATH",
                8740,
                "shadowattack",
                "Death",
                "Death's Power",
                3,
                isTemp: false,
                role: ClassType.Solo,
                isEnabled: () => !IsSmiteDone()
            )
            && RunCoordinatedHuntStep(
                $"{objectivePrefix}_ESCHERION",
                8740,
                "escherion",
                "Escherion",
                "Chaotic Power",
                7,
                isTemp: false,
                role: ClassType.Solo,
                isEnabled: () => !IsSmiteDone()
            )
            && RunCoordinatedHuntStep(
                $"{objectivePrefix}_EMPOWERED",
                8740,
                "shadowrealmpast",
                "Pure Shadowscythe",
                "Empowered Essence",
                50,
                isTemp: false,
                role: ClassType.Farm,
                isEnabled: () => !IsSmiteDone()
            )
            && RunCoordinatedHuntStep(
                $"{objectivePrefix}_GEM",
                8740,
                "undergroundlabb",
                "Ultra Battle Gem",
                "Gem Power",
                25,
                isTemp: false,
                role: ClassType.Solo,
                isEnabled: () => !IsSmiteDone()
            )
            && RunCoordinatedTurnInStep(
                $"{objectivePrefix}_COMPLETE",
                IsSmiteDone,
                IsSmiteDone,
                () =>
                {
                    LeaveCombatRoomForEquipmentChange();
                    Adv.BuyItem("alchemyacademy", 2116, "Power Tonic", 10);
                    core.EnsureAccept(8740);
                    core.EnsureComplete(8740);

                    if (IsSmiteDone() && !ShouldPreserveEquippedGear() && !IsDisableAutoEnhanceEnabled())
                    {
                        string? currentClass = Bot.Player.CurrentClass?.Name;
                        if (!string.IsNullOrWhiteSpace(currentClass))
                        {
                            ApplyAndRecordSmartEnhance(currentClass);
                            Army.StartClassSkills(currentClass);
                        }
                    }
                }
            );
    }

    /// <summary>
    /// Step 2C (Part 3 - Bracket 65):
    /// 1. Level 65 + SmartEnhance
    /// 2. Glacial Berserker (Coordinated Glacera Story up to Quest 5601 -> Glacera REP 10 -> Buy & Rank 10 if Shop 1339 is active)
    /// </summary>
    public bool RunBracket65()
    {
        CoreBots core = CoreBots.Instance;
        ApplyArmyRoomSettings();

        // Entry barrier for Bracket 65
        if (!Army.SyncArmy("STEP2C_65_START"))
            return false;

        if (
            Army.AllPlayersSatisfy(
                "SKIP_STEP2C_65_BRACKET65",
                () =>
                    Bot.Player.Level >= 65
                    && (HasAnyClassInInventory(38084, 38049) || HasClassInInventory("Glacial Berserker"))
                    && HasRank10Class("Glacial Berserker")
            )
        )
        {
            core.Logger("Army FarmerJoe: Step 2C (Bracket 65) already completed on all accounts - skipping.");
            EnsureBestStaticBoostGearEquipped();
            return Army.SyncArmy("STEP2C_65_COMPLETE") && !Bot.ShouldExit;
        }

        if (!RankCompositionForArmy("STEP2C_65_COMPOSITION_START"))
            return false;
        EnsureBestStaticBoostGearEquipped();

        // 1. Level 65 + post-level-up SmartEnhance
        if (!RunBracketLevelAndEnhance("BRACKET65_LEVEL_65", 65))
            return false;

        // 2. Glacial Berserker (ItemID 38084 or 38049)
        bool HasGB() =>
            HasAnyClassInInventory(38084, 38049) || HasClassInInventory("Glacial Berserker");
        bool HasGBRank10() => HasRank10Class("Glacial Berserker");
        bool IsGlaceraRepDone() => HasGB() || Farm.FactionRank("Glacera") >= 10;
        // Both halves of the story are needed (official Glacera.cs does 3951-3954 before IceWindPass).
        // 5601 alone was seen reading "done" on accounts stuck at 3950, which skipped 3951-3954 and
        // left the rep quests (5597-5600) failing every turn-in with "missing requirements".
        bool IsGlaceraStoryDone() =>
            IsGlaceraRepDone()
            || (core.isCompletedBefore(3954, log: false) && core.isCompletedBefore(5601, log: false));

        ApplySubgroupRoomSettings(4);
        try
        {
            if (!RunCoordinatedFrozenTower(IsGlaceraStoryDone))
                return false;
        }
        finally
        {
            ApplyArmyRoomSettings();
        }

        if (!RunCoordinatedGlaceraForGB(IsGlaceraStoryDone))
            return false;

        // 2a. Glacera REP Rank 10 in /icewindwar (cell r5, Left, Quests 5597, 5598, 5599, 5600)
        if (
            !RunSubgroupCooperativeObjective(
                4,
                "BRACKET65_GB_GLACERA_REP",
                IsGlaceraRepDone,
                () =>
                {
                    if (IsGlaceraRepDone())
                        return;

                    core.Logger(
                        $"Glacera REP: rank {Farm.FactionRank("Glacera")}, story 3954 [{(core.isCompletedBefore(3954, log: false) ? "✔" : "❌")}], "
                            + $"5594 [{(core.isCompletedBefore(5594, log: false) ? "✔" : "❌")}], 5601 [{(core.isCompletedBefore(5601, log: false) ? "✔" : "❌")}]."
                    );
                    SetClass(ClassType.Farm);
                    Farm.GlaceraREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm);
                },
                targetMap: "icewindwar"
            )
        )
            return false;

        // 2b. Buy Glacial Berserker in /icewindpass Shop 1339 (permanent shop, no season check)
        bool gbBuyAttempted = false;
        if (
            !RunCooperativeObjective(
                "BRACKET65_GB_BUY",
                () => HasGB() || gbBuyAttempted,
                () =>
                {
                    if (HasGB() || gbBuyAttempted)
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    Adv.BuyItem("icewindpass", 1339, "Glacial Berserker", shopItemID: 22266);
                    Bot.Wait.ForItemBuy();
                    gbBuyAttempted = true;
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                maxWorkAttempts: 3
            )
        )
            return false;

        // 2c. Rank Glacial Berserker to Rank 10 if acquired
        if (
            !RunCooperativeObjective(
                "BRACKET65_GB_RANK_10",
                () => !HasGB() || HasGBRank10(),
                () =>
                {
                    if (!HasGB())
                        return;

                    if (!HasGBRank10())
                        RankUpClassForArmy("Glacial Berserker");

                    SetClass();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        // 3. Approved Bracket 65 Dailies (Embrace Your Chaos 3596 & Lord of Order 7156-7165)
        if (!RunBracket65ApprovedDailies())
            return false;

        if (!RankCompositionForArmy("STEP2C_65_COMPOSITION_END"))
            return false;
        return Army.SyncArmy("STEP2C_COMPLETE") && !Bot.ShouldExit;
    }

    /// <summary>
    /// Coordinates /frozenruins, /glacera, /icewindpass, and /icewindwar Quests (3941-3954 & 5587-5601)
    /// to unlock Glacera REP farming (Quests 5597-5600) for Glacial Berserker.
    /// Skips Northstar (3958-3971), optional quests 5595-5596, and IceDungeon (7832-7841).
    /// </summary>
    private bool RunCoordinatedGlaceraForGB(Func<bool> skipCondition)
    {
        CoreBots core = CoreBots.Instance;
        if (
            Army.AllPlayersSatisfy(
                "SKIP_GLACERA_STORY",
                skipCondition
            )
        )
            return true;

        core.EnsureLoad(
            new[]
            {
                3941, 3942, 3943, 3944, 3945, 3946, 3947, 3948, 3949, 3950, 3951, 3952, 3953, 3954,
                5587, 5588, 5589, 5590, 5591, 5592, 5593, 5594, 5595, 5596, 5597, 5598, 5599, 5600, 5601,
            }
        );

        bool IsRuinsQuestDone(int questId) =>
            skipCondition() || core.isCompletedBefore(questId, log: false);

        bool IsIceWindQuestDone(int questId) =>
            skipCondition() || core.isCompletedBefore(questId, log: false);

        // --- Part 1: FrozenRuins & Glacera (Quests 3941-3954) ---
        if (!RunGlaceraFrozenRuins(IsRuinsQuestDone, core, skipCondition))
            return false;

        // --- Part 2: IceWindPass & IceWindWar (Quests 5587-5594, 5597-5601; room cap 6 -> subgroup 4) ---
        if (!RunGlaceraIceWind(IsIceWindQuestDone, core, skipCondition))
            return false;

        return !Bot.ShouldExit;
    }

    private bool RunGlaceraFrozenRuins(Func<int, bool> IsRuinsQuestDone, CoreBots core, Func<bool> skipCondition)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_3941",
                () => IsRuinsQuestDone(3941),
                () =>
                {
                    if (IsRuinsQuestDone(3941))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3941, "frozenruins", "Frost Fangbeast");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frost Fangbeast", compositionType: ClassType.Farm)
            )
        )
            return false;

        for (int qId = 3942; qId <= 3944; qId++)
        {
            int currentQuest = qId;
            if (
                !RunCooperativeObjective(
                    $"BRACKET65_GLACERA_{currentQuest}",
                    () => IsRuinsQuestDone(currentQuest),
                    () =>
                    {
                        if (IsRuinsQuestDone(currentQuest))
                            return;
                        SetClass(ClassType.Farm);
                        Story.KillQuest(currentQuest, "frozenruins", "Frost Reaper");
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                        Army.CoordinateFollowAndCombat(targetPlayerName, "Frost Reaper", compositionType: ClassType.Farm)
                )
            )
                return false;
        }

        // 3945: Form the Lock
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_3945",
                () => IsRuinsQuestDone(3945),
                () =>
                {
                    if (IsRuinsQuestDone(3945))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(3945);
                    core.GetMapItem(3050, 10, "frozenruins");
                    core.HuntMonster("frozenruins", "Frozen Moglinster", "Frostbreath Weed", 5);
                    core.EnsureComplete(3945);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frozen Moglinster", compositionType: ClassType.Farm)
            )
        )
            return false;

        // 3946: Glacera
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_3946",
                () => IsRuinsQuestDone(3946),
                () =>
                {
                    if (IsRuinsQuestDone(3946))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(3946);
                    if (!core.CheckInventory(27357))
                        core.HuntMonster("frozenruins", "Frost Reaper", "Mercury");
                    core.EnsureComplete(3946);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frost Reaper", compositionType: ClassType.Farm)
            )
        )
            return false;

        // 3947: A Frosty Welcome
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_3947",
                () => IsRuinsQuestDone(3947),
                () =>
                {
                    if (IsRuinsQuestDone(3947))
                        return;
                    core.EnsureAccept(3947);
                    core.Join("glacera");
                    Bot.Wait.ForMapLoad("glacera");
                    core.GetMapItem(3048, 1, "glacera");
                    core.EnsureComplete(3947);
                    core.Jump("Enter", "Spawn");
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3
            )
        )
            return false;

        // 3948: Key to the Fortress
        if (
            !RunSubgroupCooperativeObjective(
                0,
                "BRACKET65_GLACERA_3948",
                () => IsRuinsQuestDone(3948),
                () =>
                {
                    if (IsRuinsQuestDone(3948))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3948, "glacera", "Frost Invader");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(
                        targetPlayerName,
                        "Frost Invader",
                        compositionType: ClassType.Farm,
                        targetMap: "glacera"
                    ),
                targetMap: "glacera"
            )
        )
            return false;

        // 3949: Breaking Boulders
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_3949",
                () => IsRuinsQuestDone(3949),
                () =>
                {
                    if (IsRuinsQuestDone(3949))
                        return;
                    Story.MapItemQuest(3949, "glacera", 3049, 6);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3
            )
        )
            return false;

        // 3950: The Scythe of Vengeance
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_3950",
                () => IsRuinsQuestDone(3950),
                () =>
                {
                    if (IsRuinsQuestDone(3950))
                        return;
                    Story.MapItemQuest(3950, "glacera", 3047);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3
            )
        )
            return false;

        // 3951: Rescue the Refugees
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_3951",
                () => IsRuinsQuestDone(3951),
                () =>
                {
                    if (IsRuinsQuestDone(3951))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(3951);
                    core.HuntMonster("frozenruins", "Frost Invader", "Ice Beast Destroyed", 10);
                    core.EnsureComplete(3951);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frost Invader", compositionType: ClassType.Farm)
            )
        )
            return false;

        // 3952: Defeat the Fangbeasts
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_3952",
                () => IsRuinsQuestDone(3952),
                () =>
                {
                    if (IsRuinsQuestDone(3952))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3952, "frozenruins", "Frost Fangbeast");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frost Fangbeast", compositionType: ClassType.Farm)
            )
        )
            return false;

        // 3953: Destroy the Frost Reapers
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_3953",
                () => IsRuinsQuestDone(3953),
                () =>
                {
                    if (IsRuinsQuestDone(3953))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(3953, "frozenruins", "Frost Reaper");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frost Reaper", compositionType: ClassType.Farm)
            )
        )
            return false;

        // 3954: FrostSpawn General Takedown (Boss: Frost General, 65,620 HP)
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_3954_BOSS",
                () => IsRuinsQuestDone(3954),
                () =>
                {
                    if (IsRuinsQuestDone(3954))
                        return;
                    SetClass(ClassType.Solo);
                    Story.KillQuest(3954, "frozenruins", "Frost General");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frost General"),
                prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Solo, "frozenruins")
            )
        )
            return false;

        return true;
    }

    private bool RunGlaceraIceWind(Func<int, bool> IsIceWindQuestDone, CoreBots core, Func<bool> skipCondition)
    {
        ApplySubgroupRoomSettings(4);
        try
        {
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_5587",
                () => IsIceWindQuestDone(5587),
                () =>
                {
                    if (IsIceWindQuestDone(5587))
                        return;
                    Story.MapItemQuest(5587, "icewindpass", 5074, 5);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3,
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("icewindpass")
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_5588",
                () => IsIceWindQuestDone(5588),
                () =>
                {
                    if (IsIceWindQuestDone(5588))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(5588, "icewindpass", "Glacial Elemental");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Glacial Elemental", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("icewindpass")
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_5589",
                () => IsIceWindQuestDone(5589),
                () =>
                {
                    if (IsIceWindQuestDone(5589))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5589);
                    core.GetMapItem(5075, 5, "icewindpass");
                    core.HuntMonster("icewindpass", "Glacial Elemental", "Iced Mana", 9);
                    core.EnsureComplete(5589);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Glacial Elemental", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("icewindpass")
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_5590",
                () => IsIceWindQuestDone(5590),
                () =>
                {
                    if (IsIceWindQuestDone(5590))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(5590, "icewindpass", "Polar Golem");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Polar Golem", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("icewindpass")
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_5591",
                () => IsIceWindQuestDone(5591),
                () =>
                {
                    if (IsIceWindQuestDone(5591))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(5591, "icewindpass", "Frost Invader");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frost Invader", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("icewindpass")
            )
        )
            return false;

        // 5592: Blast the Frostspawn Symbiote (Boss: Frostspawn Symbiote)
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_5592_SYMBIOTE",
                () => IsIceWindQuestDone(5592),
                () =>
                {
                    if (IsIceWindQuestDone(5592))
                        return;
                    SetClass(ClassType.Solo);
                    Story.KillQuest(5592, "icewindpass", "Frostspawn Symbiote");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frostspawn Symbiote"),
                prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Solo, "icewindpass"),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("icewindpass")
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_5593",
                () => IsIceWindQuestDone(5593),
                () =>
                {
                    if (IsIceWindQuestDone(5593))
                        return;
                    SetClass(ClassType.Farm);
                    Story.KillQuest(5593, "icewindpass", "Frost Invader");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frost Invader", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("icewindpass")
            )
        )
            return false;

        // 5594: Take it Down (Boss: Frostspawn Horror, 153,590 HP)
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_5594_HORROR",
                () => IsIceWindQuestDone(5594),
                () =>
                {
                    if (IsIceWindQuestDone(5594))
                        return;
                    SetClass(ClassType.Solo);
                    Story.KillQuest(5594, "icewindpass", "Frostspawn Horror");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Frostspawn Horror"),
                prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Solo, "icewindpass"),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("icewindpass")
            )
        )
            return false;

        // 5595: Keep the Frostspawn Away!
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_5595",
                () => IsIceWindQuestDone(5595),
                () =>
                {
                    if (IsIceWindQuestDone(5595))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5595);
                    core.HuntMonster("icewindpass", "Frost Invader", "Frost Invader Slain", 5);
                    core.HuntMonster("icewindpass", "Frostspawn Troll", "Frostspawn Troll Slain", 5);
                    core.EnsureComplete(5595);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("icewindpass")
            )
        )
            return false;

        // 5596: Take a Break from Fighting
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_5596",
                () => IsIceWindQuestDone(5596),
                () =>
                {
                    if (IsIceWindQuestDone(5596))
                        return;
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(5596);
                    core.HuntMonster("icewindpass", "Polar Golem", "Living Snow", 3);
                    core.HuntMonster("icewindpass", "Glacial Elemental", "Elemental Icicles", 3);
                    core.EnsureComplete(5596);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("icewindpass")
            )
        )
            return false;

        // 5597, 5598, 5599, 5600: IceWindWar Medals (Slot 225, Value 9)
        bool warMedalsDone = false;
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_5597_5600_WAR",
                () => IsIceWindQuestDone(5597) || warMedalsDone,
                () =>
                {
                    if (IsIceWindQuestDone(5597) || warMedalsDone)
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAcceptmultiple(new[] { 5597, 5598, 5599, 5600 });
                    core.HuntMonster("icewindwar", "Glaceran Defender", "FrostSpawn Medal", 10);
                    core.HuntMonster("icewindwar", "Glaceran Defender", "Mega Frostspawn Medal", 5);
                    core.HuntMonster("icewindwar", "Frost Invader", "World Ender Medal", 10);
                    core.HuntMonster("icewindwar", "Frost Invader", "Mega World Ender Medal", 5);
                    core.EnsureComplete(new[] { 5597, 5598, 5599, 5600 });
                    warMedalsDone = true;
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("icewindwar")
            )
        )
            return false;

        // 5601: What is THAT? (Boss: Soricomorpha in /icewindwar, Slot 225, Value 10)
        if (
            !RunCooperativeObjective(
                "BRACKET65_GLACERA_5601_SORICOMORPHA",
                () => IsIceWindQuestDone(5601),
                () =>
                {
                    if (IsIceWindQuestDone(5601))
                        return;
                    SetClass(ClassType.Solo);
                    Story.KillQuest(5601, "icewindwar", "Soricomorpha");
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Soricomorpha"),
                prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Solo, "icewindwar"),
                resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("icewindwar")
            )
        )
            return false;
        }
        finally
        {
            ApplyArmyRoomSettings();
        }

        return true;
    }
    #endregion Step 2C: Brackets 55, 60, and 65

    #region Step 2D: Bracket 70
    /// <summary>
    /// Step 2D (Bracket 70):
    /// 1. Level 70 + SmartEnhance + Best Boost Gear
    /// 2. StoneCrusher (Arcangrove 10 + Kimberly Story & Mythsong 10 + BrightOak Story & Brightoak 10 -> Buy & Rank 10)
    /// 3. Forge Helm Enhancements (Blacksmithing Rank 7 -> Vim [8824], Examen [8825], Anima [8826], Pneuma [8827])
    /// 4. ArchPaladin (Good Rank 10 -> Quests 5463-5470 incl. XansLair & SpellCrafting Rank 8 -> Buy & Rank 10)
    /// </summary>
    public bool RunBracket70()
    {
        CoreBots core = CoreBots.Instance;
        ApplyArmyRoomSettings();

        if (!Army.SyncArmy("STEP2D_70_START"))
            return false;

        if (
            Army.AllPlayersSatisfy(
                "SKIP_STEP2D_70_BRACKET70",
                () =>
                    Bot.Player.Level >= 70
                    && HasClassInInventory("StoneCrusher")
                    && HasRank10Class("StoneCrusher")
                    && core.isCompletedBefore(8824, log: false)
                    && core.isCompletedBefore(8825, log: false)
                    && core.isCompletedBefore(8826, log: false)
                    && core.isCompletedBefore(8827, log: false)
                    && HasClassInInventory("ArchPaladin")
                    && HasRank10Class("ArchPaladin")
            )
        )
        {
            core.Logger("Army FarmerJoe: Step 2D (Bracket 70) already completed on all accounts - skipping.");
            EnsureBestStaticBoostGearEquipped();
            return Army.SyncArmy("STEP2D_COMPLETE") && !Bot.ShouldExit;
        }

        if (!RankCompositionForArmy("STEP2D_COMPOSITION_START"))
            return false;
        EnsureBestStaticBoostGearEquipped();

        // 1. Level 70 + post-level-up SmartEnhance
        if (!RunBracketLevelAndEnhance("BRACKET70_LEVEL_70", 70))
            return false;

        // 2. StoneCrusher (done BEFORE ArchPaladin so /gaiazor is unlocked and Support roles get StoneCrusher for AP bosses)
        if (!RunBracket70StoneCrusher())
            return false;

        // 3. Forge Helm Enhancements (Vim, Examen, Anima, Pneuma)
        if (!RunBracket70ForgeHelms())
            return false;

        // 4. ArchPaladin (F2P chain 5463-5470 -> Buy & Rank 10)
        if (!RunBracket70ArchPaladin())
            return false;

        if (!RankCompositionForArmy("STEP2D_COMPOSITION_END"))
            return false;
        return Army.SyncArmy("STEP2D_COMPLETE") && !Bot.ShouldExit;
    }

    private bool RunBracket70StoneCrusher()
    {
        CoreBots core = CoreBots.Instance;
        UnbankIfOwned("StoneCrusher", "Shaman Armor", "Earth's Song Token");

        bool HasSC() => HasAnyClassInInventory(33394) || HasClassInInventory("StoneCrusher");
        bool HasSCRank10() => HasRank10Class("StoneCrusher");

        // 2a. Verify Arcangrove Rank 10 (already completed in Bracket 30, fallback safety)
        if (
            !RunCooperativeObjective(
                "BRACKET70_SC_ARCANGROVE_REP",
                () => HasSC() || Farm.FactionRank("Arcangrove") >= 10,
                () =>
                {
                    if (HasSC() || Farm.FactionRank("Arcangrove") >= 10)
                        return;

                    SetClass(ClassType.Farm);
                    Farm.ArcangroveREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(
                        targetPlayerName,
                        "*",
                        compositionType: ClassType.Farm,
                        targetMap: "arcangrove"
                    );
                }
            )
        )
            return false;

        // 2b. Kimberly Storyline (/stairway, /beehive, /orchestra, /palooza)
        bool IsMythsongDone() => HasSC() || Farm.FactionRank("Mythsong") >= 10;
        bool IsKimberlyDone() => IsMythsongDone() || core.isCompletedBefore(710, log: false);

        if (!RunCoordinatedKimberlyStory(IsKimberlyDone))
            return false;

        // 2c. Mythsong Rank 10 (Quest 4829 Sugar, Sugar in /beehive killing Stinger)
        if (
            !RunCooperativeObjective(
                "BRACKET70_SC_MYTHSONG_REP",
                IsMythsongDone,
                () =>
                {
                    if (IsMythsongDone())
                        return;

                    SetClass(ClassType.Farm);
                    Farm.MythsongREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(
                        targetPlayerName,
                        "Stinger",
                        compositionType: ClassType.Farm,
                        targetMap: "beehive"
                    );
                }
            )
        )
            return false;

        // 2d. BrightOak Storyline (/rivensylth, /brightoak, /elfhame, /darkheart, /gaiazor up to 4810 so /gaiazor is unlocked for both SC and AP)
        bool IsBrightOakStoryDone() => core.isCompletedBefore(4810, log: false);
        if (!RunCoordinatedBrightOakStory(IsBrightOakStoryDone))
            return false;

        // 2e. Brightoak Rank 10 via Quest 4667 (Unlocking the Guardian's Mouth, MapItem 3984 in /elfhame - pure non-combat!)
        // Avoids CoreFarms.BrightoakREP bug at L2347 (where 'while (Bot.ShouldExit && ...)' skips getting MapItem 3984).
        bool IsBrightoakRepDone() => HasSC() || Farm.FactionRank("Brightoak") >= 10;
        if (
            !RunCooperativeObjective(
                "BRACKET70_SC_BRIGHTOAK_REP",
                IsBrightoakRepDone,
                () =>
                {
                    if (IsBrightoakRepDone())
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    core.Join("elfhame");
                    while (!Bot.ShouldExit && Farm.FactionRank("Brightoak") < 10)
                    {
                        core.EnsureAccept(4667);
                        core.GetMapItem(3984, 1, "elfhame");
                        core.EnsureComplete(4667);
                        Bot.Wait.ForQuestComplete(4667);
                    }
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                }
            )
        )
            return false;

        // 2f. Ensure 150,000 Gold for Shaman Armor (50k) + Earth's Song Token (50k) + Merge overhead
        if (!RunCoordinatedGoldStep("BRACKET70_SC_GOLD", 150000, HasSC))
            return false;

        // 2g. Buy StoneCrusher (33394, shopItemID: 4222) in /gaiazor Shop 1210
        if (
            !RunCoordinatedTurnInStep(
                "BRACKET70_SC_BUY",
                HasSC,
                HasSC,
                () =>
                {
                    UnbankIfOwned("StoneCrusher", "Shaman Armor", "Earth's Song Token");
                    if (HasSC())
                        return;

                    Adv.BuyItem("gaiazor", 1210, 33394, shopItemID: 4222);
                    Bot.Wait.ForItemBuy();
                }
            )
        )
            return false;

        // 2h. Rank StoneCrusher to Rank 10 & refresh party composition
        if (
            !RunCooperativeObjective(
                "BRACKET70_SC_RANK_10",
                HasSCRank10,
                () =>
                {
                    if (!HasSCRank10())
                        RankUpClassForArmy("StoneCrusher");

                    _syncedClassType = ClassType.None;
                    SetClass();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        _syncedClassType = ClassType.None;
        if (!RankCompositionForArmy("BRACKET70_SC_COMPOSITION"))
            return false;
        return !Bot.ShouldExit;
    }

    private bool RunCoordinatedKimberlyStory(
        Func<bool> skipCondition,
        string objectivePrefix = "BRACKET70_SC_KIMBERLY"
    )
    {
        CoordinatedStoryStep[] steps =
        {
            new(
                648,
                "stairway",
                "*",
                c =>
                {
                    c.EnsureAccept(648);
                    c.HuntMonster("stairway", "Grateful Undead", "Grateful Undead Shirt", 4);
                    c.HuntMonster("stairway", "Rock Lobster", "Rock Lobster Tail", 4);
                    c.EnsureComplete(648);
                }
            ),
            new(649, "stairway", "Rock Lobster", c => Story.KillQuest(649, "stairway", "Rock Lobster")),
            new(650, "stairway", "Grateful Undead", c => Story.KillQuest(650, "stairway", "Grateful Undead")),
            new(
                651,
                "stairway",
                "*",
                c =>
                {
                    c.EnsureAccept(651);
                    c.HuntMonster("stairway", "Elwood Bruise", "Defeated Elwood", 1);
                    c.HuntMonster("stairway", "Jake Bruise", "Defeated Jake", 1);
                    c.EnsureComplete(651);
                },
                ClassType.Solo
            ),
            new(658, "beehive", "Stinger", c => Story.KillQuest(658, "beehive", "Stinger")),
            new(659, "beehive", "Killer Queen Bee", c => Story.KillQuest(659, "beehive", "Killer Queen Bee"), ClassType.Solo),
            new(
                660,
                "beehive",
                "*",
                c =>
                {
                    c.EnsureAccept(660);
                    c.KillMonster("beehive", "r6", "Right", "*", "No Shoes!");
                    c.EnsureComplete(660);
                }
            ),
            new(
                661,
                "beehive",
                "*",
                c =>
                {
                    c.Join("beehive");
                    Story.ChainQuest(661);
                },
                isCombat: false
            ),
            new(
                675,
                "orchestra",
                "Mozard",
                c =>
                {
                    c.EnsureAccept(675);
                    c.KillMonster("orchestra", "R7", "Down", "Mozard", "Fire Flea", 15);
                    c.EnsureComplete(675);
                }
            ),
            new(
                676,
                "orchestra",
                "Pachelbel's Cannon ",
                c =>
                {
                    c.EnsureAccept(676);
                    c.KillMonster("orchestra", "R4", "Down", "Pachelbel's Cannon ", "Cannon Powder");
                    c.EnsureComplete(676);
                }
            ),
            new(677, "orchestra", "Mozard", c => Story.KillQuest(677, "orchestra", "Mozard")),
            new(678, "orchestra", "Faust", c => Story.KillQuest(678, "orchestra", "Faust"), ClassType.Solo),
            new(
                4827,
                "stairway",
                "*",
                c =>
                {
                    c.EnsureAccept(4827);
                    c.HuntMonster("stairway", "Rock Lobster", "Lobster Rocked", 5);
                    c.HuntMonster("stairway", "Grateful Undead", "Ungrateful Undead", 5);
                    c.EnsureComplete(4827);
                }
            ),
            new(707, "palooza", "*", c => Story.ChainQuest(707), isCombat: false),
            new(
                709,
                "palooza",
                "Pony Gary Yellow",
                c =>
                {
                    c.EnsureAccept(709);
                    c.HuntMonster("palooza", "Pony Gary Yellow", "Pony Gary Yellow Defeated");
                    c.EnsureComplete(709);
                },
                ClassType.Solo
            ),
            new(
                710,
                "palooza",
                "Kimberly",
                c =>
                {
                    c.EnsureAccept(710);
                    c.HuntMonster("palooza", "Kimberly", "Kimberly Defeated");
                    c.EnsureComplete(710);
                },
                ClassType.Solo
            ),
        };

        return RunCoordinatedStoryChain(
            objectivePrefix,
            steps,
            isEnabled: () => !skipCondition()
        );
    }

    private bool RunCoordinatedBrightOakStory(Func<bool> skipCondition)
    {
        CoreBots core = CoreBots.Instance;
        core.AddDrop(
            "Restoration of Nature Potion",
            "Paddylump's Elixir",
            "Ravinos Token I",
            "Ravinos Token II",
            "Ravinos Token III",
            "Ravinos Token IV",
            "Ravinos Token V",
            "Lapis Token I",
            "Lapis Token II",
            "Lapis Token III",
            "Sparrow's Blood"
        );

        // Part 1: Aelfred in /rivensylth (4637-4644)
        if (!RunBrightOakAelfred(skipCondition, core))
            return false;

        // Part 2: AvenGreywhorl in /brightoak & /elfhame (4466, 4659-4668)
        if (!RunBrightOakAvenGreywhorl(skipCondition, core))
            return false;

        // Part 3: FlixSpiderwhisp, LapisPart1, and RavinosBrightgladePart1 (up to 4700 Defeat the Gaiazor)
        if (!RunBrightOakFlixLapisRavinos(skipCondition, core))
            return false;

        // Part 4: Gaiazor Pastoral Quests (4799-4810) so Nevanna & Gaiazor in /gaiazor are unlocked for ArchPaladin 5470
        bool HasAnyToken(params string[] tokens) => tokens.Any(t => core.CheckInventory(t, toInv: false));
        bool IsRavinos2Done() => skipCondition() || core.isCompletedBefore(4804, log: false);
        if (!IsRavinos2Done())
            UnbankIfOwned("Ravinos Token I", "Ravinos Token II", "Ravinos Token III", "Ravinos Token IV", "Ravinos Token V");

        bool HasRavinosI() => IsRavinos2Done() || HasAnyToken("Ravinos Token I", "Ravinos Token II", "Ravinos Token III", "Ravinos Token IV", "Ravinos Token V");
        if (
            !RunCoordinatedTurnInStep(
                "BRACKET70_SC_BO_4799",
                HasRavinosI,
                HasRavinosI,
                () =>
                {
                    core.AddDrop("Ravinos Token I");
                    core.EnsureAccept(4799);
                    core.GetMapItem(4204, 6, "gaiazor");
                    core.EnsureComplete(4799);
                    Bot.Wait.ForPickup("Ravinos Token I");
                }
            )
        )
            return false;

        bool HasRavinosII() => IsRavinos2Done() || HasAnyToken("Ravinos Token II", "Ravinos Token III", "Ravinos Token IV", "Ravinos Token V");
        if (
            !RunSubgroupCooperativeObjective(
                0,
                "BRACKET70_SC_BO_4800",
                HasRavinosII,
                () =>
                {
                    if (HasRavinosII())
                        return;

                    core.AddDrop("Ravinos Token II");
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(4800);
                    core.HuntMonster("gaiazor", "Wolfwood", "Wolfwood Slain", 4);
                    core.HuntMonster("gaiazor", "Wisterrora", "Wisterrora Slain", 4);
                    core.HuntMonster("gaiazor", "Tree Golem", "Tree Golem Slain", 4);
                    core.EnsureComplete(4800);
                    Bot.Wait.ForPickup("Ravinos Token II");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm, targetMap: "gaiazor");
                },
                targetMap: "gaiazor"
            )
        )
            return false;

        bool HasRavinosIII() => IsRavinos2Done() || HasAnyToken("Ravinos Token III", "Ravinos Token IV", "Ravinos Token V");
        if (
            !RunSubgroupCooperativeObjective(
                0,
                "BRACKET70_SC_BO_4801",
                HasRavinosIII,
                () =>
                {
                    if (HasRavinosIII())
                        return;

                    core.AddDrop("Ravinos Token III");
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(4801);
                    core.HuntMonster("gaiazor", "Tree Golem", "Lapis' Runestones");
                    core.HuntMonster("gaiazor", "Wolfwood", "Flix's Fertilizer");
                    core.HuntMonster("gaiazor", "Wisterrora", "Zephyr's Toolkit");
                    core.EnsureComplete(4801);
                    Bot.Wait.ForPickup("Ravinos Token III");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm, targetMap: "gaiazor");
                },
                targetMap: "gaiazor"
            )
        )
            return false;

        bool HasRavinosIV() => IsRavinos2Done() || HasAnyToken("Ravinos Token IV", "Ravinos Token V");
        if (
            !RunSubgroupCooperativeObjective(
                0,
                "BRACKET70_SC_BO_4802",
                HasRavinosIV,
                () =>
                {
                    if (HasRavinosIV())
                        return;

                    core.AddDrop("Ravinos Token IV");
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(4802);
                    core.HuntMonster("gaiazor", "Tree Golem", "Tree Golem Roots", 5);
                    core.HuntMonster("gaiazor", "Wisterrora", "Wisterrora Thorns", 5);
                    core.GetMapItem(4205, 5, "gaiazor");
                    core.EnsureComplete(4802);
                    Bot.Wait.ForPickup("Ravinos Token IV");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm, targetMap: "gaiazor");
                },
                targetMap: "gaiazor"
            )
        )
            return false;

        bool HasRavinosV() => IsRavinos2Done() || HasAnyToken("Ravinos Token V");
        if (
            !RunCoordinatedHuntStep(
                "BRACKET70_SC_BO_4803_DARKHEART",
                4803,
                "darkheart",
                "Toxic Grove Spider",
                "Grove Spider Silk",
                6,
                isTemp: true,
                role: ClassType.Farm,
                beforeHunt: c => c.AddDrop("Ravinos Token V"),
                isEnabled: () => !HasRavinosV()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_SC_BO_4803_BLOODTUSK",
                4803,
                "bloodtusk",
                "Trollola Plant",
                "Trollola Nectar",
                5,
                isTemp: true,
                role: ClassType.Farm,
                beforeHunt: c => c.AddDrop("Ravinos Token V"),
                isEnabled: () => !HasRavinosV()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_SC_BO_4803_FIRESTORM",
                4803,
                "firestorm",
                "Sulfur Imp",
                "Searbush",
                2,
                isTemp: true,
                role: ClassType.Farm,
                beforeHunt: c => c.AddDrop("Ravinos Token V"),
                isEnabled: () => !HasRavinosV()
            )
            || !RunCoordinatedTurnInStep(
                "BRACKET70_SC_BO_4803_COMPLETE",
                HasRavinosV,
                HasRavinosV,
                () =>
                {
                    core.AddDrop("Ravinos Token V");
                    core.EnsureAccept(4803);
                    core.EnsureComplete(4803);
                    Bot.Wait.ForPickup("Ravinos Token V");
                },
                refarmBeforeRetry: () =>
                {
                    PrepareCombatLoadoutForArmy(ClassType.Farm);
                    core.EnsureAccept(4803);
                    core.HuntMonster("darkheart", "Toxic Grove Spider", "Grove Spider Silk", 6, isTemp: true, log: false);
                    core.HuntMonster("bloodtusk", "Trollola Plant", "Trollola Nectar", 5, isTemp: true, log: false);
                    core.HuntMonster("firestorm", "Sulfur Imp", "Searbush", 2, isTemp: true, log: false);
                }
            )
            || !RunCoordinatedTurnInStep(
                "BRACKET70_SC_BO_4804",
                IsRavinos2Done,
                IsRavinos2Done,
                () => Story.MapItemQuest(4804, "gaiazor", 4206)
            )
        )
            return false;

        // LapisPart2 (4805-4808) + RavinosBrightgladePart3 (4809-4810)
        bool IsLapis2Done() => skipCondition() || core.isCompletedBefore(4808, log: false);
        if (!IsLapis2Done())
            UnbankIfOwned("Lapis Token I", "Lapis Token II", "Lapis Token III", "Sparrow's Blood");

        bool HasLapisI() => IsLapis2Done() || HasAnyToken("Lapis Token I", "Lapis Token II", "Lapis Token III");
        if (
            !RunSubgroupCooperativeObjective(
                0,
                "BRACKET70_SC_BO_4805",
                HasLapisI,
                () =>
                {
                    if (HasLapisI())
                        return;

                    core.AddDrop("Lapis Token I");
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(4805);
                    core.HuntMonster("gaiazor", "Wolfwood", "Wolfwood Twigs", 7);
                    core.HuntMonster("gaiazor", "Wisterrora", "Drop of Wisterrora Ichor");
                    core.EnsureComplete(4805);
                    Bot.Wait.ForPickup("Lapis Token I");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm, targetMap: "gaiazor");
                },
                targetMap: "gaiazor"
            )
        )
            return false;

        // 4806: Outside Assistance requires Sparrow's Blood (Quest 803 in /arcangrove)
        bool HasLapisII() => IsLapis2Done() || HasAnyToken("Lapis Token II", "Lapis Token III");
        bool HasSparrowsBlood() => HasLapisII() || core.CheckInventory("Sparrow's Blood", toInv: false);

        if (
            !RunCoordinatedHuntStep(
                "BRACKET70_SC_BO_803_LILY",
                803,
                "arcangrove",
                "*",
                "Blood Lily",
                30,
                isTemp: true,
                role: ClassType.Farm,
                cell: "LeftBack",
                pad: "Left",
                beforeHunt: c => c.AddDrop("Sparrow's Blood", "Lapis Token II"),
                isEnabled: () => !HasSparrowsBlood()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_SC_BO_803_SNAPDRAKE",
                803,
                "arcangrove",
                "*",
                "Snapdrake",
                17,
                isTemp: true,
                role: ClassType.Farm,
                cell: "RightBack",
                pad: "Left",
                beforeHunt: c => c.AddDrop("Sparrow's Blood", "Lapis Token II"),
                isEnabled: () => !HasSparrowsBlood()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_SC_BO_803_DIRT",
                803,
                "arcangrove",
                "*",
                "DOOM Dirt",
                12,
                isTemp: true,
                role: ClassType.Farm,
                cell: "Back",
                pad: "Left",
                beforeHunt: c => c.AddDrop("Sparrow's Blood", "Lapis Token II"),
                isEnabled: () => !HasSparrowsBlood()
            )
            || !RunCoordinatedTurnInStep(
                "BRACKET70_SC_BO_4806_COMPLETE",
                HasLapisII,
                HasLapisII,
                () =>
                {
                    core.AddDrop("Sparrow's Blood", "Lapis Token II");
                    if (!core.CheckInventory("Sparrow's Blood"))
                    {
                        core.EnsureAccept(803);
                        core.EnsureComplete(803);
                        Bot.Wait.ForPickup("Sparrow's Blood");
                    }
                    core.EnsureAccept(4806);
                    core.EnsureComplete(4806);
                    Bot.Wait.ForPickup("Lapis Token II");
                },
                refarmBeforeRetry: () =>
                {
                    if (core.CheckInventory("Sparrow's Blood"))
                        return;

                    PrepareCombatLoadoutForArmy(ClassType.Farm);
                    core.EnsureAccept(803);
                    core.KillMonster("arcangrove", "LeftBack", "Left", "*", "Blood Lily", 30, isTemp: true, log: false);
                    core.KillMonster("arcangrove", "RightBack", "Left", "*", "Snapdrake", 17, isTemp: true, log: false);
                    core.KillMonster("arcangrove", "Back", "Left", "*", "DOOM Dirt", 12, isTemp: true, log: false);
                }
            )
        )
            return false;

        bool HasLapisIII() => IsLapis2Done() || HasAnyToken("Lapis Token III");
        if (
            !RunCoordinatedTurnInStep(
                "BRACKET70_SC_BO_4807_4808",
                IsLapis2Done,
                IsLapis2Done,
                () =>
                {
                    core.AddDrop("Lapis Token III");
                    core.EnsureAccept(4808);
                    if (!HasLapisIII())
                    {
                        core.EnsureAccept(4807);
                        core.GetMapItem(4207, 1, "gaiazor");
                        core.GetMapItem(4208, 1, "gaiazor");
                        core.GetMapItem(4209, 1, "gaiazor");
                        core.EnsureComplete(4807);
                        Bot.Wait.ForPickup("Lapis Token III");
                    }
                    Story.MapItemQuest(4808, "gaiazor", 4210);
                }
            )
        )
            return false;

        CoordinatedStoryStep[] finalGaiazorSteps =
        {
            new(4809, "gaiazor", "Nevanna", c => Story.KillQuest(4809, "gaiazor", "Nevanna"), ClassType.Solo),
            new(4810, "gaiazor", "Gaiazor", c => Story.KillQuest(4810, "gaiazor", "Gaiazor"), ClassType.Solo),
        };

        return RunCoordinatedStoryChain(
            "BRACKET70_SC_BO_GAIAZOR_BOSS",
            finalGaiazorSteps,
            isEnabled: () => !skipCondition()
        );
    }

    private bool RunBrightOakAelfred(Func<bool> skipCondition, CoreBots core)
    {
        bool IsAelfredDone() => skipCondition() || core.isCompletedBefore(4644, log: false);
        CoordinatedStoryStep[] aelfredSteps =
        {
            new(
                4637,
                "rivensylth",
                "*",
                c =>
                {
                    JoinRivensylthAndTransform(c);
                    Story.MapItemQuest(4637, "rivensylth", 3944);
                },
                isCombat: false
            ),
            new(
                4638,
                "rivensylth",
                "Cave Creeper",
                c =>
                {
                    JoinRivensylthAndTransform(c);
                    Story.KillQuest(4638, "rivensylth", "Cave Creeper");
                },
                skipMapVerify: true
            ),
            new(
                4639,
                "rivensylth",
                "*",
                c =>
                {
                    JoinRivensylthAndTransform(c);
                    Story.MapItemQuest(4639, "rivensylth", 3945, 4);
                },
                isCombat: false
            ),
            new(
                4640,
                "rivensylth",
                "Mushroom",
                c =>
                {
                    JoinRivensylthAndTransform(c);
                    Story.KillQuest(4640, "rivensylth", "Mushroom");
                },
                skipMapVerify: true
            ),
            new(
                4641,
                "pines",
                "Pine Grizzly",
                c =>
                {
                    c.EnsureAccept(4641);
                    JoinRivensylthAndTransform(c);
                    c.GetMapItem(3948, 4, "rivensylth");
                    c.HuntMonster("pines", "Pine Grizzly", "Straw", 3);
                    c.EnsureComplete(4641);
                },
                skipMapVerify: true
            ),
            new(
                4642,
                "rivensylth",
                "Cave Creeper",
                c =>
                {
                    JoinRivensylthAndTransform(c);
                    Story.KillQuest(4642, "rivensylth", "Cave Creeper");
                },
                skipMapVerify: true
            ),
            new(
                4643,
                "rivensylth",
                "*",
                c =>
                {
                    JoinRivensylthAndTransform(c);
                    Story.MapItemQuest(4643, "rivensylth", 3946);
                },
                isCombat: false
            ),
            new(
                4644,
                "rivensylth",
                "Avada",
                c =>
                {
                    JoinRivensylthAndTransform(c);
                    Story.KillQuest(4644, "rivensylth", "Avada");
                },
                ClassType.Solo,
                skipMapVerify: true
            ),
        };

        if (!RunCoordinatedStoryChain("BRACKET70_SC_BO_AELFRED", aelfredSteps, isEnabled: () => !IsAelfredDone()))
            return false;

        return true;
    }

    private bool RunBrightOakAvenGreywhorl(Func<bool> skipCondition, CoreBots core)
    {
        bool IsAvenDone() => skipCondition() || core.isCompletedBefore(4668, log: false);

        if (
            !RunCoordinatedStoryChain(
                "BRACKET70_SC_BO_AVEN1",
                new CoordinatedStoryStep[]
                {
                    new(4466, "brightoak", "Bright Treeant", c => Story.KillQuest(4466, "brightoak", "Bright Treeant")),
                    new(
                        4659,
                        "elfhame",
                        "Ruin Stalker",
                        c =>
                        {
                            c.EnsureAccept(4659);
                            c.GetMapItem(3983, 1, "elfhame");
                            c.HuntMonster("elfhame", "Ruin Stalker", "Ruin Stalker Defeated", 6);
                            c.EnsureComplete(4659);
                        }
                    ),
                },
                isEnabled: () => !IsAvenDone()
            )
        )
            return false;

        // 4660 + NaturePotion(1) -> 4661
        bool Is4661Done() => IsAvenDone() || core.isCompletedBefore(4661, log: false);
        if (!RunNaturePotionStep("BRACKET70_SC_BO_POTION_1", 1, Is4661Done))
            return false;

        if (
            !RunCoordinatedStoryChain(
                "BRACKET70_SC_BO_4661",
                new CoordinatedStoryStep[]
                {
                    new(4661, "elfhame", "Blighted Deer ", c => Story.KillQuest(4661, "elfhame", "Blighted Deer ")),
                },
                isEnabled: () => !Is4661Done()
            )
        )
            return false;

        // 4662: requires Paddylump's Elixir (Quest 820 in /cloister) + Ruin Dweller x12 in /elfhame
        bool Is4662Done() => IsAvenDone() || core.isCompletedBefore(4662, log: false);
        bool HasElixir() => Is4662Done() || core.CheckInventory("Paddylump's Elixir", toInv: false);

        if (
            !RunCoordinatedHuntStep(
                "BRACKET70_SC_BO_820_ACORNENT",
                820,
                "cloister",
                "Acornent",
                "Wiggly Worm",
                15,
                isTemp: true,
                role: ClassType.Farm,
                beforeHunt: c => c.AddDrop("Paddylump's Elixir"),
                isEnabled: () => !HasElixir()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_SC_BO_820_KARASU",
                820,
                "cloister",
                "Karasu",
                "MegaMite",
                10,
                isTemp: true,
                role: ClassType.Farm,
                beforeHunt: c => c.AddDrop("Paddylump's Elixir"),
                isEnabled: () => !HasElixir()
            )
            || !RunCoordinatedTurnInStep(
                "BRACKET70_SC_BO_820_COMPLETE",
                HasElixir,
                HasElixir,
                () =>
                {
                    core.AddDrop("Paddylump's Elixir");
                    core.EnsureAccept(820);
                    core.EnsureComplete(820);
                    Bot.Wait.ForPickup("Paddylump's Elixir");
                },
                refarmBeforeRetry: () =>
                {
                    PrepareCombatLoadoutForArmy(ClassType.Farm);
                    core.EnsureAccept(820);
                    core.HuntMonster("cloister", "Acornent", "Wiggly Worm", 15, isTemp: true, log: false);
                    core.HuntMonster("cloister", "Karasu", "MegaMite", 10, isTemp: true, log: false);
                }
            )
        )
            return false;

        if (
            !RunCoordinatedStoryChain(
                "BRACKET70_SC_BO_4662",
                new CoordinatedStoryStep[]
                {
                    new(
                        4662,
                        "elfhame",
                        "Ruin Dweller",
                        c =>
                        {
                            c.EnsureAccept(4662);
                            c.HuntMonster("elfhame", "Ruin Dweller", "Ruin Dweller Defeated", 12);
                            c.EnsureComplete(4662);
                        }
                    ),
                },
                isEnabled: () => !Is4662Done()
            )
        )
            return false;

        // 4663 (needs NaturePotion(2)) + 4664
        bool Is4664Done() => IsAvenDone() || core.isCompletedBefore(4664, log: false);
        bool Is4663Done() => Is4664Done() || core.isCompletedBefore(4663, log: false);
        if (!RunNaturePotionStep("BRACKET70_SC_BO_POTION_2", 2, Is4663Done))
            return false;

        if (
            !RunCoordinatedStoryChain(
                "BRACKET70_SC_BO_4663_4664",
                new CoordinatedStoryStep[]
                {
                    new(
                        4663,
                        "elfhame",
                        "Wolfrider",
                        c =>
                        {
                            c.EnsureAccept(4663);
                            c.HuntMonster("elfhame", "Wolfrider", "Wolfrider Maimed", 4);
                            c.EnsureComplete(4663);
                        }
                    ),
                    new(4664, "elfhame", "Ratawampus", c => Story.KillQuest(4664, "elfhame", "Ratawampus")),
                },
                isEnabled: () => !Is4664Done()
            )
        )
            return false;

        // 4665 (needs NaturePotion(3))
        bool Is4665Done() => IsAvenDone() || core.isCompletedBefore(4665, log: false);
        if (!RunNaturePotionStep("BRACKET70_SC_BO_POTION_3", 3, Is4665Done))
            return false;

        if (
            !RunCoordinatedStoryChain(
                "BRACKET70_SC_BO_4665",
                new CoordinatedStoryStep[]
                {
                    new(
                        4665,
                        "elfhame",
                        "*",
                        c =>
                        {
                            c.EnsureAccept(4665);
                            c.HuntMonster("elfhame", "Ratawampus", "Ratawampus Cleared", 2);
                            c.HuntMonster("elfhame", "Ruin Dweller", "Ruin Dweller Cleared", 3);
                            c.EnsureComplete(4665);
                        }
                    ),
                },
                isEnabled: () => !Is4665Done()
            )
        )
            return false;

        // 4666 (needs NaturePotion(4)), 4667, 4668
        bool Is4666Done() => IsAvenDone() || core.isCompletedBefore(4666, log: false);
        if (!RunNaturePotionStep("BRACKET70_SC_BO_POTION_4", 4, Is4666Done))
            return false;

        if (
            !RunCoordinatedStoryChain(
                "BRACKET70_SC_BO_4666_4668",
                new CoordinatedStoryStep[]
                {
                    new(
                        4666,
                        "elfhame",
                        "Ruin Stalker",
                        c =>
                        {
                            c.EnsureAccept(4666);
                            c.KillMonster("elfhame", "r2", "Left", "Ruin Stalker", "Ruin Stalker Contained", 6);
                            c.EnsureComplete(4666);
                        }
                    ),
                    new(4667, "elfhame", "*", c => Story.MapItemQuest(4667, "elfhame", 3984), isCombat: false),
                    new(4668, "elfhame", "Guardian Spirit", c => Story.KillQuest(4668, "elfhame", "Guardian Spirit"), ClassType.Solo),
                },
                isEnabled: () => !IsAvenDone()
            )
        )
            return false;

        return true;
    }

    private bool RunBrightOakFlixLapisRavinos(Func<bool> skipCondition, CoreBots core)
    {
        bool IsGaiazor4700Done() => skipCondition() || core.isCompletedBefore(4700, log: false);
        CoordinatedStoryStep[] darkheartSteps =
        {
            new(4469, "brightoak", "Hootbear", c => Story.KillQuest(4469, "brightoak", "Hootbear")),
            new(
                4470,
                "brightoak",
                "Brightpool Guardian",
                c =>
                {
                    c.EnsureAccept(4470);
                    c.GetMapItem(3667, 5, "brightoak");
                    c.HuntMonster("brightoak", "Brightpool Guardian", "Brightpool Subdued", 9);
                    c.EnsureComplete(4470);
                }
            ),
            new(
                4467,
                "brightoak",
                "Grove Spore",
                c =>
                {
                    c.EnsureAccept(4467);
                    c.GetMapItem(3666, 10, "brightoak");
                    c.HuntMonster("brightoak", "Grove Spore", "Herbal Spore", 10);
                    c.EnsureComplete(4467);
                }
            ),
            new(4468, "brightoak", "Twisted Goblin", c => Story.KillQuest(4468, "brightoak", "Twisted Goblin")),
            new(
                4463,
                "brightoak",
                "*",
                c =>
                {
                    c.EnsureAccept(4463);
                    c.KillMonster("brightoak", "r2", "Left", "Wolfwood", "Corrupted Fang", 2);
                    c.KillMonster("brightoak", "r3", "Left", "Hootbear", "Shriveled Claw", 4);
                    c.KillMonster("brightoak", "r6", "Left", "Tainted Earth", "Muddy Vial", 2);
                    c.EnsureComplete(4463);
                }
            ),
            new(4692, "darkheart", "*", c => Story.MapItemQuest(4692, "darkheart", 4052), isCombat: false),
            new(4693, "darkheart", "Mutated Leech", c => Story.KillQuest(4693, "darkheart", "Mutated Leech")),
            new(4694, "darkheart", "Mutated Leech", c => Story.KillQuest(4694, "darkheart", "Mutated Leech")),
            new(
                4695,
                "darkheart",
                "Wisterrora",
                c =>
                {
                    c.EnsureAccept(4695);
                    c.GetMapItem(4053, 6, "darkheart");
                    c.HuntMonster("darkheart", "Wisterrora", "Wisterrora Defeated", 5);
                    c.EnsureComplete(4695);
                }
            ),
            new(
                4696,
                "darkheart",
                "Toxic Grove Spider",
                c =>
                {
                    c.EnsureAccept(4696);
                    c.GetMapItem(4054, 6, "darkheart");
                    c.HuntMonster("darkheart", "Toxic Grove Spider", "Toxic Grove Spider Defeated", 7);
                    c.EnsureComplete(4696);
                }
            ),
            new(
                4697,
                "brightoak",
                "Brightpool Guardian",
                c =>
                {
                    c.EnsureAccept(4697);
                    c.GetMapItem(4055, 7, "darkheart");
                    c.HuntMonster("brightoak", "Brightpool Guardian", "Brightpool Core Retrieved", 7);
                    c.EnsureComplete(4697);
                },
                skipMapVerify: true
            ),
            new(
                4698,
                "darkheart",
                "*",
                c =>
                {
                    c.EnsureAccept(4698);
                    c.KillMonster("darkheart", "Enter", "Spawn", "Tainted Earth", "Tainted Earth Removed", 8);
                    c.KillMonster("darkheart", "r2", "Left", "Toxic Grove Spider", "Toxic Grove Spider Dispatched", 5);
                    c.KillMonster("darkheart", "Enter", "Spawn", "Mutated Leech", "Mutated Leech Slain", 6);
                    c.EnsureComplete(4698);
                }
            ),
            new(4699, "darkheart", "*", c => Story.MapItemQuest(4699, "darkheart", 4056), isCombat: false),
            new(4700, "darkheart", "Gaiazor", c => Story.KillQuest(4700, "darkheart", "Gaiazor"), ClassType.Solo),
        };

        if (!RunCoordinatedStoryChain("BRACKET70_SC_BO_DARKHEART", darkheartSteps, isEnabled: () => !IsGaiazor4700Done()))
            return false;

        return true;
    }

    private void JoinRivensylthAndTransform(CoreBots core)
    {
        core.Join("rivensylth");
        Bot.Map.GetMapItem(3935);
        core.Sleep(300);
        core.SendPackets($"%xt%zm%equipItem%{Bot.Map.RoomID}%32057%");
        core.Sleep(300);
    }

    private bool RunNaturePotionStep(string objectiveName, int quant, Func<bool> skipCheck)
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => skipCheck() || core.CheckInventory("Restoration of Nature Potion", quant, toInv: false);

        return RunSubgroupCooperativeObjective(
            0,
            objectiveName,
            IsDone,
            () =>
            {
                if (IsDone())
                    return;

                core.AddDrop("Restoration of Nature Potion");
                SetClass(ClassType.Farm);
                while (!Bot.ShouldExit && !core.CheckInventory("Restoration of Nature Potion", quant))
                {
                    core.EnsureAccept(4660);
                    core.BuyItem("sandsea", 245, "Water of Life");
                    core.KillMonster("brightoak", "r2", "Left", "Bright Treeant", "Bright Ore", 3);
                    core.KillMonster("brightoak", "r2", "Left", "Wolfwood", "Herbal Remedy", 4);
                    core.EnsureComplete(4660);
                    Bot.Wait.ForPickup("Restoration of Nature Potion");
                }
            },
            (targetPlayerNumber, targetPlayerName) =>
            {
                Army.CoordinateFollowAndCombat(
                    targetPlayerName,
                    "*",
                    compositionType: ClassType.Farm,
                    targetMap: "brightoak"
                );
            },
                targetMap: "brightoak"
        );
    }

    private bool RunBracket70ForgeHelms()
    {
        CoreBots core = CoreBots.Instance;
        bool AllHelmsDone() =>
            core.isCompletedBefore(8824, log: false)
            && core.isCompletedBefore(8825, log: false)
            && core.isCompletedBefore(8826, log: false)
            && core.isCompletedBefore(8827, log: false);

        // 3a. Blacksmithing Rank 7 (up to 20 shared rounds of Quest 8736 from Rank 5 to Rank 7)
        if (
            !RunCoordinatedBlacksmithingRankStep(
                "BRACKET70_FORGE_HELM_BS7",
                7,
                22,
                AllHelmsDone
            )
        )
            return false;

        // 3b. Vim [8824] (Rogue Rank 10 + 250x Ethereal Essence)
        if (!RunSingleForgeHelmUnlockStep("BRACKET70_FORGE_VIM", 8824, "Rogue", 172, 250))
            return false;

        // 3c. Examen [8825] (Healer Rank 10 + 250x Ethereal Essence)
        if (!RunSingleForgeHelmUnlockStep("BRACKET70_FORGE_EXAMEN", 8825, "Healer", 176, 250))
            return false;

        // 3d. Anima [8826] (Warrior Rank 10 + 650x Ethereal Essence)
        if (!RunSingleForgeHelmUnlockStep("BRACKET70_FORGE_ANIMA", 8826, "Warrior", 170, 650))
            return false;

        // 3e. Pneuma [8827] (Mage Rank 10 + 650x Ethereal Essence)
        if (!RunSingleForgeHelmUnlockStep("BRACKET70_FORGE_PNEUMA", 8827, "Mage", 174, 650))
            return false;

        // 3f. Re-run SmartEnhance so all accounts apply their unlocked Forge Helm enhancements
        return RunCoordinatedTurnInStep(
            "BRACKET70_FORGE_HELM_ENHANCE",
            () => false,
            () => true,
            () =>
            {
                if (!ShouldPreserveEquippedGear() && !IsDisableAutoEnhanceEnabled())
                {
                    string? currentClass = Bot.Player.CurrentClass?.Name;
                    if (!string.IsNullOrWhiteSpace(currentClass))
                    {
                        ApplyAndRecordSmartEnhance(currentClass);
                        Army.StartClassSkills(currentClass);
                    }
                }
            }
        );
    }

    private bool RunSingleForgeHelmUnlockStep(
        string objectivePrefix,
        int questId,
        string starterClassName,
        int classhallaShopId,
        int etherealEssenceQuant
    )
    {
        CoreBots core = CoreBots.Instance;
        bool IsQuestDone() => core.isCompletedBefore(questId, log: false);

        if (
            !RunStarterClassRank10ForForgeStep(
                $"{objectivePrefix}_CLASS",
                starterClassName,
                classhallaShopId,
                IsQuestDone
            )
        )
            return false;

        ApplySubgroupRoomSettings(4);
        try
        {
            if (
                !RunCoordinatedHuntStep(
                    $"{objectivePrefix}_ESSENCE",
                    questId,
                    "towerofdoom10",
                    "*",
                    "Ethereal Essence",
                    etherealEssenceQuant,
                    isTemp: false,
                    role: ClassType.Farm,
                    cell: "r8",
                    pad: "Left",
                    softRetryLimit: 0,
                    beforeHunt: _ =>
                    {
                        ApplyCurrentArmyRoomSettings();
                        UnbankIfOwned(starterClassName, "Ethereal Essence");
                    },
                    isEnabled: () => !IsQuestDone()
                )
            )
                return false;
        }
        finally
        {
            ApplyArmyRoomSettings();
        }

        return RunCoordinatedTurnInStep(
            $"{objectivePrefix}_COMPLETE",
            IsQuestDone,
            IsQuestDone,
            () =>
            {
                UnbankIfOwned(starterClassName, "Ethereal Essence");
                core.EnsureAccept(questId);
                core.EnsureComplete(questId);
                core.Logger($"Enhancement Unlocked: {objectivePrefix} [{questId}]");
            }
        );
    }

    private bool RunStarterClassRank10ForForgeStep(
        string objectivePrefix,
        string className,
        int classhallaShopId,
        Func<bool> isForgeQuestDone
    )
    {
        CoreBots core = CoreBots.Instance;
        UnbankIfOwned(className);

        bool HasStarterClass() => isForgeQuestDone() || HasClassInInventory(className);
        bool HasStarterRank10() => isForgeQuestDone() || HasRank10Class(className);

        if (
            !RunCoordinatedTurnInStep(
                $"{objectivePrefix}_BUY",
                HasStarterClass,
                HasStarterClass,
                () =>
                {
                    UnbankIfOwned(className);
                    if (HasStarterClass())
                        return;

                    core.BuyItem("classhalla", classhallaShopId, className);
                    Bot.Wait.ForItemBuy();
                }
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                $"{objectivePrefix}_RANK10",
                HasStarterRank10,
                () =>
                {
                    if (!HasStarterRank10())
                        RankUpClassForArmy(className);

                    _syncedClassType = ClassType.None;
                    SetClass();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        _syncedClassType = ClassType.None;
        SetClass();
        return !Bot.ShouldExit;
    }

    private bool RunBracket70ArchPaladin()
    {
        CoreBots core = CoreBots.Instance;
        UnbankIfOwned("ArchPaladin", "Stone Paladin Armor", "Exalted Paladin Seal");
        core.EnsureLoad(5463, 5464, 5465, 5466, 5467, 5468, 5469, 5470);

        bool HasAP() => HasAnyClassInInventory(36920) || HasClassInInventory("ArchPaladin");
        bool HasAPRank10() => HasRank10Class("ArchPaladin");

        // 4a. Good Rank 10
        if (!RunArchPaladinGoodRank10(HasAP, core))
            return false;

        // 4b. Quest 5463: A Strong Base (Stone Paladin Armor in /temple Shop 288 + Exalted Paladin Seal in /darkthronehub Shop 1308 for 500k Gold)
        if (!RunArchPaladin5463StrongBase(HasAP, core))
            return false;

        // 4c. Quest 5464: Proof of Valor
        if (!RunArchPaladin5464ProofOfValor(HasAP, core))
            return false;

        // 4d. Quest 5465: Mastering the Arcane
        if (!RunArchPaladin5465MasteringTheArcane(HasAP, core))
            return false;

        // 4e. Quest 5466: For Those Who Have Fallen
        if (!RunArchPaladin5466ForThoseWhoHaveFallen(HasAP, core))
            return false;

        // 4f. Quest 5467: Commandment
        if (!RunArchPaladin5467Commandment(HasAP, core))
            return false;

        // 4g. Quest 5468: Hymn of Light
        if (!RunArchPaladin5468HymnOfLight(HasAP, core))
            return false;

        // 4h. Quest 5469: Righteous Seal (XansLair + Shurpu Ring Guardian + SpellCrafting Rank 8 Scroll of Ethereal Slumber + Golden Caster + Pettivox)
        if (!RunArchPaladin5469RighteousSeal(HasAP, core))
            return false;

        // 4i. Quest 5470: Sacred Magic: Eden
        if (!RunArchPaladin5470SacredMagicEden(HasAP, core))
            return false;

        // 4j. Buy ArchPaladin (36920, shopItemID: 21833) in /darkthronehub Shop 1303 (Room Limit: 1 -> non-combat barrier)
        if (!RunArchPaladinBuy(HasAP, core))
            return false;

        // 4k. Rank ArchPaladin to Rank 10 & refresh party composition
        if (!RunArchPaladinRank10(HasAPRank10))
            return false;
        return !Bot.ShouldExit;
    }

    private bool RunArchPaladinGoodRank10(Func<bool> HasAP, CoreBots core)
    {
        bool IsGoodRank4() => HasAP() || Farm.FactionRank("Good") >= 4;
        bool IsGoodRank10() => HasAP() || Farm.FactionRank("Good") >= 10;

        if (
            !RunCooperativeObjective(
                "BRACKET70_AP_GOOD_REP_4",
                IsGoodRank4,
                () =>
                {
                    if (IsGoodRank4())
                        return;

                    core.ChangeAlignment(Alignment.Good);
                    SetClass(ClassType.Farm);
                    Farm.GoodREP(4);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(
                        targetPlayerName,
                        "*",
                        compositionType: ClassType.Farm,
                        targetMap: "swordhavenbridge"
                    );
                }
            )
            || !RunCooperativeObjective(
                "BRACKET70_AP_GOOD_REP_10",
                IsGoodRank10,
                () =>
                {
                    if (IsGoodRank10())
                        return;

                    core.ChangeAlignment(Alignment.Good);
                    SetClass(ClassType.Farm);
                    Farm.GoodREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(
                        targetPlayerName,
                        "*",
                        compositionType: ClassType.Farm,
                        targetMap: "castleundead"
                    );
                }
            )
        )
            return false;

        return true;
    }

    private bool RunArchPaladin5463StrongBase(Func<bool> HasAP, CoreBots core)
    {
        bool Is5463Done() => HasAP() || core.isCompletedBefore(5463, log: false) || Bot.Quests.IsUnlocked(5467);
        if (
            !RunCoordinatedGoldStep("BRACKET70_AP_5463_GOLD", 550000, Is5463Done)
            || !RunCoordinatedTurnInStep(
                "BRACKET70_AP_5463_COMPLETE",
                Is5463Done,
                Is5463Done,
                () =>
                {
                    Story.BuyQuest(5463, "temple", 288, "Stone Paladin Armor");
                    if (!Is5463Done())
                    {
                        if (Bot.Player.Gold < 500000)
                            Farm.Gold(500000);
                        Story.BuyQuest(5463, "darkthronehub", 1308, "Exalted Paladin Seal");
                    }
                }
            )
        )
            return false;

        return true;
    }

    private bool RunArchPaladin5464ProofOfValor(Func<bool> HasAP, CoreBots core)
    {
        bool Is5464Done() => HasAP() || core.isCompletedBefore(5464, log: false) || Bot.Quests.IsUnlocked(5467);
        if (!EnsureLoyalFollowerUnlocked("BRACKET70_AP"))
            return false;

        if (
            !RunCoordinatedHuntStep(
                "BRACKET70_AP_5464_UNDEAD_ENERGY",
                5464,
                "battleunderb",
                "*",
                "Undead Energy",
                1000,
                isTemp: false,
                role: ClassType.Farm,
                softRetryLimit: 0,
                beforeHunt: _ => UnbankIfOwned("Undead Energy"),
                isEnabled: () => !Is5464Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5464_BINKY",
                5464,
                "doomvault",
                "Binky",
                "Binky's Uni-horn",
                1,
                isTemp: false,
                role: ClassType.Solo,
                cell: "r5",
                pad: "Left",
                softRetryLimit: 0,
                beforeHunt: _ => UnbankIfOwned("Binky's Uni-horn"),
                isEnabled: () => !Is5464Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5464_MOYA",
                5464,
                "banished",
                "Desterrat Moya",
                "Desterrat Moya Tentacle",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !Is5464Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5464_DREADHAVEN",
                5464,
                "dreadfight",
                "*",
                "Dreadhaven Helm",
                1,
                isTemp: true,
                role: ClassType.Solo,
                cell: "Enter",
                pad: "Spawn",
                softRetryLimit: 0,
                isEnabled: () => !Is5464Done()
            )
        )
            return false;

        // DoomKitten Claw (anti-crit fight using DragonSoul Shinobi / Blaze Binder / StoneCrusher DoT rotation "3 | 1 | 4", room cap 6 -> subgroup 4)
        bool HasDoomKittenClaw() => Is5464Done() || Bot.TempInv.Contains("DoomKitten Claw");
        ApplySubgroupRoomSettings(4);
        try
        {
            if (
                !RunCooperativeObjective(
                    "BRACKET70_AP_5464_DOOMKITTEN",
                    HasDoomKittenClaw,
                    () =>
                    {
                        if (HasDoomKittenClaw())
                            return;

                        ApplyCurrentArmyRoomSettings();
                        core.EnsureAccept(5464);
                        KillDoomKittenForArmy("DoomKitten Claw", 1, isTemp: true);
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        ApplyCurrentArmyRoomSettings();
                        Army.CoordinateFollowAndCombat(
                            targetPlayerName,
                            "DoomKitten",
                            compositionType: ClassType.Solo,
                            targetMap: "doomkitten"
                        );
                    },
                    maxPlayersPerSubgroup: 4,
                    resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("doomkitten"),
                    prepareForCombat: () =>
                    {
                        ApplyCurrentArmyRoomSettings();
                        PrepareCombatLoadoutForArmy(ClassType.Solo, "doomkitten");
                    }
                )
            )
                return false;
        }
        finally
        {
            ApplyArmyRoomSettings();
        }

        _syncedClassType = ClassType.None;
        SetClass();

        // Vordred's Skull (/vordredboss is Room Limit: 1 in SoloOnlyMaps; helpers wait cleanly while active account solos Vordred)
        if (
            !RunCoordinatedHuntStep(
                "BRACKET70_AP_5464_VORDRED",
                5464,
                "vordredboss",
                "Vordred",
                "Vordred's Skull",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                beforeHunt: _ => UnbankIfOwned("Vordred's Skull"),
                isEnabled: () => !Is5464Done()
            )
            || !RunCoordinatedTurnInStep(
                "BRACKET70_AP_5464_COMPLETE",
                Is5464Done,
                Is5464Done,
                () =>
                {
                    core.EnsureAccept(5464);
                    core.EnsureComplete(5464);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunArchPaladin5465MasteringTheArcane(Func<bool> HasAP, CoreBots core)
    {
        bool Is5465Done() => HasAP() || core.isCompletedBefore(5465, log: false) || Bot.Quests.IsUnlocked(5467);
        bool HasPyromancerArtifact() => Is5465Done() || core.CheckInventory("Pyromancer Artifact", toInv: false);

        if (
            !RunSubgroupCooperativeObjective(
                0,
                "BRACKET70_AP_5465_XAN",
                HasPyromancerArtifact,
                () =>
                {
                    if (HasPyromancerArtifact())
                        return;

                    core.AddDrop("Pyromancer Artifact");
                    core.EnsureAccept(5465);
                    SetClass(ClassType.Solo);
                    core.KillMonster("xantown", "r8", "Left", "Xan", "Pyromancer Artifact", isTemp: false);
                    if (Bot.Map.Name == "xantown")
                        core.Jump("r12", "Left");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "Xan", targetMap: "xantown");
                },
                prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Solo, "xantown"),
                targetMap: "xantown"
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5465_DRACOLICH",
                5465,
                "dragonheart",
                "Proto-Air Dracolich",
                "Zephyrus Manifesto",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !Is5465Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5465_KAROK",
                5465,
                "northstar",
                "Karok The Fallen",
                "Karok's Glaceran Gem",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !Is5465Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5465_KIBBLE",
                5465,
                "thirdspell",
                "Mana Phoenix",
                "Nightmare Kibble",
                200,
                isTemp: false,
                role: ClassType.Farm,
                softRetryLimit: 0,
                isEnabled: () => !Is5465Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5465_THUNDERFANG",
                5465,
                "thunderfang",
                "Lightning Ball",
                "Condensed Energy",
                1,
                isTemp: false,
                role: ClassType.Farm,
                softRetryLimit: 0,
                isEnabled: () => !Is5465Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5465_DOWNWARD",
                5465,
                "downward",
                "Crystal Mana Construct",
                "Crystallized Mana Catalyst",
                1,
                isTemp: false,
                role: ClassType.Solo,
                cell: "r11",
                pad: "Right",
                softRetryLimit: 0,
                isEnabled: () => !Is5465Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5465_FARM",
                5465,
                "farm",
                "Treeant",
                "Just the Perfect Stick",
                1,
                isTemp: false,
                role: ClassType.Farm,
                softRetryLimit: 0,
                isEnabled: () => !Is5465Done()
            )
            || !RunCoordinatedTurnInStep(
                "BRACKET70_AP_5465_COMPLETE",
                Is5465Done,
                Is5465Done,
                () =>
                {
                    core.EnsureAccept(5465);
                    core.EnsureComplete(5465);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunArchPaladin5466ForThoseWhoHaveFallen(Func<bool> HasAP, CoreBots core)
    {
        bool Is5466Done() => HasAP() || core.isCompletedBefore(5466, log: false) || Bot.Quests.IsUnlocked(5467);
        bool HasHolyHandGrenade() => Is5466Done() || core.CheckInventory("Holy Hand Grenade", toInv: false);

        if (
            !RunCoordinatedTurnInStep(
                "BRACKET70_AP_5466_GRENADE",
                HasHolyHandGrenade,
                HasHolyHandGrenade,
                () =>
                {
                    core.EnsureAccept(5466);
                    core.BuyItem("castle", 88, "Holy Hand Grenade");
                }
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5466_MANOR",
                5466,
                "manor",
                "Bird of Paradise",
                "Feather of Paradise",
                20,
                isTemp: false,
                role: ClassType.Farm,
                softRetryLimit: 0,
                isEnabled: () => !Is5466Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5466_DOOMWOOD",
                5466,
                "doomwood",
                "*",
                "Shoelace of a Fallen Paladin",
                77,
                isTemp: false,
                role: ClassType.Farm,
                cell: "r6",
                pad: "Right",
                softRetryLimit: 0,
                isEnabled: () => !Is5466Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5466_FOTIA",
                5466,
                "fotia",
                "Amia the Cult Leader",
                "Eternity Flame",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !Is5466Done()
            )
            || !RunCoordinatedTurnInStep(
                "BRACKET70_AP_5466_COMPLETE",
                Is5466Done,
                Is5466Done,
                () =>
                {
                    core.EnsureAccept(5466);
                    core.EnsureComplete(5466);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunArchPaladin5467Commandment(Func<bool> HasAP, CoreBots core)
    {
        bool Is5467Done() => HasAP() || core.isCompletedBefore(5467, log: false);
        if (
            !RunCoordinatedHuntStep(
                "BRACKET70_AP_5467_BRIGHTFALL",
                5467,
                "brightfall",
                "Painadin Overlord",
                "Skill Observed",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !Is5467Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5467_CITADEL",
                5467,
                "citadel",
                "Grand Inquisitor",
                "Spirit of Vindication",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !Is5467Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5467_ALLIANCE",
                5467,
                "alliance",
                "Good Lieutenant",
                "Radiant Blade Enhancement",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !Is5467Done()
            )
            || !RunCoordinatedTurnInStep(
                "BRACKET70_AP_5467_COMPLETE",
                Is5467Done,
                Is5467Done,
                () =>
                {
                    core.EnsureAccept(5467);
                    core.EnsureComplete(5467);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunArchPaladin5468HymnOfLight(Func<bool> HasAP, CoreBots core)
    {
        bool Is5468Done() => HasAP() || core.isCompletedBefore(5468, log: false);
        if (
            !RunCoordinatedHuntStep(
                "BRACKET70_AP_5468_LIONFANG",
                5468,
                "poisonforest",
                "Xavier Lionfang",
                "Divine Elixir",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !Is5468Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5468_ULTRAALTEON",
                5468,
                "ultraalteon",
                "Ultra Chaos Alteon",
                "Prayer of Salvation",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !Is5468Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5468_NEWFINALE",
                5468,
                "newfinale",
                "Alliance Healer",
                "Acolyte's Braille",
                1,
                isTemp: false,
                role: ClassType.Farm,
                softRetryLimit: 0,
                isEnabled: () => !Is5468Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5468_SKYTOWER",
                5468,
                "skytower",
                "Dove",
                "Innocence",
                25,
                isTemp: false,
                role: ClassType.Farm,
                softRetryLimit: 0,
                isEnabled: () => !Is5468Done()
            )
            || !RunCoordinatedTurnInStep(
                "BRACKET70_AP_5468_COMPLETE",
                Is5468Done,
                Is5468Done,
                () =>
                {
                    core.EnsureAccept(5468);
                    core.EnsureComplete(5468);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunArchPaladin5469RighteousSeal(Func<bool> HasAP, CoreBots core)
    {
        bool Is5469Done() => HasAP() || core.isCompletedBefore(5469, log: false);
        bool IsXansLairSkip() => Is5469Done() || core.CheckInventory("Fists of Fire", toInv: false);

        if (!RunCoordinatedXansLairStory(IsXansLairSkip))
            return false;

        if (
            !RunCoordinatedHuntStep(
                "BRACKET70_AP_5469_SHURPU",
                5469,
                "xancave",
                "Shurpu Ring Guardian",
                "Fists of Fire",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                beforeHunt: c => c.AddDrop("Scroll of Ethereal Slumber", "Fists of Fire", "Holy Magic Attunement", "Ring of Mana Transposition"),
                isEnabled: () => !Is5469Done()
            )
        )
            return false;

        if (!RunCoordinatedSpellCraftingRank8AndSlumber(() => Is5469Done()))
            return false;

        if (
            !RunCoordinatedHuntStep(
                "BRACKET70_AP_5469_ONSLAUGHT",
                5469,
                "onslaughttower",
                "Golden Caster",
                "Holy Magic Attunement",
                1,
                isTemp: false,
                role: ClassType.Farm,
                softRetryLimit: 0,
                isEnabled: () => !Is5469Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5469_PALACE",
                5469,
                "palace",
                "Pettivox",
                "Ring of Mana Transposition",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !Is5469Done()
            )
            || !RunCoordinatedTurnInStep(
                "BRACKET70_AP_5469_COMPLETE",
                Is5469Done,
                Is5469Done,
                () =>
                {
                    core.EnsureAccept(5469);
                    core.EnsureComplete(5469);
                    core.SellItem("Scroll of Ethereal Slumber", all: true);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunArchPaladin5470SacredMagicEden(Func<bool> HasAP, CoreBots core)
    {
        bool Is5470Done() => HasAP() || core.isCompletedBefore(5470, log: false);
        if (
            !RunCoordinatedHuntStep(
                "BRACKET70_AP_5470_SERAPH",
                5470,
                "seraph",
                "Adventus",
                "Sacred Tome",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !Is5470Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5470_MARSH",
                5470,
                "marsh",
                "Marsh Tree",
                "Paladaffodil",
                25,
                isTemp: false,
                role: ClassType.Farm,
                softRetryLimit: 0,
                isEnabled: () => !Is5470Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5470_WANDERS",
                5470,
                "wanders",
                "Lotus Spider",
                "Spirit Lotus",
                25,
                isTemp: false,
                role: ClassType.Farm,
                cell: "r5",
                pad: "Left",
                softRetryLimit: 0,
                isEnabled: () => !Is5470Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5470_BLOODTUSK",
                5470,
                "bloodtusk",
                "Trollola Plant",
                "Radiant Magnolia",
                25,
                isTemp: false,
                role: ClassType.Farm,
                softRetryLimit: 0,
                isEnabled: () => !Is5470Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5470_GAIAZOR_WISTERRORA",
                5470,
                "gaiazor",
                "Wisterrora",
                "Cyanoblossom",
                25,
                isTemp: false,
                role: ClassType.Farm,
                softRetryLimit: 0,
                isEnabled: () => !Is5470Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5470_GAIAZOR_NEVANNA",
                5470,
                "gaiazor",
                "Nevanna",
                "BrightOak Forest Sapling",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !Is5470Done()
            )
            || !RunCoordinatedHuntStep(
                "BRACKET70_AP_5470_INFERNALSPIRE",
                5470,
                "infernalspire",
                "Malxas",
                "Forbidden Demon Seal",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !Is5470Done()
            )
            || !RunCoordinatedTurnInStep(
                "BRACKET70_AP_5470_COMPLETE",
                Is5470Done,
                Is5470Done,
                () =>
                {
                    core.EnsureAccept(5470);
                    core.EnsureComplete(5470);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunArchPaladinBuy(Func<bool> HasAP, CoreBots core)
    {
        if (
            !RunCoordinatedTurnInStep(
                "BRACKET70_AP_BUY",
                HasAP,
                HasAP,
                () =>
                {
                    UnbankIfOwned("ArchPaladin");
                    if (HasAP())
                        return;

                    core.BuyItem("darkthronehub", 1303, 36920, shopItemID: 21833);
                    Bot.Wait.ForItemBuy();
                }
            )
        )
            return false;

        return true;
    }

    private bool RunArchPaladinRank10(Func<bool> HasAPRank10)
    {
        if (
            !RunCooperativeObjective(
                "BRACKET70_AP_RANK_10",
                HasAPRank10,
                () =>
                {
                    if (!HasAPRank10())
                        RankUpClassForArmy("ArchPaladin");

                    _syncedClassType = ClassType.None;
                    SetClass();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        _syncedClassType = ClassType.None;
        if (!RankCompositionForArmy("BRACKET70_AP_COMPOSITION"))
            return false;

        return true;
    }

    private void KillDoomKittenForArmy(string itemName, int quant = 1, bool isTemp = true)
    {
        CoreBots core = CoreBots.Instance;
        if (isTemp ? Bot.TempInv.Contains(itemName, quant) : core.CheckInventory(itemName, quant))
            return;

        if (!isTemp)
            core.AddDrop(itemName);

        LeaveCombatRoomForEquipmentChange();
        UnbankIfOwned("DragonSoul Shinobi", "Shadow Dragon Shinobi", "Blaze Binder", "StoneCrusher");

        string chosenClass = "StoneCrusher";
        string skillRotation = "3 | 1 | 4";

        if (HasClassInInventory("DragonSoul Shinobi"))
        {
            chosenClass = "DragonSoul Shinobi";
            skillRotation = "4 | 1 | 3M<30 | 2H<30";
        }
        else if (HasClassInInventory("Blaze Binder"))
        {
            chosenClass = "Blaze Binder";
            skillRotation = "3 | 4 | 2";
        }

        if (HasClassInInventory(chosenClass))
        {
            EnsureCombatEnhancementReady(chosenClass, allowFullGearEnhance: true);

            core.Equip(chosenClass);
            Bot.Wait.ForTrue(() => Bot.Inventory.IsEquipped(chosenClass), 20);
        }

        core.Join("doomkitten");
        Bot.Skills.StartAdvanced(skillRotation);

        while (
            !Bot.ShouldExit
            && !(isTemp ? Bot.TempInv.Contains(itemName, quant) : core.CheckInventory(itemName, quant))
        )
        {
            if (!Bot.Player?.HasTarget ?? true || Bot.Player?.Target?.HP > 0)
                Bot.Combat.Attack("*");

            Bot.Sleep(500);
        }

        _syncedClassType = ClassType.None;
    }

    private bool RunCoordinatedXansLairStory(Func<bool> skipCondition)
    {
        CoreBots core = CoreBots.Instance;

        // 1. Volcano (1242-1261)
        bool IsVolcanoDone() => skipCondition() || core.isCompletedBefore(1261, log: false);
        CoordinatedStoryStep[] volcanoSteps =
        {
            new(1242, "volcano", "Lava Golem", c => Story.KillQuest(1242, "volcano", "Lava Golem")),
            new(
                1243,
                "volcano",
                "Fire Imp",
                c =>
                {
                    c.EnsureAccept(1243);
                    c.GetMapItem(526, 3, "volcano");
                    c.HuntMonster("volcano", "Fire Imp", "Broiled Clue", 7);
                    c.EnsureComplete(1243);
                }
            ),
            new(1244, "volcano", "Fire Imp", c => Story.KillQuest(1244, "volcano", "Fire Imp")),
            new(
                1245,
                "volcano",
                "Lava Golem",
                c =>
                {
                    c.EnsureAccept(1245);
                    c.GetMapItem(527, 8, "volcano");
                    c.HuntMonster("volcano", "Lava Golem", "Blazing Clue", 10);
                    c.EnsureComplete(1245);
                }
            ),
            new(1246, "volcano", "Fire Imp", c => Story.KillQuest(1246, "volcano", "Fire Imp")),
            new(1247, "volcano", "Fire Imp", c => Story.KillQuest(1247, "volcano", "Fire Imp")),
            new(1248, "volcano", "*", c => Story.MapItemQuest(1248, "volcano", 528, 12), isCombat: false),
            new(1249, "volcano", "Flamethrower Dwakel", c => Story.KillQuest(1249, "volcano", "Flamethrower Dwakel")),
            new(
                1250,
                "volcano",
                "Fire Imp",
                c =>
                {
                    c.EnsureAccept(1250);
                    c.GetMapItem(529, 8, "volcano");
                    c.HuntMonster("volcano", "Fire Imp", "Torched Clue", 10);
                    c.EnsureComplete(1250);
                }
            ),
            new(1251, "volcano", "Flamethrower Dwakel", c => Story.KillQuest(1251, "volcano", "Flamethrower Dwakel")),
            new(
                1252,
                "volcano",
                "Fire Imp",
                c =>
                {
                    c.EnsureAccept(1252);
                    c.GetMapItem(530, 10, "volcano");
                    c.HuntMonster("volcano", "Fire Imp", "Melted Clue", 10);
                    c.EnsureComplete(1252);
                }
            ),
            new(1253, "volcano", "Flame Elemental", c => Story.KillQuest(1253, "volcano", "Flame Elemental")),
            new(1254, "volcano", "*", c => Story.MapItemQuest(1254, "volcano", 531, 12), isCombat: false),
            new(1255, "volcano", "Fire Imp", c => Story.KillQuest(1255, "volcano", "Fire Imp")),
            new(1256, "volcano", "Fire Imp", c => Story.KillQuest(1256, "volcano", "Fire Imp")),
            new(1257, "volcano", "*", c => Story.MapItemQuest(1257, "volcano", 532, 10), isCombat: false),
            new(1258, "volcano", "Flamethrower Dwakel", c => Story.KillQuest(1258, "volcano", "Flamethrower Dwakel")),
            new(
                1259,
                "volcano",
                "Fire Imp",
                c =>
                {
                    c.EnsureAccept(1259);
                    c.HuntMonster("volcano", "Fire Imp", "Singed Clue", 15);
                    c.EnsureComplete(1259);
                }
            ),
            new(
                1260,
                "volcano",
                "Fire Imp",
                c =>
                {
                    c.EnsureAccept(1260);
                    c.GetMapItem(533, 6, "volcano");
                    c.HuntMonster("volcano", "Fire Imp", "Smoking Clue", 13);
                    c.EnsureComplete(1260);
                }
            ),
            new(1261, "volcano", "Magman", c => Story.KillQuest(1261, "volcano", "Magman"), ClassType.Solo),
        };

        if (!RunCoordinatedStoryChain("BRACKET70_AP_XAN_VOLCANO", volcanoSteps, isEnabled: () => !IsVolcanoDone()))
            return false;

        // 2. Xantown (1733-1740) - always jump to safe cell r12, Left after completing in /xantown
        bool IsXantownDone() => skipCondition() || core.isCompletedBefore(1740, log: false);
        CoordinatedStoryStep[] xantownSteps =
        {
            new(1733, "xantown", "*", c => Story.MapItemQuest(1733, "xantown", 922), isCombat: false),
            new(1734, "xantown", "Fire Imp", c => Story.KillQuest(1734, "xantown", "Fire Imp")),
            new(1735, "xantown", "Fire Imp", c => Story.KillQuest(1735, "xantown", "Fire Imp")),
            new(1736, "xantown", "Fire Imp", c => Story.KillQuest(1736, "xantown", "Fire Imp")),
            new(1737, "xantown", "*", c => Story.MapItemQuest(1737, "xantown", 923, 4), isCombat: false),
            new(1738, "xantown", "*", c => Story.MapItemQuest(1738, "xantown", 924), isCombat: false),
            new(
                1739,
                "xantown",
                "*",
                c =>
                {
                    Story.MapItemQuest(1739, "xantown", 925);
                    if (Bot.Map.Name == "xantown")
                        c.Jump("r12", "Left");
                },
                isCombat: false
            ),
            new(
                1740,
                "xantown",
                "Xan",
                c =>
                {
                    Story.KillQuest(1740, "xantown", "Xan");
                    if (Bot.Map.Name == "xantown")
                        c.Jump("r12", "Left");
                },
                ClassType.Solo
            ),
        };

        if (!RunCoordinatedStoryChain("BRACKET70_AP_XAN_TOWN", xantownSteps, isEnabled: () => !IsXantownDone()))
            return false;

        // 3. Xancave (2151-2157)
        bool IsXancaveDone() => skipCondition() || core.isCompletedBefore(2157, log: false);
        CoordinatedStoryStep[] xancaveSteps =
        {
            new(2151, "xancave", "*", c => Story.MapItemQuest(2151, "xancave", 1220), isCombat: false),
            new(2152, "xancave", "Lava Goblin", c => Story.KillQuest(2152, "xancave", "Lava Goblin")),
            new(2153, "xancave", "*", c => Story.MapItemQuest(2153, "xancave", 1221), isCombat: false),
            new(2154, "xancave", "Lava Goblin", c => Story.KillQuest(2154, "xancave", "Lava Goblin")),
            new(
                2155,
                "xancave",
                "Lava Goblin",
                c =>
                {
                    c.EnsureAccept(2155);
                    c.GetMapItem(1223, 8, "xancave");
                    c.HuntMonster("xancave", "Lava Goblin", "Fire Salts", 10);
                    c.HuntMonster("xancave", "Lava Goblin", "Fire Wire", 10);
                    c.EnsureComplete(2155);
                }
            ),
            new(2156, "xancave", "Shurpu Ring Guardian", c => Story.KillQuest(2156, "xancave", "Shurpu Ring Guardian"), ClassType.Solo),
            new(2157, "xancave", "*", c => Story.MapItemQuest(2157, "xancave", 1222), isCombat: false),
        };

        return RunCoordinatedStoryChain("BRACKET70_AP_XAN_CAVE", xancaveSteps, isEnabled: () => !IsXancaveDone());
    }

    private bool RunCoordinatedSpellCraftingRank8AndSlumber(Func<bool> skipCondition)
    {
        CoreBots core = CoreBots.Instance;
        UnbankIfOwned("Scroll of Ethereal Slumber", "Archmage Ink", "Mystic Quills", "Mystic Parchment", "Mystic Shards");

        bool HasSlumber() => skipCondition() || core.CheckInventory("Scroll of Ethereal Slumber", toInv: false);
        bool HasRank8() => HasSlumber() || core.CheckInventory("Archmage Ink", toInv: false) || Farm.FactionRank("SpellCrafting") >= 8;
        bool HasRank4() => HasRank8() || Farm.FactionRank("SpellCrafting") >= 4;
        bool HasRank1() => HasRank4() || Farm.FactionRank("SpellCrafting") >= 1;

        // 1. Unlock SpellCrafting (Quest 2260) if Rank 0
        if (!RunSpellCraftingUnlock(HasRank1, core, skipCondition))
            return false;

        // 2. Rank 1 -> Rank 4 via Mystic Quills (Slugfit in /mobius) + Ember Ink (2299)
        if (!RunSpellCraftingRank4(HasRank4, core, skipCondition))
            return false;

        // 3. Rank 4 -> Rank 8 via Mystic Parchment (Skull Warrior in /underworld) + Hallow Ink (2322)
        if (!RunSpellCraftingRank8(HasRank8, core, skipCondition))
            return false;

        // 4. Farm 2x Mystic Shards from Skull Warrior in /underworld -> Buy Archmage Ink -> Complete 2347 for Scroll of Ethereal Slumber
        if (!RunSpellCraftingSlumber(HasSlumber, core, skipCondition))
            return false;

        return RunCoordinatedTurnInStep(
            "BRACKET70_AP_SC_SLUMBER_2347",
            HasSlumber,
            HasSlumber,
            () =>
            {
                core.AddDrop("Scroll of Ethereal Slumber");
                if (!core.CheckInventory("Archmage Ink"))
                {
                    if (core.CheckInventory("Mystic Shards", 2))
                        core.BuyItem("dragonrune", 549, "Archmage Ink", 1);

                    if (!core.CheckInventory("Archmage Ink"))
                    {
                        if (!core.CheckInventory("Arcane Quill"))
                        {
                            if (Bot.Player.Gold < 100000)
                                Farm.Gold(100000);
                            core.BuyItem("spellcraft", 693, "Gold Voucher 100k");
                            core.BuyItem("spellcraft", 693, 17391, 1, shopItemID: 7685);
                        }
                        core.BuyItem("spellcraft", 622, "Archmage Ink", 1);
                    }
                }
                core.ChainComplete(2347);
                Bot.Wait.ForPickup("Scroll of Ethereal Slumber");
                core.SellItem("Archmage Ink", all: true);
                core.SellItem("Mystic Shards", all: true);
            }
        );
    }

    private bool RunSpellCraftingUnlock(Func<bool> HasRank1, CoreBots core, Func<bool> skipCondition)
    {
        if (
            !RunSubgroupCooperativeObjective(
                0,
                "BRACKET70_AP_SC_UNLOCK_2260",
                HasRank1,
                () =>
                {
                    if (HasRank1())
                        return;

                    SetClass(ClassType.Farm);
                    core.EnsureAccept(2260);
                    core.GetMapItem(1920, 1, "dragonrune");
                    core.HuntMonster("castleundead", "Skeletal Warrior", "Arcane Parchment", 13, log: false);
                    core.EnsureComplete(2260);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(
                        targetPlayerName,
                        "Skeletal Warrior",
                        compositionType: ClassType.Farm,
                        targetMap: "castleundead"
                    );
                },
                targetMap: "castleundead"
            )
        )
            return false;

        return true;
    }

    private bool RunSpellCraftingRank4(Func<bool> HasRank4, CoreBots core, Func<bool> skipCondition)
    {
        if (
            !RunCoordinatedHuntStep(
                "BRACKET70_AP_SC_QUILLS_R4",
                0,
                "mobius",
                "Slugfit",
                "Mystic Quills",
                10,
                isTemp: false,
                role: ClassType.Farm,
                acceptQuest: false,
                isEnabled: () => !HasRank4()
            )
            || !RunCoordinatedTurnInStep(
                "BRACKET70_AP_SC_TURNIN_R4",
                HasRank4,
                HasRank4,
                () =>
                {
                    core.BuyItem("dragonrune", 549, "Ember Ink", 50);
                    while (!Bot.ShouldExit && core.CheckInventory("Ember Ink") && Farm.FactionRank("SpellCrafting") < 4)
                        core.ChainComplete(2299);
                    core.SellItem("Ember Ink", all: true);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunSpellCraftingRank8(Func<bool> HasRank8, CoreBots core, Func<bool> skipCondition)
    {
        if (
            !RunSubgroupCooperativeObjective(
                0,
                "BRACKET70_AP_SC_RANK8",
                HasRank8,
                () =>
                {
                    if (HasRank8())
                        return;

                    core.AddDrop("Mystic Parchment", "Mystic Shards");
                    while (!Bot.ShouldExit && Farm.FactionRank("SpellCrafting") < 8)
                    {
                        SetClass(ClassType.Farm);
                        core.HuntMonster("underworld", "Skull Warrior", "Mystic Parchment", 10, isTemp: false);
                        LeaveCombatRoomForEquipmentChange();
                        core.BuyItem("dragonrune", 549, "Hallow Ink", 50);
                        while (!Bot.ShouldExit && core.CheckInventory("Hallow Ink") && Farm.FactionRank("SpellCrafting") < 8)
                            core.ChainComplete(2322);
                    }
                    core.SellItem("Hallow Ink", all: true);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(
                        targetPlayerName,
                        "Skull Warrior",
                        compositionType: ClassType.Farm,
                        targetMap: "underworld"
                    );
                },
                targetMap: "underworld"
            )
        )
            return false;

        return true;
    }

    private bool RunSpellCraftingSlumber(Func<bool> HasSlumber, CoreBots core, Func<bool> skipCondition)
    {
        bool HasArchmageInkOrShards() =>
            HasSlumber() || core.CheckInventory("Archmage Ink") || core.CheckInventory("Mystic Shards", 2);

        if (
            !RunCoordinatedHuntStep(
                "BRACKET70_AP_SC_SHARDS",
                0,
                "underworld",
                "Skull Warrior",
                "Mystic Shards",
                2,
                isTemp: false,
                role: ClassType.Farm,
                acceptQuest: false,
                isEnabled: () => !HasArchmageInkOrShards()
            )
        )
            return false;

        return true;
    }

    private bool RunCoordinatedGoldStep(
        string objectiveName,
        int goldAmount,
        Func<bool> alreadySatisfied
    )
    {
        bool IsGoldDone() => alreadySatisfied() || Bot.Player.Gold >= goldAmount;

        return RunCooperativeObjective(
            objectiveName,
            IsGoldDone,
            () =>
            {
                if (IsGoldDone())
                    return;

                SetClass(ClassType.Farm);
                Farm.Gold(goldAmount);
                _syncedClassType = ClassType.None;
                SetClass();
            },
            (targetPlayerNumber, targetPlayerName) =>
            {
                Army.CoordinateFollowAndCombat(
                    targetPlayerName,
                    compositionType: ClassType.Farm
                );
            }
        );
    }

    private bool RunCoordinatedBlacksmithingRankStep(
        string objectivePrefix,
        int targetRank,
        int maxRounds,
        Func<bool> alreadySatisfied
    )
    {
        CoreBots core = CoreBots.Instance;
        bool HasTargetRank() => alreadySatisfied() || Farm.FactionRank("Blacksmithing") >= targetRank;

        if (!RunBlacksmithingRank4Step($"{objectivePrefix}_RANK4", HasTargetRank))
            return false;

        for (int round = 1; round <= maxRounds; round++)
        {
            int currentRound = round;
            bool roundCompleted = false;

            if (
                !RunSubgroupCooperativeObjective(
                    0,
                    $"{objectivePrefix}_BS8736_R{currentRound}_HYDRA",
                    () => HasTargetRank() || core.CheckInventory("Hydra Scale Piece", 75, toInv: false),
                    () =>
                    {
                        if (HasTargetRank() || core.CheckInventory("Hydra Scale Piece", 75))
                            return;

                        core.AddDrop("Hydra Scale Piece", "Creature Shard", "Monster Trophy");
                        core.EnsureAccept(8736);
                        SetClass(ClassType.Solo);
                        core.HuntMonster(
                            "hydrachallenge",
                            "Hydra Head 25",
                            "Hydra Scale Piece",
                            75,
                            isTemp: false,
                            log: false
                        );
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        Army.CoordinateFollowAndCombat(
                            targetPlayerName,
                            "Hydra Head 25",
                            targetMap: "hydrachallenge"
                        );
                    },
                targetMap: "hydrachallenge"
                )
            )
                return false;

            if (
                !RunSubgroupCooperativeObjective(
                    0,
                    $"{objectivePrefix}_BS8736_R{currentRound}_MAUL",
                    () => HasTargetRank() || core.CheckInventory("Creature Shard", 1, toInv: false),
                    () =>
                    {
                        if (HasTargetRank() || core.CheckInventory("Creature Shard", 1))
                            return;

                        core.AddDrop("Hydra Scale Piece", "Creature Shard", "Monster Trophy");
                        core.EnsureAccept(8736);
                        SetClass(ClassType.Solo);
                        core.HuntMonster(
                            "maul",
                            "Creature Creation",
                            "Creature Shard",
                            1,
                            isTemp: false,
                            log: false
                        );
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        Army.CoordinateFollowAndCombat(
                            targetPlayerName,
                            "Creature Creation",
                            targetMap: "maul"
                        );
                    },
                targetMap: "maul"
                )
            )
                return false;

            ApplySubgroupRoomSettings(4);
            try
            {
                if (
                    !RunCooperativeObjective(
                        $"{objectivePrefix}_BS8736_R{currentRound}_KLUNK",
                        () => HasTargetRank() || roundCompleted,
                        () =>
                        {
                            if (HasTargetRank() || roundCompleted)
                                return;

                            ApplyCurrentArmyRoomSettings();
                            core.AddDrop("Hydra Scale Piece", "Creature Shard", "Monster Trophy");
                            core.EnsureAccept(8736);
                            SetClass(ClassType.Solo);
                            core.HuntMonster(
                                "towerofdoom",
                                "Dread Klunk",
                                "Monster Trophy",
                                15,
                                isTemp: false,
                                log: false
                            );
                            LeaveCombatRoomForEquipmentChange();
                            core.EnsureComplete(8736);
                            roundCompleted = true;
                        },
                        (targetPlayerNumber, targetPlayerName) =>
                        {
                            ApplyCurrentArmyRoomSettings();
                            Army.CoordinateFollowAndCombat(
                                targetPlayerName,
                                "Dread Klunk",
                                targetMap: "towerofdoom"
                            );
                        },
                        prepareForCombat: () => ApplyCurrentArmyRoomSettings(),
                        resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("towerofdoom"),
                        targetMap: "towerofdoom"
                    )
                )
                    return false;
            }
            finally
            {
                ApplyArmyRoomSettings();
            }
        }

        return !Bot.ShouldExit;
    }
    #endregion Step 2D: Bracket 70

    #region Step 3A: Level 75 Progression (13 LoC, LoO Daily, Additional Classes & Forge Weapons)
    /// <summary>
    /// Step 3A: Level 75 Progression.
    /// Follows the agreed 3-phase flow:
    /// - Level 75 + Enhance + Best Boost Gear
    /// - Phase 1: Healer / Dragon of Time Rank 10 preparation (for Chaos Lord Xiang)
    /// - Phase 2: Cape of Awe check + Complete 13 Lords of Chaos (Escherion through Chaos Lord Drakath)
    /// - Phase 3: Lord of Order Daily + Additional Classes (Shaman, Northlands Monk, Frost SpiritReaver) + Forge Weapons (Forge & Praxis)
    /// </summary>
    public bool RunStep3A()
    {
        CoreBots core = CoreBots.Instance;
        ApplyArmyRoomSettings();
        core.Logger(
            "Step 3A: Starting Level 75 Progression (13 Lords of Chaos, LoO Daily, Additional Classes & Forge Weapons)..."
        );

        if (!Army.SyncArmy("STEP3A_75_START"))
            return false;

        // 0. Level 75 + Enhance + Best Boost Gear
        if (!RunBracketLevelAndEnhance("STEP3A_LEVEL_75", 75))
            return false;

        EnsureBestStaticBoostGearEquipped();

        // Phase 1: Prepare Healer (or Dragon of Time) at Rank 10 for Chaos Lord Xiang (13 LoC & LoO Day 9)
        if (!RunStep3AHealerPrep())
            return false;

        // Phase 2: Ensure Cape of Awe + Chaorrupter Unlocked (+50% Chaos / +120% Drakath) + Complete 13 Lords of Chaos
        if (!RunBracket55CapeOfAwe("STEP3A"))
            return false;

        if (!RunStep3AChaorrupterUnlocked())
            return false;

        if (!RunCoordinated13LoC())
            return false;

        // Phase 3A: Lord of Order Daily Progression
        if (!RunLordOfOrderProgression("STEP3A"))
            return false;

        BankQuestExtras(7156, "Lord of Order");

        // Phase 3B: Additional Level 75 Classes (Shaman, Northlands Monk, Frost SpiritReaver)
        if (!RunStep3AAdditionalClasses())
            return false;

        // Phase 3C: Forge Weapon Enhancements (Forge Weapon 8738 & Praxis 9171)
        if (!RunStep3AForgeWeapons())
            return false;

        EnsureBestStaticBoostGearEquipped();
        _syncedClassType = ClassType.None;
        SetClass(rankUpIfNeeded: false);

        if (!Army.SyncArmy("STEP3A_75_END"))
            return false;

        core.Logger("Step 3A: Level 75 Progression completed.");
        return !Bot.ShouldExit;
    }

    private bool RunStep3AHealerPrep()
    {
        CoreBots core = CoreBots.Instance;

        bool NeedsXiangOrExamenHealer() =>
            !core.isCompletedBefore(3189, log: false)
            || !core.isCompletedBefore(7164, log: false)
            || !core.isCompletedBefore(8825, log: false);

        bool HasHealerOrDoT() =>
            !NeedsXiangOrExamenHealer()
            || HasAnyClassInInventory("Dragon of Time", "Healer (Rare)", "Healer");

        bool HasRank10HealerOrDoT() =>
            !NeedsXiangOrExamenHealer()
            || HasRank10Class("Dragon of Time")
            || HasRank10Class("Healer (Rare)")
            || HasRank10Class("Healer");

        if (
            !RunCoordinatedTurnInStep(
                "STEP3A_HEALER_BUY",
                HasHealerOrDoT,
                HasHealerOrDoT,
                () =>
                {
                    if (HasHealerOrDoT())
                        return;
                    Adv.BuyItem("classhalla", 176, "Healer");
                }
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "STEP3A_HEALER_RANK_10",
                HasRank10HealerOrDoT,
                () =>
                {
                    if (HasRank10HealerOrDoT())
                        return;

                    string classToRank =
                        HasClassInInventory("Dragon of Time") ? "Dragon of Time"
                        : HasClassInInventory("Healer (Rare)") ? "Healer (Rare)"
                        : "Healer";

                    core.Unbank(classToRank);
                    RankUpClassForArmy(classToRank);
                    EnhanceClassForArmyRespectingGearPolicy(classToRank, allowFullGearEnhance: false);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        _syncedClassType = ClassType.None;
        SetClass(rankUpIfNeeded: false);
        return !Bot.ShouldExit;
    }

    private bool RunStep3AChaorrupterUnlocked()
    {
        CoreBots core = CoreBots.Instance;
        bool HasChaorrupter() => core.CheckInventory("Chaorrupter Unlocked", 1, toInv: false);
        // Official ChaorrupterUnlocked.GetYourSword: 100 of each (member merge) or 250 (free merge).
        int MaterialQuant() => core.IsMember ? 100 : 250;

        // Mundane /chaoswar mob farms (wiki: room limit 6, no boss): each account in its own room,
        // finished accounts help. The buy runs the official script, which skips farms already done.
        bool ChaorrupterFarm(string step, string cell, string pad, string item) =>
            RunSoloOkStep(
                $"STEP3A_CHAORRUPTER_{step}",
                () => HasChaorrupter() || core.CheckInventory(item, MaterialQuant()),
                () =>
                {
                    SetClass(ClassType.Farm);
                    core.AddDrop(item);
                    core.KillMonster("chaoswar", cell, pad, "*", item, MaterialQuant(), isTemp: false, log: false);
                }
            );

        return ChaorrupterFarm("CHAOS_EYE", "r2", "Spawn", "Chaos Eye")
            && ChaorrupterFarm("CHAOS_TENTACLE", "r13", "Left", "Chaos Tentacle")
            && RunSoloOkStep(
                "STEP3A_CHAORRUPTER_BUY",
                HasChaorrupter,
                () => ChaorrupterCore.GetYourSword()
            );
    }

    private bool RunCoordinated13LoC()
    {
        CoreBots core = CoreBots.Instance;

        if (!Run13LoCPrologue())
            return false;
        if (!Run13LoCEscherion())
            return false;
        if (!Run13LoCVath())
            return false;
        if (!Run13LoCKitsune())
            return false;
        if (!Run13LoCWolfwing())
            return false;
        if (!RunCoordinatedKimberlyStory(() => core.isCompletedBefore(710, log: false), "STEP3A_LOC_KIMBERLY"))
            return false;
        if (!Run13LoCLedgermayne())
            return false;
        if (!Run13LoCTibicenas())
            return false;
        if (!Run13LoCKhasaanda())
            return false;
        if (!Run13LoCIadoa())
            return false;
        if (!Run13LoCLionfang())
            return false;
        if (!Run13LoCXiang())
            return false;
        if (!Run13LoCAlteon())
            return false;
        if (!Run13LoCHero())
            return false;

        return !Bot.ShouldExit;
    }

    private bool Run13LoCPrologue()
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => IsStoryQuestDone(6219);

        var steps = new CoordinatedStoryStep[]
        {
            new(183, "battleundera", "Skeletal Fire Mage", () => Story.KillQuest(183, "battleundera", "Skeletal Fire Mage")),
            new(
                176,
                "swordhavenundead",
                "Skeletal Soldier",
                () =>
                {
                    core.EnsureAccept(176);
                    core.HuntMonster("swordhavenundead", "Skeletal Soldier", "Slain Skeletal Soldier", 5, log: false);
                    core.EnsureComplete(176);
                }
            ),
            new(177, "swordhavenundead", "Skeletal Ice Mage", () => Story.KillQuest(177, "swordhavenundead", "Skeletal Ice Mage")),
            new(178, "swordhavenundead", "Undead Giant", () => Story.KillQuest(178, "swordhavenundead", "Undead Giant"), ClassType.Solo),
            new(179, "castleundead", "*", () => Story.MapItemQuest(179, "castleundead", 38, 5), isCombat: false),
            new(180, "castleundead", "Skeletal Viking", () => Story.KillQuest(180, "castleundead", "Skeletal Viking")),
            new(
                195,
                "",
                "*",
                () =>
                {
                    if (!Bot.Quests.IsUnlocked(196))
                    {
                        core.Join("castleundead", "King2", "Center");
                        Bot.Sleep(1500);
                        core.Join("shadowfall");
                        core.SendPackets("%xt%zm%updateQuest%73922%43%1%");
                        Bot.Sleep(1500);
                        core.SendPackets($"%xt%zm%updateQuest%188220%41%{(core.HeroAlignment > 1 ? 1 : core.HeroAlignment)}%");
                        Bot.Sleep(2000);
                        core.Join("shadowfall");
                        Bot.Sleep(2000);
                    }
                    Story.ChainQuest(195);
                },
                isCombat: false
            ),
            new(196, "chaoscrypt", "Chaorrupted Armor", () => Story.KillQuest(196, "chaoscrypt", "Chaorrupted Armor"), ClassType.Solo),
            new(
                6216,
                "prison",
                "*",
                () =>
                {
                    core.EnsureAccept(6216);
                    core.GetMapItem(39, 5, "prison");
                    core.BuyItem("prison", 1559, 42993);
                    core.EnsureComplete(6216);
                },
                isCombat: false
            ),
            new(6217, "chaoscrypt", "*", () => Story.MapItemQuest(6217, "chaoscrypt", 5662), isCombat: false),
            new(6218, "chaoscrypt", "Chaorrupted Knight", () => Story.KillQuest(6218, "chaoscrypt", "Chaorrupted Knight")),
            new(
                6219,
                "forestchaos",
                "*",
                () =>
                {
                    core.EnsureAccept(6219);
                    core.HuntMonster("forestchaos", "Chaorrupted Bear", "Chaorrupted Bear Defeated", 1, log: false);
                    core.HuntMonster("forestchaos", "Chaorrupted Wolf", "Chaorrupted Wolf Defeated", 7, log: false);
                    core.EnsureComplete(6219);
                },
                ClassType.Solo
            ),
        };

        return RunCoordinatedStoryChain("STEP3A_LOC_PROLOGUE", steps, isEnabled: () => !IsDone());
    }

    private bool Run13LoCEscherion()
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => IsStoryQuestDone(272);

        var steps = new CoordinatedStoryStep[]
        {
            new(245, "mobius", "Chaos Sp-Eye", () => Story.KillQuest(245, "mobius", "Chaos Sp-Eye")),
            new(246, "mobius", "*", () => Story.MapItemQuest(246, "mobius", 42, 5), isCombat: false),
            new(247, "mobius", "Fire Imp", () => Story.KillQuest(247, "mobius", "Fire Imp")),
            new(260, "mobius", "*", () => Story.MapItemQuest(260, "mobius", 44), isCombat: false),
            new(248, "mobius", "Cyclops Raider", () => Story.KillQuest(248, "mobius", "Cyclops Raider")),
            new(249, "mobius", "Slugfit", () => Story.KillQuest(249, "mobius", "Slugfit")),
            new(250, "faerie", "Chainsaw Sneevil", () => Story.KillQuest(250, "faerie", "Chainsaw Sneevil")),
            new(251, "faerie", "*", () => Story.MapItemQuest(251, "faerie", 43, 7), isCombat: false),
            new(252, "faerie", "Chainsaw Sneevil", () => Story.KillQuest(252, "faerie", "Chainsaw Sneevil")),
            new(255, "faerie", "Cyclops Warlord", () => Story.KillQuest(255, "faerie", "Cyclops Warlord"), ClassType.Solo),
            new(256, "faerie", "Aracara", () => Story.KillQuest(256, "faerie", "Aracara"), ClassType.Solo),
            new(257, "cornelis", "Gargoyle", () => Story.KillQuest(257, "cornelis", "Gargoyle")),
            new(261, "cornelis", "*", () => Story.MapItemQuest(261, "cornelis", 45), isCombat: false),
            new(258, "cornelis", "Gargoyle", () => Story.KillQuest(258, "cornelis", "Gargoyle")),
            new(262, "cornelis", "*", () => Story.MapItemQuest(262, "cornelis", 46), isCombat: false),
            new(259, "cornelis", "Stone Golem", () => Story.KillQuest(259, "cornelis", "Stone Golem")),
            new(263, "cornelis", "*", () => Story.MapItemQuest(263, "cornelis", 47), isCombat: false),
            new(266, "mobius", "*", () => Story.MapItemQuest(266, "mobius", 48), isCombat: false),
            new(267, "mobius", "*", () => Story.MapItemQuest(267, "mobius", 49), isCombat: false),
            new(264, "mobius", "Cyclops Raider", () => Story.KillQuest(264, "mobius", "Cyclops Raider")),
            new(
                265,
                "faerie",
                "Chainsaw Sneevil",
                () =>
                {
                    core.EnsureAccept(265);
                    core.HuntMonster("faerie", "Chainsaw Sneevil", "Cardboard Box", 4, log: false);
                    core.EnsureComplete(265);
                }
            ),
            new(268, "relativity", "Cyclops Raider", () => Story.KillQuest(268, "relativity", "Cyclops Raider")),
            new(269, "relativity", "Fire Imp", () => Story.KillQuest(269, "relativity", "Fire Imp")),
            new(270, "relativity", "Head Gargoyle", () => Story.KillQuest(270, "relativity", "Head Gargoyle")),
            new(271, "hydra", "*", () => Story.MapItemQuest(271, "hydra", new[] { 50, 51, 52 }), isCombat: false),
            new(
                272,
                "escherion",
                "*",
                () =>
                {
                    core.EnsureAccept(272);
                    core.KillEscherion("Defeated Escherion", isTemp: true);
                    core.EnsureComplete(272);
                },
                ClassType.Solo
            ),
        };

        return RunCoordinatedStoryChain("STEP3A_LOC_ESCHERION", steps, isEnabled: () => !IsDone());
    }

    private bool Run13LoCVath()
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => IsStoryQuestDone(363);

        var steps = new CoordinatedStoryStep[]
        {
            new(319, "tavern", "*", () => Story.MapItemQuest(319, "tavern", 56, 7), isCombat: false),
            new(320, "pines", "Pine Grizzly", () => Story.KillQuest(320, "pines", "Pine Grizzly")),
            new(321, "pines", "Red Shell Turtle", () => Story.KillQuest(321, "pines", "Red Shell Turtle")),
            new(322, "pines", "Twistedtooth", () => Story.KillQuest(322, "pines", "Twistedtooth"), ClassType.Solo),
            new(324, "pines", "Red Shell Turtle", () => Story.KillQuest(324, "pines", "Red Shell Turtle")),
            new(325, "pines", "Pine Grizzly", () => Story.KillQuest(325, "pines", "Pine Grizzly")),
            new(326, "pines", "LeatherWing", () => Story.KillQuest(326, "pines", "LeatherWing")),
            new(
                323,
                "pines",
                "Pine Troll",
                () =>
                {
                    core.AddDrop("Snowbeard's Gold");
                    core.EnsureAccept(327);
                    core.HuntMonster("pines", "Pine Troll", "Pine Air Freshener", log: false);
                    core.EnsureComplete(327);
                    Bot.Wait.ForPickup("Snowbeard's Gold");
                    core.ChainComplete(323);
                },
                unlockQuestId: 327 // 323 needs slot 22 = 8, set by 327 "Follow your Nose!"
            ),
            new(344, "dwarfhold", "*", () => Story.MapItemQuest(344, "dwarfhold", 60), isCombat: false),
            new(331, "mountainpath", "Ore Balboa", () => Story.KillQuest(331, "mountainpath", "Ore Balboa")),
            new(332, "mountainpath", "Vultragon", () => Story.KillQuest(332, "mountainpath", "Vultragon")),
            new(333, "dwarfhold", "Chaos Drow", () => Story.KillQuest(333, "dwarfhold", "Chaos Drow")),
            new(334, "dwarfhold", "Glow Worm", () => Story.KillQuest(334, "dwarfhold", "Glow Worm")),
            new(335, "dwarfhold", "Albino Bat", () => Story.KillQuest(335, "dwarfhold", "Albino Bat")),
            new(336, "dwarfhold", "Chaotic Draconian", () => Story.KillQuest(336, "dwarfhold", "Chaotic Draconian")),
            new(337, "dwarfhold", "*", () => Story.MapItemQuest(337, "dwarfhold", 59, 7), isCombat: false),
            new(338, "dwarfhold", "Chaos Drow", () => Story.KillQuest(338, "dwarfhold", "Chaos Drow")),
            new(339, "dwarfhold", "Chaotic Draconian", () => Story.KillQuest(339, "dwarfhold", "Chaotic Draconian")),
            new(
                341,
                "dwarfhold",
                "*",
                () =>
                {
                    while (!Bot.ShouldExit && !Bot.TempInv.Contains("Upper City Key"))
                    {
                        core.AddDrop("Upper City Key");
                        core.EnsureAccept(340);
                        core.HuntMonster("dwarfhold", "Albino Bat", "Block of Talc", log: false);
                        core.EnsureComplete(340);
                        Bot.Wait.ForTrue(() => Bot.TempInv.Contains("Upper City Key"), 20);
                    }
                    core.ChainComplete(343);
                    core.EnsureAccept(341);
                    core.HuntMonster("dwarfhold", "Amadeus", "Key Mold", log: false);
                    core.EnsureComplete(341);
                },
                ClassType.Solo,
                unlockQuestId: 340 // 341 needs 343 (slot 21), which needs 340 (slot 20)
            ),
            new(346, "uppercity", "*", () => Story.MapItemQuest(346, "uppercity", 61), isCombat: false),
            new(347, "uppercity", "Drow Assassin", () => Story.KillQuest(347, "uppercity", "Drow Assassin")),
            new(348, "uppercity", "Chaotic Draconian", () => Story.KillQuest(348, "uppercity", "Chaotic Draconian")),
            new(349, "uppercity", "Chaos Egg", () => Story.KillQuest(349, "uppercity", "Chaos Egg")),
            new(350, "uppercity", "Terradactyl", () => Story.KillQuest(350, "uppercity", "Terradactyl")),
            new(351, "uppercity", "Rhino Beetle", () => Story.KillQuest(351, "uppercity", "Rhino Beetle")),
            new(352, "uppercity", "Cave Lizard", () => Story.KillQuest(352, "uppercity", "Cave Lizard")),
            new(
                354,
                "dwarfprison",
                "*",
                () =>
                {
                    core.AddDrop("Thermite");
                    if (!core.CheckInventory("Thermite"))
                    {
                        core.EnsureAccept(353);
                        core.HuntMonster("dwarfprison", "Balboa", "Balboa Core", 4, log: false);
                        core.HuntMonster("dwarfprison", "Chaos Drow", "Magnesium Flare", log: false);
                        core.HuntMonster("dwarfprison", "Albino Bat", "Rusted Claw", 3, log: false);
                        core.EnsureComplete(353);
                        Bot.Wait.ForPickup("Thermite");
                    }

                    core.Join("vath");
                    core.Jump("CutCap", "Left");
                    Bot.Sleep(2500);
                    Bot.Quests.UpdateQuest(354);
                    core.Join("dwarfprison", "Enter", "Right");
                    core.EnsureComplete(354);
                },
                unlockQuestId: 353 // 354 needs slot 22 = 30, set by 353 "Mock the Lock"
            ),
            new(355, "dwarfprison", "Warden Elfis", () => Story.KillQuest(355, "dwarfprison", "Warden Elfis"), ClassType.Solo),
            new(
                357,
                "dwarfprison",
                "*",
                () =>
                {
                    core.AddDrop("Tee-En-Tee");
                    if (!core.CheckInventory("Tee-En-Tee"))
                    {
                        core.EnsureAccept(356);
                        core.HuntMonster("dwarfprison", "Albino Bat", "Nitrate Elements", 3, log: false);
                        core.HuntMonster("dwarfprison", "Chaos Drow", "Drow Shoelaces", 3, log: false);
                        core.HuntMonster("dwarfprison", "Balboa", "Flint Stone", 2, log: false);
                        core.EnsureComplete(356);
                        Bot.Wait.ForPickup("Tee-En-Tee");
                    }
                    core.Join("dwarfprison");
                    Story.ChainQuest(357);
                }
            ),
            new(362, "roc", "*", () => Story.MapItemQuest(362, "roc", 62), isCombat: false),
            new(363, "stalagbite", "*", () => Story.MapItemQuest(363, "stalagbite", 63), isCombat: false),
        };

        return RunCoordinatedStoryChain("STEP3A_LOC_VATH", steps, isEnabled: () => !IsDone(), "Snowbeard's Gold");
    }

    private bool Run13LoCKitsune()
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => IsStoryQuestDone(488);

        var steps = new CoordinatedStoryStep[]
        {
            new(
                380,
                "yokaiboat",
                "Kappa Ninja",
                () =>
                {
                    Story.MapItemQuest(380, "yokaiboat", 64);
                    core.HuntMonster("yokaiboat", "Kappa Ninja", "Kappa Ninja Slain", 7, log: false);
                    core.EnsureComplete(380);
                }
            ),
            new(
                381,
                "yokaiboat",
                "Kappa Ninja",
                () =>
                {
                    core.EnsureAccept(381);
                    core.KillMonster("yokaiboat", "r4", "Spawn", "*", "Sail Permit", log: false);
                    core.EnsureComplete(381);
                }
            ),
            new(382, "dragonkoi", "Ryoku", () => Story.KillQuest(382, "dragonkoi", "Ryoku"), ClassType.Solo),
            new(
                402,
                "hachiko",
                "*",
                () =>
                {
                    core.EnsureAccept(402);
                    core.HuntMonster("hachiko", "Samurai Nopperabo", "Samurai Questioned", 5, log: false);
                    core.HuntMonster("hachiko", "Ninja Nopperabo", "Ninja Questioned", 5, log: false);
                    core.EnsureComplete(402);
                }
            ),
            new(
                403,
                "hachiko",
                "Samurai Nopperabo",
                () =>
                {
                    core.EnsureAccept(403);
                    core.KillMonster("hachiko", "Ox", "Center", "Samurai Nopperabo", "Note from DT", log: false);
                    core.EnsureComplete(403);
                }
            ),
            new(
                405,
                "hachiko",
                "*",
                () =>
                {
                    core.EnsureAccept(405);
                    core.KillMonster("hachiko", "Tiger", "Center", "Samurai Nopperabo", "Rat-Ox-Tiger Piece", log: false);
                    core.KillMonster("hachiko", "Snake", "Center", "Ninja Nopperabo", "Rabbit-Dragon-Snake piece", log: false);
                    core.KillMonster("hachiko", "Horse", "Center", "Samurai Nopperabo", "Horse-Sheep-Monkey piece", log: false);
                    core.KillMonster("hachiko", "Pig", "Center", "Ninja Nopperabo", "Rooster-Dog-Pig Piece", log: false);
                    core.EnsureComplete(405);
                }
            ),
            new(406, "hachiko", "Dai Tengu", () => Story.KillQuest(406, "hachiko", "Dai Tengu"), ClassType.Solo),
            new(466, "bamboo", "*", () => Story.MapItemQuest(466, "bamboo", 90), isCombat: false),
            new(
                467,
                "bamboo",
                "Tanuki",
                () =>
                {
                    core.EnsureAccept(467);
                    core.HuntMonster("bamboo", "Tanuki", "Jinmenju Fruit Core", 5, log: false);
                    core.HuntMonster("bamboo", "Tanuki", "Charred Paper Talisman", 1, log: false);
                    core.EnsureComplete(467);
                }
            ),
            new(468, "bamboo", "SoulTaker", () => Story.KillQuest(468, "bamboo", "SoulTaker"), ClassType.Solo),
            new(469, "junkyard", "*", () => Story.MapItemQuest(469, "junkyard", 91), isCombat: false),
            new(
                470,
                "junkyard",
                "*",
                () =>
                {
                    core.EnsureAccept(470);
                    core.KillMonster("junkyard", "Enter", "Left", 1, "Wild Kara-Kasa", 5, log: false);
                    core.KillMonster("junkyard", "r2", "Left", 4, "Wild Bura-Bura", 4, log: false);
                    core.KillMonster("junkyard", "r2", "Left", 3, "Wild Biwa-Bokuboku", 3, log: false);
                    core.KillMonster("junkyard", "r3", "Left", 6, "Wild Koto-Furunushi", 2, log: false);
                    core.KillMonster("junkyard", "Enter", "Left", 2, "Wild Bakezouri", 1, log: false);
                    core.EnsureComplete(470);
                }
            ),
            new(471, "junkyard", "Onibaba", () => Story.KillQuest(471, "junkyard", "Onibaba"), ClassType.Solo),
            new(
                473,
                "yokairiver",
                "Funa-yurei",
                () =>
                {
                    core.EnsureAccept(473);
                    core.HuntMonster("yokairiver", "Funa-yurei", "Nori Recipe", 1, log: false);
                    core.HuntMonster("yokairiver", "Funa-yurei", "Cucumber Recipe", 1, log: false);
                    core.HuntMonster("yokairiver", "Funa-yurei", "Sumeshi Recipe", 1, log: false);
                    core.EnsureComplete(473);
                }
            ),
            new(
                474,
                "yokairiver",
                "Kappa Ninja",
                () =>
                {
                    core.EnsureAccept(474);
                    core.KillMonster("yokairiver", "r4", "Left", "Kappa Ninja", "Dried Nori Leaf", 6, log: false);
                    core.KillMonster("yokairiver", "r4", "Left", "Kappa Ninja", "Sumeshi Bundle", 3, log: false);
                    core.KillMonster("yokairiver", "r4", "Left", "Kappa Ninja", "Fresh Cucumber", 1, log: false);
                    core.GetMapItem(92, 1, "yokairiver");
                    core.EnsureComplete(474);
                }
            ),
            new(476, "yokairiver", "Nure Onna", () => Story.KillQuest(476, "yokairiver", "Nure Onna"), ClassType.Solo),
            new(477, "yokaigrave", "Skello Kitty", () => Story.KillQuest(477, "yokaigrave", "Skello Kitty")),
            new(
                478,
                "yokaigrave",
                "*",
                () =>
                {
                    core.EnsureAccept(478);
                    core.HuntMonster("yokaigrave", "Ninja Nopperabo", "Ninja Face Mask", 4, log: false);
                    core.HuntMonster("yokaigrave", "Samurai Nopperabo", "Samurai Face Mask", 4, log: false);
                    core.EnsureComplete(478);
                }
            ),
            new(479, "yokaigrave", "Neko Mata", () => Story.KillQuest(479, "yokaigrave", "Neko Mata"), ClassType.Solo),
            new(481, "odokuro", "O-dokuro", () => Story.KillQuest(481, "odokuro", "O-dokuro"), ClassType.Solo),
            new(484, "yokaiwar", "O-Dokuro's Head", () => Story.KillQuest(484, "yokaiwar", "O-Dokuro's Head"), ClassType.Solo),
            new(
                488,
                "kitsune",
                "Kitsune",
                () =>
                {
                    core.EnsureAccept(488);
                    core.KillKitsune("Defeated Kitsune", isTemp: true);
                    core.EnsureComplete(488);
                },
                ClassType.Solo
            ),
        };

        return RunCoordinatedStoryChain("STEP3A_LOC_KITSUNE", steps, isEnabled: () => !IsDone());
    }

    private bool Run13LoCWolfwing()
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => IsStoryQuestDone(597) || IsStoryQuestDone(598);

        var steps = new CoordinatedStoryStep[]
        {
            new(494, "darkoviagrave", "*", () => Story.MapItemQuest(494, "darkoviagrave", 97), isCombat: false),
            new(495, "darkoviagrave", "Skeletal Fire Mage", () => Story.KillQuest(495, "darkoviagrave", "Skeletal Fire Mage")),
            new(496, "darkoviagrave", "Rattlebones", () => Story.KillQuest(496, "darkoviagrave", "Rattlebones")),
            new(497, "darkoviagrave", "Albino Bat", () => Story.KillQuest(497, "darkoviagrave", "Albino Bat")),
            new(498, "darkoviagrave", "Blightfang", () => Story.KillQuest(498, "darkoviagrave", "Blightfang"), ClassType.Solo),
            new(308, "greenguardeast", "Wolf", () => Story.KillQuest(308, "greenguardeast", "Wolf")),
            new(309, "greenguardwest", "Slime", () => Story.KillQuest(309, "greenguardwest", "Slime")),
            new(310, "greenguardwest", "Frogzard", () => Story.KillQuest(310, "greenguardwest", "Frogzard")),
            new(311, "greenguardeast", "Spider", () => Story.KillQuest(311, "greenguardeast", "Spider")),
            new(
                514,
                "greenguardwest",
                "*",
                () =>
                {
                    core.AddDrop("Red's Big Wolf Slaying Axe");
                    core.EnsureAccept(514);
                    if (!core.CheckInventory("Red's Big Wolf Slaying Axe"))
                    {
                        core.EnsureAccept(515);
                        core.HuntMonster("greenguardeast", "Spider", "Spider Documentation", log: false);
                        core.HuntMonster("greenguardeast", "Wolf", "Wolf Documentation", log: false);
                        core.HuntMonster("greenguardwest", "Slime", "Slime Documentation", log: false);
                        core.HuntMonster("greenguardwest", "Frogzard", "Frogzard Documentation", log: false);
                        core.KillMonster("greenguardwest", "West12", "Up", "Big Bad Boar", "Wereboar Documentation", log: false);
                        core.EnsureComplete(515);
                        Bot.Wait.ForPickup("Red's Big Wolf Slaying Axe");
                    }
                    core.EnsureComplete(514);
                }
            ),
            new(516, "darkoviaforest", "Dire Wolf", () => Story.KillQuest(516, "darkoviaforest", "Dire Wolf")),
            new(
                517,
                "darkoviaforest",
                "Blood Maggot",
                () =>
                {
                    core.EnsureAccept(517);
                    core.HuntMonster("darkoviaforest", "Blood Maggot", "Vial of Blood", 3, log: false);
                    core.HuntMonster("darkoviaforest", "Blood Maggot", "Vial of Sweat", 2, log: false);
                    core.HuntMonster("darkoviaforest", "Blood Maggot", "Vial of Tears", log: false);
                    core.EnsureComplete(517);
                }
            ),
            new(
                518,
                "darkoviaforest",
                "Lich of the Stone",
                () => Story.KillQuest(518, "darkoviaforest", "Lich of the Stone"),
                ClassType.Solo
            ),
            new(519, "safiria", "Blood Maggot", () => Story.KillQuest(519, "safiria", "Blood Maggot")),
            new(520, "safiria", "Albino Bat", () => Story.KillQuest(520, "safiria", "Albino Bat")),
            new(521, "safiria", "Chaos Lycan", () => Story.KillQuest(521, "safiria", "Chaos Lycan")),
            new(522, "safiria", "Twisted Paw", () => Story.KillQuest(522, "safiria", "Twisted Paw"), ClassType.Solo),
            new(534, "lycan", "Dire Wolf", () => Story.KillQuest(534, "lycan", "Dire Wolf")),
            new(
                535,
                "lycan",
                "*",
                () =>
                {
                    core.EnsureAccept(535);
                    core.HuntMonster("lycan", "Lycan Knight", "Lycan Knight Defeated", 2, log: false);
                    core.HuntMonster("lycan", "Lycan", "Lycan Defeated", 5, log: false);
                    core.EnsureComplete(535);
                }
            ),
            new(536, "lycan", "Chaos Vampire Knight", () => Story.KillQuest(536, "lycan", "Chaos Vampire Knight")),
            new(537, "lycan", "Sanguine", () => Story.KillQuest(537, "lycan", "Sanguine"), ClassType.Solo),
            new(552, "", "*", () => Story.ChainQuest(552), isCombat: false),
            new(
                564,
                "lycanwar",
                "Edvard",
                () =>
                {
                    core.EnsureAccept(564);
                    core.KillMonster("lycanwar", "Boss", "Left", "Edvard", log: false);
                    Bot.Sleep(5000);
                    Story.MapItemQuest(564, "chaoscave", 107);
                },
                ClassType.Solo
            ),
            new(565, "chaoscave", "Werepyre", () => Story.KillQuest(565, "chaoscave", "Werepyre")),
            new(
                566,
                "chaoscave",
                "Werepyre",
                () =>
                {
                    core.EnsureAccept(566);
                    core.KillMonster("chaoscave", "r3", "Left", "Werepyre", "Secret Words", log: false);
                    core.EnsureComplete(566);
                }
            ),
            new(
                567,
                "chaoscave",
                "DracoWerePyre",
                () =>
                {
                    Bot.Quests.UpdateQuest(567);
                    core.EnsureAccept(567);
                    core.KillMonster("chaoscave", "r5", "Left", "DracoWerePyre", "DracoWerePyre Defeated", log: false);
                    core.EnsureComplete(567);
                    Bot.Quests.UpdateQuest(597);
                },
                ClassType.Solo
            ),
            new(
                597,
                "wolfwing",
                "Wolfwing",
                () =>
                {
                    if (core.HeroAlignment != 1)
                        core.ChangeAlignment(Alignment.Good);
                    Story.ChainQuest(597);
                },
                ClassType.Solo,
                isCombat: false
            ),
        };

        return RunCoordinatedStoryChain("STEP3A_LOC_WOLFWING", steps, isEnabled: () => !IsDone(), "Red's Big Wolf Slaying Axe");
    }

    private bool Run13LoCLedgermayne()
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => IsStoryQuestDone(847);

        var steps = new CoordinatedStoryStep[]
        {
            new(805, "arcangrove", "*", () => Story.MapItemQuest(805, "arcangrove", 139), isCombat: false),
            new(806, "cloister", "*", () => Story.MapItemQuest(806, "cloister", 142), isCombat: false),
            new(807, "cloister", "*", () => Story.MapItemQuest(807, "cloister", 140), isCombat: false),
            new(808, "cloister", "Acornent", () => Story.KillQuest(808, "cloister", "Acornent")),
            new(809, "cloister", "Karasu", () => Story.KillQuest(809, "cloister", "Karasu")),
            new(
                810,
                "cloister",
                "*",
                () =>
                {
                    core.EnsureAccept(810);
                    if (core.CheckInventory(43280))
                        core.SellItem(43280, all: true);
                    Adv.BuyItem("embersea", 1100, 5572, shopItemID: 17967);
                    core.GetMapItem(141, 3, "cloister");
                    core.EnsureComplete(810);
                },
                isCombat: false
            ),
            new(811, "cloister", "Wendigo", () => Story.KillQuest(811, "cloister", "Wendigo"), ClassType.Solo),
            new(813, "mudluk", "*", () => Story.MapItemQuest(813, "mudluk", 143), isCombat: false),
            new(814, "mudluk", "Swamp Lurker", () => Story.KillQuest(814, "mudluk", "Swamp Lurker")),
            new(815, "mudluk", "Swamp Lurker", () => Story.KillQuest(815, "mudluk", "Swamp Lurker")),
            new(816, "arcangrove", "Gorillaphant", () => Story.KillQuest(816, "arcangrove", "Gorillaphant")),
            new(817, "mudluk", "Swamp Frogdrake", () => Story.KillQuest(817, "mudluk", "Swamp Frogdrake")),
            new(818, "mudluk", "Tiger Leech", () => Story.KillQuest(818, "mudluk", "Tiger Leech"), ClassType.Solo),
            new(825, "natatorium", "*", () => Story.MapItemQuest(825, "natatorium", 144), isCombat: false),
            new(826, "natatorium", "*", () => Story.MapItemQuest(826, "natatorium", 145, 12), isCombat: false),
            new(827, "natatorium", "Anglerfish", () => Story.KillQuest(827, "natatorium", "Anglerfish")),
            new(828, "natatorium", "Merdraconian", () => Story.KillQuest(828, "natatorium", "Merdraconian")),
            new(
                829,
                "cloister",
                "*",
                () =>
                {
                    core.EnsureAccept(829);
                    core.HuntMonster("arcangrove", "Seed Spitter", "Brain Coral", 5, log: false);
                    core.HuntMonster("cloister", "Acornent", "Staghorns", 4, log: false);
                    core.HuntMonster("cloister", "Karasu", "Sea Fan", 3, log: false);
                    core.HuntMonster("cloister", "Wendigo", "Sea Whip", log: false);
                    core.HuntMonster("mudluk", "Swamp Frogdrake", "Anemones", 6, log: false);
                    core.EnsureComplete(829);
                },
                ClassType.Solo
            ),
            new(830, "natatorium", "Nessie", () => Story.KillQuest(830, "natatorium", "Nessie"), ClassType.Solo),
            new(831, "gilead", "*", () => Story.MapItemQuest(831, "gilead", 146), isCombat: false),
            new(
                832,
                "gilead",
                "Earth Elemental",
                () =>
                {
                    core.EnsureAccept(832);
                    core.HuntMonster("gilead", "Earth Elemental", "Dregs Essence", 5, log: false);
                    core.HuntMonster("arcangrove", "Seed Spitter", "Spitter Spirit", 4, log: false);
                    core.EnsureComplete(832);
                }
            ),
            new(
                833,
                "gilead",
                "Water Elemental",
                () =>
                {
                    core.EnsureAccept(833);
                    core.HuntMonster("gilead", "Water Elemental", "Aqueous Essence", 5, log: false);
                    core.HuntMonster("natatorium", "Merdraconian", "MerCore", 6, log: false);
                    core.EnsureComplete(833);
                }
            ),
            new(
                834,
                "gilead",
                "Wind Elemental",
                () =>
                {
                    core.EnsureAccept(834);
                    core.HuntMonster("gilead", "Wind Elemental", "Welkin Essence", 5, log: false);
                    core.HuntMonster("cloister", "Karasu", "Karasu Soul", 8, log: false);
                    core.EnsureComplete(834);
                }
            ),
            new(
                835,
                "gilead",
                "Fire Elemental",
                () =>
                {
                    core.EnsureAccept(835);
                    core.HuntMonster("gilead", "Fire Elemental", "Pyre Essence", 5, log: false);
                    core.HuntMonster("mudluk", "Swamp Frogdrake", "Fire Salamander", 5, log: false);
                    core.EnsureComplete(835);
                }
            ),
            new(836, "gilead", "Mana Elemental", () => Story.KillQuest(836, "gilead", "Mana Elemental"), ClassType.Solo),
            new(838, "mafic", "*", () => Story.MapItemQuest(838, "mafic", 147), isCombat: false),
            new(839, "mafic", "Volcanic Maggot", () => Story.KillQuest(839, "mafic", "Volcanic Maggot")),
            new(840, "mafic", "Scoria Serpent", () => Story.KillQuest(840, "mafic", "Scoria Serpent")),
            new(841, "mafic", "Living Fire", () => Story.KillQuest(841, "mafic", "Living Fire")),
            new(842, "mafic", "Mafic Dragon", () => Story.KillQuest(842, "mafic", "Mafic Dragon"), ClassType.Solo),
            new(843, "elemental", "Mana Imp", () => Story.KillQuest(843, "elemental", "Mana Imp")),
            new(844, "elemental", "Mana Falcon", () => Story.KillQuest(844, "elemental", "Mana Falcon")),
            new(
                845,
                "elemental",
                "*",
                () =>
                {
                    core.EnsureAccept(845);
                    core.HuntMonster("mafic", "Mafic Dragon", "Astral Orb of Mafic", log: false);
                    core.HuntMonster("cloister", "Wendigo", "Astral Orb of the Cloister", log: false);
                    core.HuntMonster("mudluk", "Tiger Leech", "Astral Orb of Mudluk", log: false);
                    core.HuntMonster("natatorium", "Nessie", "Astral Orb of Natatorium", log: false);
                    core.HuntMonster("gilead", "Mana Elemental", "Astral Orb of Gilead", log: false);
                    core.EnsureComplete(845);
                },
                ClassType.Solo
            ),
            new(
                846,
                "elemental",
                "Mana Golem",
                () =>
                {
                    core.EnsureAccept(846);
                    Bot.Quests.UpdateQuest(847);
                    core.HuntMonster("elemental", "Mana Golem", "Mana Golem Defeated", log: false);
                    core.EnsureComplete(846);
                },
                ClassType.Solo
            ),
            new(
                847,
                "ledgermayne",
                "Ledgermayne",
                () =>
                {
                    core.EnsureAccept(847);
                    Bot.Events.ExtensionPacketReceived -= LedgermayneZoneListener;
                    Bot.Events.ExtensionPacketReceived += LedgermayneZoneListener;
                    try
                    {
                        core.HuntMonster("ledgermayne", "Ledgermayne", "Ledgermayne Defeated", log: false);
                    }
                    finally
                    {
                        Bot.Events.ExtensionPacketReceived -= LedgermayneZoneListener;
                    }
                    core.EnsureComplete(847);
                },
                ClassType.Solo
            ),
        };

        return RunCoordinatedStoryChain("STEP3A_LOC_LEDGERMAYNE", steps, isEnabled: () => !IsDone());
    }

    private async void LedgermayneZoneListener(dynamic packet)
    {
        if (
            Bot.ShouldExit
            || Bot.Player?.Alive != true
            || !string.Equals(Bot.Map?.Name, "ledgermayne", StringComparison.OrdinalIgnoreCase)
            || packet?["params"]?.type?.ToString() != "json"
        )
            return;

        dynamic data = packet["params"].dataObj;
        if (data?.cmd?.ToString() != "event")
            return;

        string? zoneSet = data?.args?.zoneSet?.ToString();
        if (zoneSet is null)
            return;

        int x;
        int y;

        if (zoneSet.Equals("A", StringComparison.OrdinalIgnoreCase))
            (x, y) = (292, 355);
        else if (zoneSet.Equals("B", StringComparison.OrdinalIgnoreCase))
            (x, y) = (750, 350);
        else if (zoneSet.Length == 0)
            (x, y) = (592, 250);
        else
            return;

        await Task.Run(() => Bot.Player.WalkTo(x, y, 9));
    }

    private bool Run13LoCTibicenas()
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => IsStoryQuestDone(1005);

        var steps = new CoordinatedStoryStep[]
        {
            new(930, "sandport", "*", () => Story.MapItemQuest(930, "sandport", 251), isCombat: false),
            new(931, "sandport", "Sandshark", () => Story.KillQuest(931, "sandport", "Sandshark")),
            new(932, "sandport", "Tomb Robber", () => Story.KillQuest(932, "sandport", "Tomb Robber")),
            new(933, "sandport", "Tomb Robber", () => Story.KillQuest(933, "sandport", "Tomb Robber")),
            new(
                934,
                "sandport",
                "*",
                () =>
                {
                    core.EnsureAccept(934);
                    core.KillMonster("sandport", "r6", "Left", "Sell-Sword Leader", "Sell-Sword Leader Defeated", log: false);
                    core.KillMonster("sandport", "r5", "Left", "Horc Sell-Sword", "Horc Sell-Swords Defeated", 3, log: false);
                    core.EnsureComplete(934);
                    Bot.Quests.UpdateQuest(4614);
                }
            ),
            new(967, "pyramid", "Golden Scarab", () => Story.KillQuest(967, "pyramid", "Golden Scarab")),
            new(968, "pyramid", "Anubis Deathguard", () => Story.KillQuest(968, "pyramid", "Anubis Deathguard")),
            new(969, "pyramid", "Mummy", () => Story.KillQuest(969, "pyramid", "Mummy")),
            new(970, "pyramid", "Golden Scarab", () => Story.KillQuest(970, "pyramid", "Golden Scarab")),
            new(971, "pyramid", "*", () => Story.MapItemQuest(971, "pyramid", 304), isCombat: false),
            new(
                972,
                "wanders",
                "Kalestri Worshiper",
                () =>
                {
                    core.EnsureAccept(972);
                    core.KillMonster("wanders", "r2", "Right", "Kalestri Worshiper", "Dark Medallion", 8, log: false);
                    core.EnsureComplete(972);
                }
            ),
            new(
                973,
                "wanders",
                "Kalestri Hound",
                () =>
                {
                    core.EnsureAccept(973);
                    core.KillMonster("wanders", "r3", "Right", "Kalestri Hound", "Hound Defeated", 10, log: false);
                    core.EnsureComplete(973);
                }
            ),
            new(
                974,
                "wanders",
                "Kalestri Hound",
                () =>
                {
                    core.EnsureAccept(974);
                    core.KillMonster("wanders", "r3", "Right", "Kalestri Hound", "Evil Essence", 10, log: false);
                    core.EnsureComplete(974);
                }
            ),
            new(
                975,
                "wanders",
                "Lotus Spider",
                () =>
                {
                    core.EnsureAccept(975);
                    core.KillMonster("wanders", "r5", "Right", "Lotus Spider", "Spider Defeated", 10, log: false);
                    core.EnsureComplete(975);
                }
            ),
            new(976, "wanders", "*", () => Story.MapItemQuest(976, "wanders", 306), isCombat: false),
            new(
                977,
                "wanders",
                "Lotus Spider",
                () =>
                {
                    core.EnsureAccept(977);
                    core.KillMonster("wanders", "r5", "Right", "Lotus Spider", "Dreamsand", log: false);
                    core.EnsureComplete(977);
                }
            ),
            new(
                978,
                "wanders",
                "Sek-Duat",
                () =>
                {
                    core.EnsureAccept(978);
                    core.KillMonster("wanders", "Boss", "Left", "Sek-Duat", "Sek-Duat Defeated", log: false);
                    core.EnsureComplete(978);
                },
                ClassType.Solo
            ),
            new(995, "sandcastle", "*", () => Story.MapItemQuest(995, "sandcastle", 361), isCombat: false),
            new(996, "sandcastle", "War Hyena", () => Story.KillQuest(996, "sandcastle", "War Hyena")),
            new(997, "sandcastle", "War Mummy", () => Story.KillQuest(997, "sandcastle", "War Mummy")),
            new(998, "sandcastle", "War Hyena", () => Story.KillQuest(998, "sandcastle", "War Hyena")),
            new(999, "sandcastle", "Chaos Sphinx", () => Story.KillQuest(999, "sandcastle", "Chaos Sphinx"), ClassType.Solo),
            new(1000, "djinn", "Lamia", () => Story.KillQuest(1000, "djinn", "Lamia")),
            new(1001, "sandsea", "Desert Vase", () => Story.KillQuest(1001, "sandsea", "Desert Vase")),
            new(1002, "sandsea", "Bupers Camel", () => Story.KillQuest(1002, "sandsea", "Bupers Camel")),
            new(1003, "djinn", "Harpy", () => Story.KillQuest(1003, "djinn", "Harpy")),
            new(1004, "djinn", "*", () => Story.MapItemQuest(1004, "djinn", 370, 5), isCombat: false),
            new(1005, "djinn", "Tibicenas", () => Story.KillQuest(1005, "djinn", "Tibicenas"), ClassType.Solo),
        };

        return RunCoordinatedStoryChain("STEP3A_LOC_TIBICENAS", steps, isEnabled: () => !IsDone());
    }

    private bool Run13LoCKhasaanda()
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => IsStoryQuestDone(1473) || IsStoryQuestDone(1468);

        var steps = new CoordinatedStoryStep[]
        {
            new(
                1232,
                "crossroads",
                "*",
                () =>
                {
                    core.EnsureAccept(1232);
                    core.HuntMonster("crossroads", "Chinchilizard", "Scaly Skin Scrub", 7, log: false);
                    core.HuntMonster("bloodtusk", "Trollola Plant", "Perfumed Trollola Flower", 5, log: false);
                    core.GetMapItem(523, 1, "bloodtusk");
                    core.EnsureComplete(1232);
                }
            ),
            new(
                1233,
                "crossroads",
                "*",
                () =>
                {
                    core.EnsureAccept(1233);
                    core.HuntMonster("crossroads", "Lemurphant", "Lemurphant Stones", 5, log: false);
                    core.HuntMonster("crossroads", "Koalion", "Golden Down-fur", 5, log: false);
                    core.EnsureComplete(1233);
                }
            ),
            new(
                1234,
                "crossroads",
                "*",
                () =>
                {
                    core.EnsureAccept(1234);
                    core.KillMonster("bloodtusk", "r8", "Left", "Crystal-Rock", "Polished Rocks", 3, log: false);
                    core.HuntMonster("crossroads", "Lemurphant", "Lemurphant Ivory", 5, log: false);
                    core.HuntMonster("crossroads", "Chinchilizard", "Liz-Leather Thongs", 5, log: false);
                    core.GetMapItem(525, 1, "crossroads");
                    core.EnsureComplete(1234);
                }
            ),
            new(
                1235,
                "crossroads",
                "*",
                () =>
                {
                    core.EnsureAccept(1235);
                    core.HuntMonster("bloodtusk", "Trollola Plant", "Trollola Plant Resin", 4, log: false);
                    core.HuntMonster("crossroads", "Lemurphant", "Lemurphant Musk", 5, log: false);
                    core.HuntMonster("crossroads", "Koalion", "Fur for Firestarting", 5, log: false);
                    core.GetMapItem(521, 10, "crossroads");
                    core.EnsureComplete(1235);
                }
            ),
            new(1236, "", "*", () => Story.ChainQuest(1236), isCombat: false),
            new(
                1237,
                "crossroads",
                "*",
                () =>
                {
                    core.EnsureAccept(1237);
                    core.HuntMonster("bloodtusk", "Rock", "Skin of the Mountain", 3, log: false);
                    core.HuntMonster("crossroads", "Koalion", "Koalion Claw", 5, log: false);
                    core.HuntMonster("crossroads", "Lemurphant", "Lemurphant Tusks", 5, log: false);
                    core.GetMapItem(524, 5, "crossroads");
                    core.GetMapItem(522, 5, "crossroads");
                    core.EnsureComplete(1237);
                }
            ),
            new(1241, "", "*", () => Story.ChainQuest(1241), isCombat: false),
            new(1273, "", "*", () => Story.ChainQuest(1273), isCombat: false),
            new(1280, "ravinetemple", "*", () => Story.MapItemQuest(1280, "ravinetemple", 553), isCombat: false),
            new(
                1281,
                "ravinetemple",
                "*",
                () =>
                {
                    core.EnsureAccept(1281);
                    core.GetMapItem(554, 5, "ravinetemple");
                    core.GetMapItem(555, 10, "ravinetemple");
                    core.GetMapItem(556, 10, "ravinetemple");
                    core.EnsureComplete(1281);
                },
                isCombat: false
            ),
            new(1282, "ravinetemple", "Temple Guardian", () => Story.KillQuest(1282, "ravinetemple", "Temple Guardian")),
            new(
                1283,
                "ravinetemple",
                "Temple Guardian",
                () =>
                {
                    core.EnsureAccept(1283);
                    core.GetMapItem(557, 10, "ravinetemple");
                    core.HuntMonster("ravinetemple", "Temple Guardian", "Sharpened Bone Stake", 5, log: false);
                    core.EnsureComplete(1283);
                }
            ),
            new(1284, "ravinetemple", "Temple Guardian", () => Story.KillQuest(1284, "ravinetemple", "Temple Guardian")),
            new(1375, "alliance", "*", () => Story.MapItemQuest(1375, "alliance", new[] { 679, 680 }), isCombat: false),
            new(
                1376,
                "alliance",
                "*",
                () =>
                {
                    core.EnsureAccept(1376);
                    core.HuntMonster("alliance", "Good Soldier", "Good Soldier Vanquished", 10, log: false);
                    core.HuntMonster("alliance", "Evil Soldier", "Evil Soldier Vanquished", 10, log: false);
                    core.EnsureComplete(1376);
                }
            ),
            new(1377, "alliance", "*", () => Story.MapItemQuest(1377, "alliance", 675, 10), isCombat: false),
            new(1378, "alliance", "*", () => Story.MapItemQuest(1378, "alliance", 676), isCombat: false),
            new(1379, "alliance", "Chaorrupted Evil Soldier", () => Story.KillQuest(1379, "alliance", "Chaorrupted Evil Soldier")),
            new(
                1380,
                "alliance",
                "*",
                () =>
                {
                    core.EnsureAccept(1380);
                    core.HuntMonster("alliance", "General Cynari", "Cynari Defeated!", log: false);
                    core.HuntMonster("alliance", "General Tibias", "Tibias Defeated!", log: false);
                    core.EnsureComplete(1380);
                },
                ClassType.Solo
            ),
            new(1424, "ancienttemple", "Chaotic Vulture", () => Story.KillQuest(1424, "ancienttemple", "Chaotic Vulture")),
            new(
                1425,
                "ancienttemple",
                "Chaotic Vulture",
                () =>
                {
                    core.EnsureAccept(1425);
                    core.GetMapItem(706, 7, "ancienttemple");
                    core.HuntMonster("ancienttemple", "Chaotic Vulture", "Stolen Urn", 7, log: false);
                    core.EnsureComplete(1425);
                }
            ),
            new(1426, "ancienttemple", "Chaos Troll Spirit", () => Story.KillQuest(1426, "ancienttemple", "Chaos Troll Spirit")),
            new(1427, "ancienttemple", "Serpentress", () => Story.KillQuest(1427, "ancienttemple", "Serpentress"), ClassType.Solo),
            new(1428, "ancienttemple", "*", () => Story.MapItemQuest(1428, "ancienttemple", 707), isCombat: false),
            new(1456, "orecavern", "*", () => Story.MapItemQuest(1456, "orecavern", 717), isCombat: false),
            new(
                1457,
                "orecavern",
                "Crashroom",
                () =>
                {
                    core.EnsureAccept(1457);
                    core.GetMapItem(719, 5, "orecavern");
                    core.HuntMonster("orecavern", "Crashroom", "Light Orb Recovered", 10, log: false);
                    core.EnsureComplete(1457);
                }
            ),
            new(1458, "orecavern", "*", () => Story.MapItemQuest(1458, "orecavern", 718, 5), isCombat: false),
            new(1459, "orecavern", "Chaorrupted Evil Soldier", () => Story.KillQuest(1459, "orecavern", "Chaorrupted Evil Soldier")),
            new(1460, "orecavern", "Naga Baas", () => Story.KillQuest(1460, "orecavern", "Naga Baas"), ClassType.Solo),
            new(1469, "dreamnexus", "*", () => Story.MapItemQuest(1469, "dreamnexus", new[] { 734, 735, 736, 737 }), isCombat: false),
            new(
                1470,
                "dreamnexus",
                "*",
                () =>
                {
                    core.EnsureAccept(1470);
                    core.HuntMonster("dreamnexus", "Dark Wyvern", "Wyvern Scales", 2, log: false);
                    core.HuntMonster("dreamnexus", "Dark Wyvern", "Wyvern Claws", 2, log: false);
                    core.HuntMonster("dreamnexus", "Aether Serpent", "Serpent Fangs", 2, log: false);
                    core.HuntMonster("dreamnexus", "Aether Serpent", "Serpent Hair", 2, log: false);
                    core.EnsureComplete(1470);
                }
            ),
            new(
                1471,
                "dreamnexus",
                "*",
                () =>
                {
                    core.EnsureAccept(1471);
                    core.GetMapItem(738, 10, "dreamnexus");
                    core.GetMapItem(739, 11, "dreamnexus");
                    core.EnsureComplete(1471);
                },
                isCombat: false
            ),
            new(
                1472,
                "dreamnexus",
                "Solar Phoenix",
                () =>
                {
                    core.EnsureAccept(1472);
                    core.HuntMonster("dreamnexus", "Solar Phoenix", "Phoenix Tear", 10, log: false);
                    core.HuntMonster("dreamnexus", "Solar Phoenix", "Phoenix Blood", 5, log: false);
                    core.EnsureComplete(1472);
                }
            ),
            new(
                1473,
                "dreamnexus",
                "Khasaanda",
                () =>
                {
                    core.EnsureAccept(1473);
                    core.KillMonster("dreamnexus", "r17a", "Up", "Khasaanda", "Khasaanda Defeated!", log: false);
                    core.EnsureComplete(1473);
                    Bot.Wait.ForQuestComplete(1473);
                },
                ClassType.Solo
            ),
        };

        return RunCoordinatedStoryChain("STEP3A_LOC_KHASAANDA", steps, isEnabled: () => !IsDone());
    }

    private bool Run13LoCIadoa()
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => IsStoryQuestDone(2519);

        var steps = new CoordinatedStoryStep[]
        {
            new(2239, "thespan", "*", () => Story.MapItemQuest(2239, "thespan", new[] { 1358, 1359, 1360, 1361, 1362, 1363 }), isCombat: false),
            new(
                2240,
                "timelibrary",
                "*",
                () =>
                {
                    core.EnsureAccept(2240);
                    core.HuntMonster("timelibrary", "Sneak", "AQ Dimension Key", 1, log: false);
                    core.HuntMonster("timelibrary", "Tog", "DF Dimension Key", 1, log: false);
                    core.HuntMonster("timelibrary", "Shadowscythe", "MQ Dimension Key", 1, log: false);
                    core.EnsureComplete(2240);
                }
            ),
            new(
                2241,
                "timelibrary",
                "*",
                () =>
                {
                    core.EnsureAccept(2241);
                    core.HuntMonster("timelibrary", "Moglin Ghost", "Necromancy in AQ Knowledge", log: false);
                    core.HuntMonster("timelibrary", "Undead Knight", "Tales of Planet-Peril Page", 6, log: false);
                    core.GetMapItem(1365, 3, "timelibrary");
                    core.EnsureComplete(2241);
                }
            ),
            new(
                2242,
                "timelibrary",
                "Tog",
                () =>
                {
                    core.EnsureAccept(2242);
                    core.HuntMonster("timelibrary", "Tog", "Elemental Orb Knowledge", 8, log: false);
                    core.HuntMonster("timelibrary", "Tog", "\"Draconic Prophecy\" Page", 6, log: false);
                    core.GetMapItem(1366, 2, "timelibrary");
                    core.EnsureComplete(2242);
                }
            ),
            new(
                2243,
                "timelibrary",
                "*",
                () =>
                {
                    core.EnsureAccept(2243);
                    core.HuntMonster("timelibrary", "Shadowscythe", "Shadowscythe Combat Strategy", 7, log: false);
                    core.HuntMonster("timelibrary", "Training Globe", "Galactic Hypertron Engines: A Primer", log: false);
                    core.GetMapItem(1367, 1, "timelibrary");
                    core.EnsureComplete(2243);
                }
            ),
            new(
                2244,
                "timelibrary",
                "*",
                () =>
                {
                    core.EnsureAccept(2244);
                    core.HuntMonster("timelibrary", "Queen's Recruit", "The Future is Now", 3, log: false);
                    core.HuntMonster("timelibrary", "Queen's Recruit", "Past Failures Brought Us Here", 2, log: false);
                    core.HuntMonster("timelibrary", "Queen's Knight", "Princess Freed... but for what?", 2, log: false);
                    core.GetMapItem(1368, 1, "timelibrary");
                    core.EnsureComplete(2244);
                }
            ),
            new(2253, "timevoid", "Ephemerite", () => Story.KillQuest(2253, "timevoid", "Ephemerite")),
            new(
                2254,
                "timevoid",
                "Time-Travel Fairy",
                () =>
                {
                    core.EnsureAccept(2254);
                    core.HuntMonster("timevoid", "Time-Travel Fairy", "Exaglass", 4, log: false);
                    core.HuntMonster("timevoid", "Time-Travel Fairy", "Fairy Plasma", 8, log: false);
                    core.GetMapItem(1438, 16, "timevoid");
                    core.EnsureComplete(2254);
                }
            ),
            new(
                2255,
                "timevoid",
                "*",
                () =>
                {
                    core.EnsureAccept(2255);
                    core.GetMapItem(1439, 12, "timevoid");
                    core.HuntMonster("timevoid", "Ephemerite", "Ephemeral Dust", 4, log: false);
                    core.HuntMonster("timevoid", "Time-Travel Fairy", "Fairy Plasma", 4, log: false);
                    core.EnsureComplete(2255);
                }
            ),
            new(
                2256,
                "timevoid",
                "*",
                () =>
                {
                    core.EnsureAccept(2256);
                    core.HuntMonster("timevoid", "Time-Travel Fairy", "Powdered Fairy Wings", 6, log: false);
                    core.HuntMonster("timevoid", "Void Phoenix", "Dried Phoenix Tears", 6, log: false);
                    core.EnsureComplete(2256);
                }
            ),
            new(2257, "timevoid", "*", () => Story.MapItemQuest(2257, "timevoid", new[] { 1440, 1441, 1442, 1443 }), isCombat: false),
            new(
                2258,
                "timevoid",
                "Unending Avatar",
                () => Story.KillQuest(2258, "timevoid", "Unending Avatar", AutoCompleteQuest: false),
                ClassType.Solo
            ),
            new(2376, "aqlesson", "*", () => Story.MapItemQuest(2376, "aqlesson", 1467), isCombat: false),
            new(2377, "aqlesson", "Ninja", () => Story.KillQuest(2377, "aqlesson", "Ninja")),
            new(
                2378,
                "aqlesson",
                "*",
                () =>
                {
                    core.EnsureAccept(2378);
                    core.GetMapItem(1468, 8, "aqlesson");
                    core.GetMapItem(1469, 1, "aqlesson");
                    core.EnsureComplete(2378);
                },
                isCombat: false
            ),
            new(
                2379,
                "aqlesson",
                "*",
                () =>
                {
                    core.EnsureAccept(2379);
                    core.GetMapItems(new[] { (1470, 3), (1471, 3) }, "aqlesson");
                    core.HuntMonster("aqlesson", "Eternite Ore", "TimeSpark Acquired", 3, log: false);
                    core.HuntMonster("aqlesson", "Water Elemental", "Tears of Joy Acquired", 3, log: false);
                    core.EnsureComplete(2379);
                }
            ),
            new(
                2380,
                "aqlesson",
                "*",
                () =>
                {
                    core.EnsureAccept(2380);
                    core.GetMapItems(new[] { (1473, 3), (1472, 3) }, "aqlesson");
                    core.HuntMonster("aqlesson", "Ice Elemental", "Frigid Liquid Acquired", 3, log: false);
                    core.HuntMonster("aqlesson", "Fire Elemental", "Heart of Lava Acquired", 3, log: false);
                    core.EnsureComplete(2380);
                }
            ),
            new(2381, "aqlesson", "Void Dragon", () => Story.KillQuest(2381, "aqlesson", "Void Dragon")),
            new(2382, "aqlesson", "Firezard", () => Story.KillQuest(2382, "aqlesson", "Firezard")),
            new(2383, "aqlesson", "Ice Elemental", () => Story.KillQuest(2383, "aqlesson", "Ice Elemental")),
            new(2384, "thespan", "*", () => Story.MapItemQuest(2384, "thespan", 1474), isCombat: false),
            new(2385, "aqlesson", "Akriloth", () => Story.KillQuest(2385, "aqlesson", "Akriloth"), ClassType.Solo),
            new(2386, "aqlesson", "Carnax", () => Story.KillQuest(2386, "aqlesson", "Carnax"), ClassType.Solo),
            new(2470, "dflesson", "*", () => Story.MapItemQuest(2470, "dflesson", 1549, 8), isCombat: false),
            new(
                2471,
                "dflesson",
                "Fire Elemental",
                () =>
                {
                    core.EnsureAccept(2471);
                    core.HuntMonster("dflesson", "Fire Elemental", "Slain Flame Elemental", 8, log: false);
                    core.HuntMonster("dflesson", "Fire Elemental", "Chaos Gemerald", 4, log: false);
                    core.EnsureComplete(2471);
                }
            ),
            new(
                2472,
                "dflesson",
                "*",
                () =>
                {
                    core.EnsureAccept(2472);
                    core.HuntMonster("dflesson", "Lava Slime", "Slain Slime", 5, log: false);
                    core.HuntMonster("dflesson", "Fire Elemental", "Slain Elemental", 6, log: false);
                    core.HuntMonster("dflesson", "Fire Elemental", "Blue Clue", log: false);
                    core.EnsureComplete(2472);
                }
            ),
            new(
                2473,
                "dflesson",
                "*",
                () =>
                {
                    core.EnsureAccept(2473);
                    core.HuntMonster("dflesson", "Tog", "Life AND the Universe", 4, log: false);
                    core.HuntMonster("dflesson", "Agitated Orb", "Everything", 5, log: false);
                    core.HuntMonster("dflesson", "Agitated Orb", "Hoopy Frood's Towel", 3, log: false);
                    core.EnsureComplete(2473);
                }
            ),
            new(2474, "dflesson", "Vultragon", () => Story.KillQuest(2474, "dflesson", "Vultragon")),
            new(2475, "dflesson", "Chaos Sp-Eye", () => Story.KillQuest(2475, "dflesson", "Chaos Sp-Eye")),
            new(2476, "dflesson", "Chaorrupted Evil Soldier", () => Story.KillQuest(2476, "dflesson", "Chaorrupted Evil Soldier")),
            new(
                2477,
                "dflesson",
                "*",
                () =>
                {
                    core.EnsureAccept(2477);
                    core.HuntMonster("dflesson", "Lava Golem", "Golem Crushed", 6, log: false);
                    core.HuntMonster("dflesson", "Fire Elemental", "Elemental Eliminated", 3, log: false);
                    core.EnsureComplete(2477);
                }
            ),
            new(
                2478,
                "dflesson",
                "*",
                () =>
                {
                    core.EnsureAccept(2478);
                    core.HuntMonster("dflesson", "Chaotic Horcboar", "Hero Protein", 1, log: false);
                    core.HuntMonster("dflesson", "Chaotic Chicken", "Spell Rune", 5, log: false);
                    core.EnsureComplete(2478);
                }
            ),
            new(
                2479,
                "dflesson",
                "Fluffy the Dracolich",
                () => Story.KillQuest(2479, "dflesson", "Fluffy the Dracolich"),
                ClassType.Solo
            ),
            new(2504, "mqlesson", "*", () => Story.MapItemQuest(2504, "mqlesson", 1580, GetReward: false), isCombat: false),
            new(2505, "mqlesson", "Asteroid", () => Story.KillQuest(2505, "mqlesson", "Asteroid")),
            new(2506, "mqlesson", "*", () => Story.MapItemQuest(2506, "mqlesson", 1581, 5), isCombat: false),
            new(2507, "mqlesson", "MystRaven Student", () => Story.KillQuest(2507, "mqlesson", "MystRaven Student")),
            new(2508, "mqlesson", "Training Globe", () => Story.KillQuest(2508, "mqlesson", "Training Globe")),
            new(2509, "mqlesson", "MystRaven Student", () => Story.KillQuest(2509, "mqlesson", "MystRaven Student")),
            new(2510, "mqlesson", "Chaos Shadowscythe", () => Story.KillQuest(2510, "mqlesson", "Chaos Shadowscythe")),
            new(
                2511,
                "mqlesson",
                "Chaos Shadowscythe",
                () =>
                {
                    core.EnsureAccept(2511);
                    core.HuntMonster("mqlesson", "Chaos Shadowscythe", "Truth Glasses", log: false);
                    core.HuntMonster("mqlesson", "Chaos Shadowscythe", "Darkness Destroyed", 13, log: false);
                    core.EnsureComplete(2511);
                }
            ),
            new(2512, "mqlesson", "Dragonoid", () => Story.KillQuest(2512, "mqlesson", "Dragonoid"), ClassType.Solo),
            new(2513, "deepchaos", "Chaotic Merdrac", () => Story.KillQuest(2513, "deepchaos", "Chaotic Merdrac")),
            new(2515, "deepchaos", "Chaos Angler", () => Story.KillQuest(2515, "deepchaos", "Chaos Angler")),
            new(2516, "deepchaos", "*", () => Story.MapItemQuest(2516, "deepchaos", 1582, 3), isCombat: false),
            new(2517, "deepchaos", "Kathool", () => Story.KillQuest(2517, "deepchaos", "Kathool"), ClassType.Solo),
            new(
                2518,
                "timespace",
                "Astral Ephemerite",
                () =>
                {
                    core.EnsureAccept(2518);
                    core.HuntMonster("timespace", "Astral Ephemerite", "Star Death", 6, log: false);
                    core.EnsureComplete(2518);
                }
            ),
            new(
                2519,
                "timespace",
                "Chaos Lord Iadoa",
                () =>
                {
                    core.EnsureAccept(2519);
                    if (!core.CheckInventory("Dragonoid of Hours"))
                        core.HuntMonster("mqlesson", "Dragonoid", "Dragonoid of Hours", isTemp: false, log: false);
                    core.HuntMonster("timespace", "Chaos Lord Iadoa", "Iadoa Defeated", log: false);
                    core.EnsureComplete(2519);
                },
                ClassType.Solo
            ),
        };

        return RunCoordinatedStoryChain("STEP3A_LOC_IADOA", steps, isEnabled: () => !IsDone());
    }

    private bool Run13LoCLionfang()
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => IsStoryQuestDone(2814);

        var steps = new CoordinatedStoryStep[]
        {
            new(2612, "blackhorn", "Restless Undead", () => Story.KillQuest(2612, "blackhorn", "Restless Undead")),
            new(2613, "blackhorn", "*", () => Story.MapItemQuest(2613, "blackhorn", 1615, 10), isCombat: false),
            new(2614, "blackhorn", "Tomb Spider", () => Story.KillQuest(2614, "blackhorn", "Tomb Spider")),
            new(
                2615,
                "blackhorn",
                "*",
                () =>
                {
                    core.EnsureAccept(2615);
                    core.GetMapItem(1616, 1, "blackhorn");
                    core.HuntMonster("blackhorn", "Restless Undead", "Scrap Of Cloth", 3, log: false);
                    core.HuntMonster("blackhorn", "Tomb Spider", "Gas Bladder", 3, log: false);
                    core.EnsureComplete(2615);
                }
            ),
            new(2616, "blackhorn", "*", () => Story.MapItemQuest(2616, "blackhorn", 1617), isCombat: false),
            new(2617, "blackhorn", "Bonefeeder Spider", () => Story.KillQuest(2617, "blackhorn", "Bonefeeder Spider"), ClassType.Solo),
            new(2618, "blackhorn", "*", () => Story.MapItemQuest(2618, "blackhorn", 1618), isCombat: false),
            new(2619, "blackhorn", "Tomb Spider", () => Story.KillQuest(2619, "blackhorn", "Tomb Spider")),
            new(2620, "blackhorn", "Restless Undead", () => Story.KillQuest(2620, "blackhorn", "Restless Undead")),
            new(2621, "blackhorn", "*", () => Story.MapItemQuest(2621, "blackhorn", 1619), isCombat: false),
            new(2622, "onslaughttower", "*", () => Story.MapItemQuest(2622, "onslaughttower", new[] { 1620, 1621, 1622, 1623 }), isCombat: false),
            new(2623, "onslaughttower", "Golden Caster", () => Story.KillQuest(2623, "onslaughttower", "Golden Caster")),
            new(2624, "onslaughttower", "Golden Caster", () => Story.KillQuest(2624, "onslaughttower", "Golden Caster")),
            new(2625, "onslaughttower", "*", () => Story.MapItemQuest(2625, "onslaughttower", 1624, 8), isCombat: false),
            new(2626, "onslaughttower", "*", () => Story.MapItemQuest(2626, "onslaughttower", 1625), isCombat: false),
            new(2627, "onslaughttower", "*", () => Story.MapItemQuest(2627, "onslaughttower", 1626, 4), isCombat: false),
            new(2628, "onslaughttower", "Golden Caster", () => Story.KillQuest(2628, "onslaughttower", "Golden Caster")),
            new(2629, "onslaughttower", "*", () => Story.MapItemQuest(2629, "onslaughttower", 1627), isCombat: false),
            new(
                2630,
                "onslaughttower",
                "Maximillian Lionfang",
                () => Story.KillQuest(2630, "onslaughttower", "Maximillian Lionfang"),
                ClassType.Solo
            ),
            new(2666, "falguard", "Chaonslaught Caster", () => Story.KillQuest(2666, "falguard", "Chaonslaught Caster")),
            new(2667, "falguard", "*", () => Story.MapItemQuest(2667, "falguard", 1628, 6), isCombat: false),
            new(
                2668,
                "falguard",
                "*",
                () =>
                {
                    core.EnsureAccept(2668);
                    core.HuntMonster("falguard", "Chaonslaught Warrior", "Chaonslaught Shield", 2, log: false);
                    core.HuntMonster("falguard", "Chaonslaught Cavalry", "Chaonslaught Sword", 3, log: false);
                    core.EnsureComplete(2668);
                }
            ),
            new(2669, "falguard", "*", () => Story.MapItemQuest(2669, "falguard", 1629), isCombat: false),
            new(2670, "falguard", "Chaonslaught Warrior", () => Story.KillQuest(2670, "falguard", "Chaonslaught Warrior")),
            new(2671, "falguard", "*", () => Story.MapItemQuest(2671, "falguard", 1630), isCombat: false),
            new(2672, "falguard", "*", () => Story.MapItemQuest(2672, "falguard", 1631), isCombat: false),
            new(2673, "falguard", "Chaonslaught Caster", () => Story.KillQuest(2673, "falguard", "Chaonslaught Caster")),
            new(2674, "falguard", "*", () => Story.MapItemQuest(2674, "falguard", 1632), isCombat: false),
            new(2675, "falguard", "Primarch", () => Story.KillQuest(2675, "falguard", "Primarch"), ClassType.Solo),
            new(2720, "deathpits", "Rotting Darkblood", () => Story.KillQuest(2720, "deathpits", "Rotting Darkblood")),
            new(2721, "deathpits", "*", () => Story.MapItemQuest(2721, "deathpits", 1691, 5), isCombat: false),
            new(2722, "deathpits", "Rotting Darkblood", () => Story.KillQuest(2722, "deathpits", "Rotting Darkblood")),
            new(2723, "deathpits", "Rotting Darkblood", () => Story.KillQuest(2723, "deathpits", "Rotting Darkblood")),
            new(2724, "deathpits", "Ghastly Darkblood", () => Story.KillQuest(2724, "deathpits", "Ghastly Darkblood")),
            new(2725, "deathpits", "Ghastly Darkblood", () => Story.KillQuest(2725, "deathpits", "Ghastly Darkblood")),
            new(2726, "deathpits", "*", () => Story.MapItemQuest(2726, "deathpits", 1692, 6), isCombat: false),
            new(2727, "deathpits", "Rotting Darkblood", () => Story.KillQuest(2727, "deathpits", "Rotting Darkblood")),
            new(2728, "deathpits", "Ghastly Darkblood", () => Story.KillQuest(2728, "deathpits", "Ghastly Darkblood")),
            new(2729, "deathpits", "Sundered Darkblood", () => Story.KillQuest(2729, "deathpits", "Sundered Darkblood")),
            new(2730, "deathpits", "*", () => Story.MapItemQuest(2730, "deathpits", 1693, 9), isCombat: false),
            new(
                2731,
                "deathpits",
                "*",
                () =>
                {
                    core.EnsureAccept(2731);
                    core.HuntMonster("deathpits", "Sundered Darkblood", "Primarch Mace", log: false);
                    core.HuntMonster("deathpits", "Rotting Darkblood", "Primarch Trident", log: false);
                    core.HuntMonster("deathpits", "Ghastly Darkblood", "Primarch Spear", log: false);
                    core.EnsureComplete(2731);
                }
            ),
            new(2732, "deathpits", "*", () => Story.MapItemQuest(2732, "deathpits", 1694, 12), isCombat: false),
            new(
                2740,
                "deathpits",
                "Wrathful Vestis",
                () =>
                {
                    core.EnsureAccept(2740);
                    core.GetMapItem(1695, 1, "deathpits");
                    core.HuntMonster("deathpits", "Wrathful Vestis", "Vestis Defeated", 1, log: false);
                    core.EnsureComplete(2740);
                },
                ClassType.Solo
            ),
            new(2792, "venomvaults", "*", () => Story.MapItemQuest(2792, "venomvaults", 1724), isCombat: false),
            new(2793, "venomvaults", "Chaonslaught Warrior", () => Story.KillQuest(2793, "venomvaults", "Chaonslaught Warrior")),
            new(2794, "venomvaults", "*", () => Story.MapItemQuest(2794, "venomvaults", 1725), isCombat: false),
            new(2796, "venomvaults", "*", () => Story.MapItemQuest(2796, "venomvaults", 1726), isCombat: false),
            new(
                2798,
                "venomvaults",
                "Chaonslaught Caster",
                () =>
                {
                    Story.KillQuest(2797, "venomvaults", "Chaonslaught Caster");
                    Story.MapItemQuest(2798, "venomvaults", 1727, 5);
                }
            ),
            new(2799, "venomvaults", "Chaonslaught Caster", () => Story.KillQuest(2799, "venomvaults", "Chaonslaught Caster")),
            new(2800, "venomvaults", "Chaonslaught Warrior", () => Story.KillQuest(2800, "venomvaults", "Chaonslaught Warrior")),
            new(2801, "venomvaults", "Chaonslaught Caster", () => Story.KillQuest(2801, "venomvaults", "Chaonslaught Caster")),
            new(2802, "venomvaults", "*", () => Story.MapItemQuest(2802, "venomvaults", 1728, 3), isCombat: false),
            new(2803, "venomvaults", "Chaonslaught Caster", () => Story.KillQuest(2803, "venomvaults", "Chaonslaught Caster")),
            new(2804, "venomvaults", "Manticore", () => Story.KillQuest(2804, "venomvaults", "Manticore"), ClassType.Solo),
            new(
                2805,
                "stormtemple",
                "*",
                () =>
                {
                    core.EnsureAccept(2805);
                    core.GetMapItem(1729, 4, "stormtemple");
                    core.EnsureComplete(2805);
                },
                isCombat: false
            ),
            new(
                2806,
                "stormtemple",
                "*",
                () =>
                {
                    core.EnsureAccept(2806);
                    core.KillMonster("stormtemple", "r1", "Left", "*", "Lightning Boots", log: false);
                    core.EnsureComplete(2806);
                }
            ),
            new(2807, "stormtemple", "Chaonslaught Caster", () => Story.KillQuest(2807, "stormtemple", "Chaonslaught Caster")),
            new(2808, "stormtemple", "Chaonslaught Caster", () => Story.KillQuest(2808, "stormtemple", "Chaonslaught Caster")),
            new(2809, "stormtemple", "*", () => Story.MapItemQuest(2809, "stormtemple", 1730, 3), isCombat: false),
            new(2810, "stormtemple", "Chaonslaught Caster", () => Story.KillQuest(2810, "stormtemple", "Chaonslaught Caster")),
            new(2811, "stormtemple", "*", () => Story.MapItemQuest(2811, "stormtemple", 1731), isCombat: false),
            new(2812, "stormtemple", "Chaonslaught Cavalry", () => Story.KillQuest(2812, "stormtemple", "Chaonslaught Cavalry")),
            new(2813, "stormtemple", "*", () => Story.MapItemQuest(2813, "stormtemple", 1732), isCombat: false),
            new(
                2814,
                "stormtemple",
                "Chaos Lord Lionfang",
                () => Story.KillQuest(2814, "stormtemple", "Chaos Lord Lionfang"),
                ClassType.Solo
            ),
        };

        return RunCoordinatedStoryChain("STEP3A_LOC_LIONFANG", steps, isEnabled: () => !IsDone());
    }

    private bool Run13LoCXiang()
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => IsStoryQuestDone(3189);

        var pre3184Steps = new CoordinatedStoryStep[]
        {
            new(2909, "battleoff", "*", () => Story.MapItemQuest(2909, "battleoff", 1779), isCombat: false),
            new(2910, "battleoff", "*", () => Story.MapItemQuest(2910, "battleoff", 1780, 8), isCombat: false),
            new(2911, "battleoff", "Evil Moglin", () => Story.KillQuest(2911, "battleoff", "Evil Moglin")),
            new(2912, "battleoff", "Evil Moglin", () => Story.KillQuest(2912, "battleoff", "Evil Moglin")),
            new(2913, "brightfall", "Undead Minion", () => Story.KillQuest(2913, "brightfall", "Undead Minion")),
            new(2914, "brightfall", "Undead Mage", () => Story.KillQuest(2914, "brightfall", "Undead Mage")),
            new(2915, "brightfall", "*", () => Story.MapItemQuest(2915, "brightfall", 1781, 6), isCombat: false),
            new(2916, "brightfall", "*", () => Story.MapItemQuest(2916, "brightfall", 1782, 8), isCombat: false),
            new(2917, "brightfall", "Painadin Overlord", () => Story.KillQuest(2917, "brightfall", "Painadin Overlord"), ClassType.Solo),
            new(
                2918,
                "",
                "*",
                () =>
                {
                    core.Join("overworld");
                    Story.ChainQuest(2918);
                },
                isCombat: false
            ),
            new(2919, "overworld", "Undead Minion", () => Story.KillQuest(2919, "overworld", "Undead Minion")),
            new(2920, "overworld", "Undead Minion", () => Story.KillQuest(2920, "overworld", "Undead Minion")),
            new(2921, "overworld", "Undead Minion", () => Story.KillQuest(2921, "overworld", "Undead Minion")),
            new(2922, "overworld", "Undead Mage", () => Story.KillQuest(2922, "overworld", "Undead Mage")),
            new(2923, "overworld", "*", () => Story.MapItemQuest(2923, "overworld", 1800, 6), isCombat: false),
            new(2924, "overworld", "Undead Bruiser", () => Story.KillQuest(2924, "overworld", "Undead Bruiser")),
            new(2925, "overworld", "Undead Bruiser", () => Story.KillQuest(2925, "overworld", "Undead Bruiser")),
            new(2926, "overworld", "Undead Minion", () => Story.KillQuest(2926, "overworld", "Undead Minion")),
            new(2927, "overworld", "*", () => Story.MapItemQuest(2927, "overworld", 1801, 8), isCombat: false),
            new(2928, "overworld", "Undead Minion", () => Story.KillQuest(2928, "overworld", "Undead Minion")),
            new(2929, "overworld", "Undead Minion", () => Story.KillQuest(2929, "overworld", "Undead Minion")),
            new(2930, "overworld", "Undead Minion", () => Story.KillQuest(2930, "overworld", "Undead Minion")),
            new(2931, "overworld", "*", () => Story.MapItemQuest(2931, "overworld", 1802, 10), isCombat: false),
            new(2932, "overworld", "Undead Artix", () => Story.KillQuest(2932, "overworld", "Undead Artix"), ClassType.Solo),
            new(3166, "reddeath", "Fire Leech", () => Story.KillQuest(3166, "reddeath", "Fire Leech")),
            new(
                3167,
                "reddeath",
                "RedDeath Moglin",
                () =>
                {
                    core.EnsureAccept(3167);
                    core.GetMapItems(new[] { (2178, 1), (2179, 1) }, "reddeath");
                    core.HuntMonster("reddeath", "RedDeath Moglin", "Boneweed", 5, log: false);
                    core.EnsureComplete(3167);
                }
            ),
            new(3168, "reddeath", "*", () => Story.MapItemQuest(3168, "reddeath", 2180), isCombat: false),
            new(3169, "reddeath", "Fire Leech", () => Story.KillQuest(3169, "reddeath", "Fire Leech")),
            new(3170, "reddeath", "Grim Widow", () => Story.KillQuest(3170, "reddeath", "Grim Widow")),
            new(3171, "reddeath", "Swamp Wraith", () => Story.KillQuest(3171, "reddeath", "Swamp Wraith")),
            new(3172, "reddeath", "Swamp Wraith", () => Story.KillQuest(3172, "reddeath", "Swamp Wraith")),
            new(3183, "battleontown", "*", () => Story.MapItemQuest(3183, "battleontown", 2203), isCombat: false),
        };

        if (!RunCoordinatedStoryChain("STEP3A_LOC_XIANG", pre3184Steps, isEnabled: () => !IsDone()))
            return false;

        if (!IsDone())
            core.EnsureLoad(3184, 3185, 3186, 3187, 3188, 3189);

        // 3184-3186 are repeatable drop-reward quests (no story slot) feeding 3187 (Ward Off the Beast), which unlocks 3188
        bool Is3187Done() =>
            IsDone()
            || core.isCompletedBefore(3188, log: false)
            || Bot.Quests.IsUnlocked(3188);

        if (!Is3187Done())
        {
            core.AddDrop("Perfect Prism", "Unchaorrupted Sample", "Harpy Feather", "Shriekward Potion");
            UnbankIfOwned("Perfect Prism", "Unchaorrupted Sample", "Harpy Feather");
        }

        if (
            !RunCoordinatedCombatStep(
                "STEP3A_LOC_XIANG_3184",
                () => Is3187Done() || core.CheckInventory("Perfect Prism"),
                () => Is3187Done() || core.CheckInventory("Perfect Prism"),
                "Shard Spinner",
                ClassType.Farm,
                () =>
                {
                    core.AddDrop("Perfect Prism");
                    core.EnsureAccept(3187);
                    core.RegisterQuests(3184);
                    try
                    {
                        while (!Bot.ShouldExit && !core.CheckInventory("Perfect Prism"))
                        {
                            core.HuntMonster("earthstorm", "Shard Spinner", "Reflective Fragment", 5, log: false);
                            Bot.Wait.ForPickup("Perfect Prism");
                        }
                    }
                    finally
                    {
                        core.CancelRegisteredQuests();
                    }
                },
                softRetryLimit: 0,
                targetMap: "earthstorm"
            )
            || !RunCoordinatedCombatStep(
                "STEP3A_LOC_XIANG_3185",
                () => Is3187Done() || core.CheckInventory("Unchaorrupted Sample"),
                () => Is3187Done() || core.CheckInventory("Unchaorrupted Sample"),
                "Chaotic Horcboar",
                ClassType.Farm,
                () =>
                {
                    core.AddDrop("Unchaorrupted Sample");
                    core.EnsureAccept(3187);
                    core.RegisterQuests(3185);
                    try
                    {
                        while (!Bot.ShouldExit && !core.CheckInventory("Unchaorrupted Sample"))
                        {
                            core.HuntMonster("bloodtuskwar", "Chaotic Horcboar", "Vials of Blood", 5, log: false);
                            Bot.Wait.ForPickup("Unchaorrupted Sample");
                        }
                    }
                    finally
                    {
                        core.CancelRegisteredQuests();
                    }
                },
                softRetryLimit: 0,
                targetMap: "bloodtuskwar"
            )
            || !RunCoordinatedCombatStep(
                "STEP3A_LOC_XIANG_3186",
                () => Is3187Done() || core.CheckInventory("Harpy Feather"),
                () => Is3187Done() || core.CheckInventory("Harpy Feather"),
                "Chaos Tigriff",
                ClassType.Farm,
                () =>
                {
                    core.AddDrop("Harpy Feather");
                    core.EnsureAccept(3187);
                    core.RegisterQuests(3186);
                    try
                    {
                        while (!Bot.ShouldExit && !core.CheckInventory("Harpy Feather"))
                        {
                            core.HuntMonster("bloodtuskwar", "Chaos Tigriff", "Feathers", 5, log: false);
                            Bot.Wait.ForPickup("Harpy Feather");
                        }
                    }
                    finally
                    {
                        core.CancelRegisteredQuests();
                    }
                },
                softRetryLimit: 0,
                targetMap: "bloodtuskwar"
            )
            || !RunCoordinatedTurnInStep(
                "STEP3A_LOC_XIANG_3187",
                Is3187Done,
                Is3187Done,
                () =>
                {
                    core.AddDrop("Shriekward Potion");
                    core.EnsureAccept(3187);
                    core.Join("mirrorportal");
                    Bot.Wait.ForMapLoad("mirrorportal");
                    core.EnsureComplete(3187);
                    Bot.Wait.ForPickup("Shriekward Potion");
                    if (core.CheckInventory("Shriekward Potion"))
                        core.SellItem("Shriekward Potion", all: true);
                    core.Join("whitemap");
                    core.Join("mirrorportal");
                }
            )
        )
            return false;

        var harpySteps = new CoordinatedStoryStep[]
        {
            new(
                3188,
                "mirrorportal",
                "Chaos Harpy",
                () =>
                {
                    core.Join("whitemap");
                    core.Join("mirrorportal");
                    core.EnsureAccept(3188);
                    core.BuyItem("mirrorportal", 774, "Shriekward Potion", 99);
                    core.KillMonster("mirrorportal", "r3", "Left", "Chaos Harpy", "Chaos Harpy Defeated", log: false);
                    core.JumpWait();
                    core.EnsureComplete(3188);
                    if (core.CheckInventory("Shriekward Potion"))
                    {
                        core.JumpWait();
                        if (Bot.Inventory.IsEquipped(20771))
                        {
                            core.SendPackets($"%xt%zm%unequipItem%{Bot.Map.RoomID}%{20771}%");
                            core.Sleep();
                        }
                        core.SellItem("Shriekward Potion", all: true);
                    }
                },
                ClassType.Solo
            ),
        };

        if (!RunCoordinatedStoryChain("STEP3A_LOC_XIANG", harpySteps, isEnabled: () => !IsDone()))
            return false;

        // 3189: Chaos Lord Xiang (equip Healer / Dragon of Time across the whole army)
        if (
            !RunCooperativeObjective(
                "STEP3A_LOC_XIANG_3189",
                IsDone,
                () =>
                {
                    if (IsDone())
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    Adv.GearStore();
                    core.EnsureAccept(3189);
                    core.KillXiang("Chaos Lord Xiang Defeated", isTemp: true);
                    core.JumpWait();
                    core.EnsureComplete(3189);
                    Adv.GearStore(true);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    string healerClass =
                        HasClassInInventory("Dragon of Time") ? "Dragon of Time"
                        : HasClassInInventory("Healer (Rare)") ? "Healer (Rare)"
                        : "Healer";
                    if (HasClassInInventory(healerClass) && Bot.Player.CurrentClass?.Name != healerClass)
                    {
                        LeaveCombatRoomForEquipmentChange();
                        core.Equip(healerClass);
                    }

                    Army.CoordinateFollowAndCombat(
                        targetPlayerName,
                        "Chaos Lord Xiang",
                        targetMap: "mirrorportal"
                    );
                }
            )
        )
            return false;

        _syncedClassType = ClassType.None;
        SetClass(rankUpIfNeeded: false);
        return !Bot.ShouldExit;
    }

    private bool Run13LoCAlteon()
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => IsStoryQuestDone(3160);

        var steps = new CoordinatedStoryStep[]
        {
            new(3077, "archives", "Chaos Bandit", () => Story.KillQuest(3077, "archives", "Chaos Bandit")),
            new(3078, "archives", "Camouflaged Sp-eye", () => Story.KillQuest(3078, "archives", "Camouflaged Sp-eye")),
            new(
                3079,
                "archives",
                "*",
                () =>
                {
                    core.EnsureAccept(3079);
                    core.HuntMonster("archives", "Chaos Bandit", "Clump of Tentacles", 3, log: false);
                    core.HuntMonster("archives", "Camouflaged Sp-eye", "Chaorrupted Humor", 3, log: false);
                    core.EnsureComplete(3079);
                }
            ),
            new(
                3080,
                "archives",
                "Chaos Bandit",
                () =>
                {
                    core.EnsureAccept(3080);
                    core.GetMapItem(1937, 1, "archives");
                    core.HuntMonster("archives", "Chaos Bandit", "Reeking Clue", 6, log: false);
                    core.EnsureComplete(3080);
                }
            ),
            new(3081, "archives", "Chaos Rat", () => Story.KillQuest(3081, "archives", "Chaos Rat")),
            new(3082, "archives", "Chaos Spider", () => Story.KillQuest(3082, "archives", "Chaos Spider")),
            new(
                3083,
                "archives",
                "*",
                () =>
                {
                    core.EnsureAccept(3083);
                    core.HuntMonster("archives", "Chaos Rat", "Intact Rat Brain", 5, log: false);
                    core.HuntMonster("archives", "Chaos Spider", "Vial of Ichor", 5, log: false);
                    core.EnsureComplete(3083);
                }
            ),
            new(3084, "archives", "Sludgelord", () => Story.KillQuest(3084, "archives", "Sludgelord"), ClassType.Solo),
            new(3094, "armory", "Chaorrupted Prisoner", () => Story.KillQuest(3094, "armory", "Chaorrupted Prisoner")),
            new(
                3095,
                "armory",
                "Chaorrupted Prisoner",
                () =>
                {
                    core.EnsureAccept(3095);
                    core.GetMapItem(1956, 4, "armory");
                    core.HuntMonster("armory", "Chaorrupted Prisoner", "Weapon Recovered", 4, log: false);
                    core.EnsureComplete(3095);
                }
            ),
            new(3096, "armory", "Chaos Drifter", () => Story.KillQuest(3096, "armory", "Chaos Drifter")),
            new(3089, "armory", "Chaorrupted Prisoner", () => Story.KillQuest(3089, "armory", "Chaorrupted Prisoner")),
            new(3090, "armory", "Chaos Mage", () => Story.KillQuest(3090, "armory", "Chaos Mage")),
            new(3091, "armory", "Chaos Mage", () => Story.KillQuest(3091, "armory", "Chaos Mage")),
            new(3092, "armory", "*", () => Story.MapItemQuest(3092, "armory", 1957), isCombat: false),
            new(3093, "armory", "Chaos General", () => Story.KillQuest(3093, "armory", "Chaos General"), ClassType.Solo),
            new(3120, "ceremony", "Chaos Invader", () => Story.KillQuest(3120, "ceremony", "Chaos Invader")),
            new(
                3121,
                "swordhaven",
                "*",
                () =>
                {
                    core.EnsureAccept(3121);
                    core.GetMapItem(2108, 1, "yulgar");
                    core.GetMapItem(2109, 1, "yulgar");
                    core.GetMapItem(2110, 1, "yulgar");
                    core.GetMapItem(2111, 1, "archives");
                    core.GetMapItem(2112, 1, "swordhaven");
                    core.GetMapItem(2113, 1, "swordhaven");
                    core.GetMapItem(2114, 1, "swordhaven");
                    core.GetMapItem(2115, 1, "swordhaven");
                    core.EnsureComplete(3121);
                },
                isCombat: false
            ),
            new(3122, "swordhaven", "*", () => Story.MapItemQuest(3122, "swordhaven", 2116, 8), isCombat: false),
            new(3123, "mafic", "Living Fire", () => Story.KillQuest(3123, "mafic", "Living Fire")),
            new(3124, "ceremony", "Chaos Invader", () => Story.KillQuest(3124, "ceremony", "Chaos Invader")),
            new(3125, "ceremony", "*", () => Story.MapItemQuest(3125, "ceremony", 2118, 6), isCombat: false),
            new(
                3126,
                "ceremony",
                "Chaos Invader",
                () =>
                {
                    core.EnsureAccept(3126);
                    core.GetMapItem(2119, 1, "ceremony");
                    core.HuntMonster("ceremony", "Chaos Invader", "Invaders Defeated", 8, log: false);
                    core.EnsureComplete(3126);
                }
            ),
            new(3127, "ceremony", "Chaos Justicar", () => Story.KillQuest(3127, "ceremony", "Chaos Justicar"), ClassType.Solo),
            new(3133, "chaosaltar", "*", () => Story.MapItemQuest(3133, "chaosaltar", 2127, 12), isCombat: false),
            new(3134, "chaosaltar", "Princess Thrall", () => Story.KillQuest(3134, "chaosaltar", "Princess Thrall"), ClassType.Solo),
            new(3158, "castleroof", "Chaos Dragon", () => Story.KillQuest(3158, "castleroof", "Chaos Dragon"), ClassType.Solo),
            new(3159, "swordhavenfalls", "*", () => Story.MapItemQuest(3159, "swordhavenfalls", 2158), isCombat: false),
            new(
                3160,
                "swordhavenfalls",
                "Chaos Lord Alteon",
                () => Story.KillQuest(3160, "swordhavenfalls", "Chaos Lord Alteon"),
                ClassType.Solo
            ),
        };

        return RunCoordinatedStoryChain("STEP3A_LOC_ALTEON", steps, isEnabled: () => !IsDone());
    }

    private bool Run13LoCHero()
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() => IsStoryQuestDone(3799) && IsStoryQuestDone(3881);

        void ResetShadowAttack()
        {
            core.JumpWait();
            Bot.Sleep(2500);
            core.Join("whitemap-100000");
            Bot.Sleep(2500);
            core.Join("shadowattack");
            Bot.Wait.ForMapLoad("shadowattack");
            Bot.Sleep(2500);
        }

        var steps = new CoordinatedStoryStep[]
        {
            new(3578, "", "*", () => Story.ChainQuest(3578), isCombat: false),
            new(3579, "", "*", () => Story.ChainQuest(3579), isCombat: false),
            new(3580, "", "*", () => Story.ChainQuest(3580), isCombat: false),
            new(3581, "", "*", () => Story.ChainQuest(3581), isCombat: false),
            new(3582, "", "*", () => Story.ChainQuest(3582), isCombat: false),
            new(3583, "", "*", () => Story.ChainQuest(3583), isCombat: false),
            new(3584, "", "*", () => Story.ChainQuest(3584), isCombat: false),
            new(3585, "", "*", () => Story.ChainQuest(3585), isCombat: false),
            new(3586, "", "*", () => Story.ChainQuest(3586), isCombat: false),
            new(3587, "", "*", () => Story.ChainQuest(3587), isCombat: false),
            new(3588, "", "*", () => Story.ChainQuest(3588), isCombat: false),
            new(3589, "", "*", () => Story.ChainQuest(3589), isCombat: false),
            new(3590, "", "*", () => Story.ChainQuest(3590), isCombat: false),
            new(3591, "", "*", () => Story.ChainQuest(3591), isCombat: false),
            new(3764, "", "*", () => Story.ChainQuest(3764), isCombat: false),
            new(3765, "mountdoomskull", "*", () => Story.MapItemQuest(3765, "mountdoomskull", 2726), isCombat: false),
            new(3766, "", "*", () => Story.ChainQuest(3766), isCombat: false),
            new(3779, "", "*", () => Story.ChainQuest(3779), isCombat: false),
            new(3781, "newfinale", "Alliance Virago", () => Story.KillQuest(3781, "newfinale", "Alliance Virago")),
            new(3788, "newfinale", "Chaos Challenger", () => Story.KillQuest(3788, "newfinale", "Chaos Challenger"), ClassType.Solo),
            new(3783, "newfinale", "Alliance Virago", () => Story.KillQuest(3783, "newfinale", "Alliance Virago")),
            new(
                3789,
                "newfinale",
                "Chaorrupted Lycan Hunter",
                () =>
                {
                    core.EnsureAccept(3789);
                    core.HuntMonster("newfinale", "Chaorrupted Lycan Hunter", "Chaorrupted Lycan Hunter Defeated", log: false);
                    core.EnsureComplete(3789);
                },
                ClassType.Solo
            ),
            new(3785, "newfinale", "Alliance Virago", () => Story.KillQuest(3785, "newfinale", "Alliance Virago")),
            new(3790, "newfinale", "Memory of Vampires", () => Story.KillQuest(3790, "newfinale", "Memory of Vampires"), ClassType.Solo),
            new(3787, "newfinale", "Alliance Virago", () => Story.KillQuest(3787, "newfinale", "Alliance Virago")),
            new(3608, "", "*", () => Story.ChainQuest(3608), isCombat: false),
            new(3618, "", "*", () => Story.ChainQuest(3618), isCombat: false),
            new(3609, "", "*", () => Story.ChainQuest(3609), isCombat: false),
            new(3610, "", "*", () => Story.ChainQuest(3610), isCombat: false),
            new(3611, "", "*", () => Story.ChainQuest(3611), isCombat: false),
            new(3612, "", "*", () => Story.ChainQuest(3612), isCombat: false),
            new(3613, "", "*", () => Story.ChainQuest(3613), isCombat: false),
            new(3614, "", "*", () => Story.ChainQuest(3614), isCombat: false),
            new(3615, "", "*", () => Story.ChainQuest(3615), isCombat: false),
            new(3616, "", "*", () => Story.ChainQuest(3616), isCombat: false),
            new(3617, "", "*", () => Story.ChainQuest(3617), isCombat: false),
            new(3619, "", "*", () => Story.ChainQuest(3619), isCombat: false),
            new(3791, "", "*", () => Story.ChainQuest(3791), isCombat: false),
            new(3792, "", "*", () => Story.ChainQuest(3792), isCombat: false),
            new(
                3794,
                "newfinale",
                "Alliance Soldier",
                () =>
                {
                    Story.KillQuest(3794, "newfinale", "Alliance Soldier");
                    core.Join("newfinale", "NPC2", "Left");
                    core.SendPackets("%xt%zm%setAchievement%15075%ia1%20%1%");
                }
            ),
            new(3795, "drakathfight", "*", () => Story.MapItemQuest(3795, "drakathfight", 2894), isCombat: false),
            new(3620, "shadowrise", "Darkness Elemental", () => Story.KillQuest(3620, "shadowrise", "Darkness Elemental")),
            new(3796, "shadowrise", "*", () => Story.MapItemQuest(3796, "shadowrise", 2895), isCombat: false),
            new(3797, "", "*", () => Story.ChainQuest(3797), isCombat: false),
            new(
                3798,
                "shadowattack",
                "*",
                () =>
                {
                    ResetShadowAttack();
                    core.EnsureAccept(3798);
                    core.GetMapItem(2896, 1, "shadowattack");
                    Bot.Wait.ForTrue(() => Bot.TempInv.Contains(25903) || Bot.TempInv.Contains("Hunt for Death"), 20);
                    core.EnsureComplete(3798);
                    Bot.Wait.ForQuestComplete(3798);
                },
                isCombat: false
            ),
            new(
                3799,
                "shadowattack",
                "Death",
                () =>
                {
                    ResetShadowAttack();
                    core.EnsureAccept(3799);
                    core.HuntMonster("shadowattack", "Death", "You Beat Death?!", log: false);
                    core.JumpWait();
                    core.EnsureComplete(3799);
                },
                ClassType.Solo
            ),
            new(
                3876,
                "finalbattle",
                "*",
                () =>
                {
                    core.EnsureAccept(3875);
                    core.Join("confrontation");
                    Bot.Wait.ForMapLoad("confrontation");
                    core.EnsureComplete(3875);

                    core.EnsureAccept(3876);
                    core.KillMonster("finalbattle", "r1", "Left", 1, 26875, log: false);
                    core.EnsureComplete(3876);
                },
                ClassType.Solo,
                unlockQuestId: 3875 // 3876 needs slot 182 = 1, set by 3875
            ),
            new(
                3877,
                "finalbattle",
                "*",
                () =>
                {
                    core.EnsureAccept(3877);
                    core.KillMonster("finalbattle", "r4", "Left", 14, 26876, log: false);
                    core.EnsureComplete(3877);
                },
                ClassType.Solo
            ),
            new(
                3878,
                "finalbattle",
                "*",
                () =>
                {
                    core.EnsureAccept(3878);
                    core.KillMonster("finalbattle", "r9", "Left", 23, 26877, log: false);
                    core.JumpWait();
                    core.EnsureComplete(3878);
                    core.Join("whitemap");
                },
                ClassType.Solo
            ),
            new(
                3879,
                "chaosrealm",
                "Alteon",
                () =>
                {
                    core.EnsureAccept(3879);
                    core.Join("chaosrealm");
                    core.KillMonster("chaosrealm", "r24", "Left", "Alteon", "Chaos Lord Alteon Defeated", log: false);
                    core.JumpWait();
                    core.EnsureComplete(3879);
                    core.Join("whitemap");
                },
                ClassType.Solo
            ),
            new(
                3880,
                "chaoslord",
                "*",
                () =>
                {
                    core.EnsureAccept(3880);
                    core.Join("chaoslord");
                    if (Bot.Player.Cell != "r2")
                        core.Jump("r2", "Left");
                    while (!Bot.ShouldExit && !Bot.TempInv.Contains("13th Lord of Chaos Defeated"))
                    {
                        Bot.Combat.Attack("*");
                        core.Sleep();
                    }
                    core.JumpWait();
                    core.EnsureComplete(3880);
                    core.Join("whitemap");
                },
                ClassType.Solo
            ),
            new(
                3881,
                "finalshowdown",
                "*",
                () =>
                {
                    core.EnsureAccept(3881);
                    core.Join("finalshowdown");
                    if (Bot.Player.Cell != "r2")
                        core.Jump("r2", "Left");
                    while (!Bot.ShouldExit && !Bot.TempInv.Contains(26881))
                    {
                        Bot.Combat.Attack("*");
                        core.Sleep();
                    }
                    core.JumpWait();
                    core.EnsureComplete(3881);
                    core.Join("whitemap");
                },
                ClassType.Solo
            ),
        };

        return RunCoordinatedStoryChain("STEP3A_LOC_HERO", steps, isEnabled: () => !IsDone());
    }

    private bool RunStep3AAdditionalClasses()
    {
        CoreBots core = CoreBots.Instance;

        // 1. Shaman (Arcangrove Rank 10 + Shop 214, ItemID 5765, shopItemID 4799)
        if (!RunStep3AShaman(core))
            return false;

        // 2. Northlands Monk (Seasonal /frozensoul drop from Frozensoul Queen)
        if (!RunStep3ANorthlandsMonk(core))
            return false;

        // 3. Frost SpiritReaver (permanent; official FrostSpiritReaver.cs). Its Frost Sigil is bought with
        // Cryomancer, so only accounts that own Cryomancer (or the Sigil) farm it; the rest help.
        if (!RunStep3AFrostSpiritReaver(core))
            return false;
        return !Bot.ShouldExit;
    }

    private bool RunStep3AShaman(CoreBots core)
    {
        bool HasShaman() => HasClassInInventory("Shaman");
        bool HasRank10Shaman() => HasRank10Class("Shaman");

        if (
            !RunCooperativeObjective(
                "STEP3A_SHAMAN_ARCANGROVE_REP_10",
                () => HasShaman() || Farm.FactionRank("Arcangrove") >= 10,
                () =>
                {
                    if (HasShaman() || Farm.FactionRank("Arcangrove") >= 10)
                        return;
                    SetClass(ClassType.Farm);
                    Farm.ArcangroveREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", targetMap: "arcangrove");
                }
            )
        )
            return false;

        if (
            !RunCoordinatedTurnInStep(
                "STEP3A_SHAMAN_BUY",
                HasShaman,
                HasShaman,
                () =>
                {
                    if (HasShaman())
                        return;
                    Adv.BuyItem("arcangrove", 214, 5765, shopItemID: 4799);
                }
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "STEP3A_SHAMAN_RANK_10",
                HasRank10Shaman,
                () =>
                {
                    if (HasRank10Shaman())
                        return;
                    core.Unbank("Shaman");
                    RankUpClassForArmy("Shaman");
                    EnhanceClassForArmyRespectingGearPolicy("Shaman", allowFullGearEnhance: false);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunStep3ANorthlandsMonk(CoreBots core)
    {
        bool HasNorthlandsMonk() => HasClassInInventory("Northlands Monk");
        bool HasRank10NorthlandsMonk() => HasRank10Class("Northlands Monk");
        bool frozensoulActive = core.isSeasonalMapActive("frozensoul");
        bool CanFarmNorthlandsMonk() => HasNorthlandsMonk() || frozensoulActive;

        // Army-wide decision (a per-account flag here put accounts on different barriers).
        if (!Army.AllPlayersSatisfy("STEP3A_NORTHLANDS_MONK_NONE", () => !CanFarmNorthlandsMonk()))
        {
            if (
                !RunCoordinatedHuntStep(
                    "STEP3A_NORTHLANDS_MONK_GET",
                    0,
                    "frozensoul",
                    "Frozensoul Queen",
                    "Northlands Monk",
                    1,
                    isTemp: false,
                    role: ClassType.Solo,
                    softRetryLimit: 0,
                    isEnabled: () => !HasNorthlandsMonk() && frozensoulActive
                )
            )
                return false;

            if (
                !RunCooperativeObjective(
                    "STEP3A_NORTHLANDS_MONK_RANK_10",
                    () => !HasNorthlandsMonk() || HasRank10NorthlandsMonk(),
                    () =>
                    {
                        if (!HasNorthlandsMonk() || HasRank10NorthlandsMonk())
                            return;
                        RankUpClassForArmy("Northlands Monk");
                        EnhanceClassForArmyRespectingGearPolicy("Northlands Monk", allowFullGearEnhance: false);
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        HelpRankUpClass(targetPlayerName);
                    }
                )
            )
                return false;
        }
        else
        {
            core.Logger("Step 3A: Skipping Northlands Monk (/frozensoul is currently out of season).");
        }

        return true;
    }

    private bool RunStep3AFrostSpiritReaver(CoreBots core)
    {
        // By class ID: "Frost SpiritReaver" is also the name of a cosmetic armor (58168, itemGroup "co").
        // core.CheckInventory("Frost SpiritReaver") matched that cosmetic (Inventory or Bank), so accounts
        // without the class skipped FSR_GET and then spun FSR_RANK_10 forever ("not in inventory").
        const int FSRClassId = 59178;
        bool HasFSR() => HasClassInInventory(FSRClassId);
        bool HasRank10FSR() => HasRank10Class("Frost SpiritReaver");
        bool HasFrostSigilSource() =>
            core.CheckInventory(25464, 1, toInv: false)
            || core.CheckInventory(new[] { 27437, 27525 }, 1, any: true, toInv: false);
        bool CanFarmFSR() => HasFSR() || HasFrostSigilSource();

        if (!Army.AllPlayersSatisfy("STEP3A_FSR_NONE", () => !CanFarmFSR()))
        {
            if (!RunStep3AFSRChain(core, HasFSR, HasFrostSigilSource))
                return false;

            if (
                !RunCooperativeObjective(
                    "STEP3A_FSR_RANK_10",
                    () => !HasFSR() || HasRank10FSR(),
                    () =>
                    {
                        if (!HasFSR() || HasRank10FSR())
                            return;
                        RankUpClassForArmy("Frost SpiritReaver");
                        EnhanceClassForArmyRespectingGearPolicy(
                            "Frost SpiritReaver",
                            allowFullGearEnhance: false
                        );
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        HelpRankUpClass(targetPlayerName);
                    }
                )
            )
                return false;
        }
        else
        {
            core.Logger("Step 3A: Skipping Frost SpiritReaver (no account owns Cryomancer yet).");
        }

        _syncedClassType = ClassType.None;
        SetClass(rankUpIfNeeded: false);

        return true;
    }

    // FrostSpiritReaver.GetFSR split into Army steps (user, 2026-12-01). QuestData.json: every requirement of
    // Cold Hearted (7920), Cold Blooded (7921) and Ice See You (7922) is permanent and stacks to the full total,
    // so each item is pre-stocked for all remaining turn-ins and the quests are turned in as a batch.
    // Bosses are fought together with the Boss composition (official uses Solo, and Dodge for the Lich Lord).
    private bool RunStep3AFSRChain(CoreBots core, Func<bool> HasFSR, Func<bool> HasFrostSigilSource)
    {
        const int ColdHearted = 7920, ColdBlooded = 7921, IceSeeYou = 7922;
        const int IceNinthId = 59215, AttunementId = 59216;

        bool NeedsFSR() => !HasFSR() && HasFrostSigilSource();
        int NinthLeft() => NeedsFSR() ? Math.Max(0, 9 - GetInventoryAndBankQuantity(IceNinthId)) : 0;
        int AttunementLeft() => NeedsFSR() ? Math.Max(0, 15 - GetInventoryAndBankQuantity(AttunementId)) : 0;
        bool NeedsNinth() => NinthLeft() > 0;
        bool NeedsAttunement() => AttunementLeft() > 0;
        bool HasScythe() => core.CheckInventory("Fallen Scythe of Vengeance", toInv: false);
        bool HasEnvoy() => !NeedsFSR() || core.CheckInventory("Envoy of Kyanos", toInv: false);
        bool HasFavored() => HasEnvoy() || core.CheckInventory("Favored of Kyanos", toInv: false);
        // Official Tokens() targets: 25/15/10/5 to buy Favored, then 50/30/20/10 to buy Envoy.
        int TokenNeed(int favored, int envoy) => HasEnvoy() ? 0 : HasFavored() ? envoy : favored + envoy;
        bool HasTokens(string token, int favored, int envoy) =>
            TokenNeed(favored, envoy) == 0 || core.CheckInventory(token, TokenNeed(favored, envoy), toInv: false);

        bool Hunt(string step, int questId, string map, string monster, string item, int quant, Func<bool> needed,
            string? cell = null, string? pad = null) =>
            RunCoordinatedHuntStep($"STEP3A_FSR_{step}", questId, map, monster, item, quant, isTemp: false,
                role: ClassType.Boss, cell: cell, pad: pad, acceptQuest: questId > 0, isEnabled: needed);

        if (Army.AllPlayersSatisfy("STEP3A_FSR_ALL_DONE", () => !NeedsFSR()))
            return !Bot.ShouldExit;

        // GetFSR starts with Glacera.DoAll; Step 2C's Glacera covers everything except these two stories
        // (see RunCoordinatedGlaceraForGB). Northstar ends on Karok The Fallen; Ice Dungeon's The Final
        // Trial (7837) opens Abel's merge shop (wiki) and 7835-7837 open the Icy Token quests.
        CoordinatedStoryStep[] northstarSteps =
        {
            StoryHunt(3958, "northstar", ClassType.Farm, null,
                ("Monstrous Refugee", "Monstrous Refugee defeated", 3), ("Frost Invader", "Frost Invader defeated", 5)),
            StoryHunt(3959, "northstar", ClassType.Farm, null, ("Frost Fangbeast", "FrostSpawn defeated", 7)),
            StoryKill(3960, "northstar", "Frost Reaper"),
            StoryHunt(3961, "northstar", ClassType.Farm, new[] { (3060, 5), (3061, 7), (3073, 5) },
                ("Frost Reaper", "Lodestone Piece", 10)),
            StoryMapItem(3972, "northstar", 3063, 10),
            StoryHunt(3973, "northstar", ClassType.Farm, null, ("Frost Fangbeast", "Frozen Dinners", 10)),
            StoryHunt(3974, "northstar", ClassType.Farm, null,
                ("Frost Fangbeast", "FrostSpawn Spine", 10), ("Frost Fangbeast", "FrostSpawn Scale", 10)),
            StoryKill(3970, "northstar", "The Queen's Gift", ClassType.Boss),
            StoryKill(3971, "northstar", "Karok The Fallen", ClassType.Boss),
        };
        CoordinatedStoryStep[] iceDungeonSteps =
        {
            StoryHunt(7832, "icedungeon", ClassType.Farm, null,
                ("Ice Symbiote", "Ice Symbiote Shattered", 5), ("Frosted Banshee", "Frosted Banshee Cloth Scrap", 5),
                ("Frozen Undead", "Frozen Undead Laid to Rest", 5)),
            StoryHunt(7833, "icedungeon", ClassType.Farm, null,
                ("Spirit of Ice", "Spirit of Ice Captured", 5), ("Ice Crystal", "Ice Crystal Collected", 5),
                ("Frigid Spirit", "Frigid Spirit Banished", 3)),
            // Item names exactly as the official script ("Crystalized" with one l).
            StoryHunt(7834, "icedungeon", ClassType.Farm, null,
                ("Living Ice", "Living Ice Shattered", 5), ("Crystallized Elemental", "Crystalized Elemental Defeated", 5),
                ("Frozen Demon", "Frozen Demon Banished", 3)),
            StoryKill(7835, "icedungeon", "Image of Glace", ClassType.Boss),
            StoryKill(7836, "icedungeon", "Abel", ClassType.Boss),
            StoryKill(7837, "icedungeon", "Shade of Kyanos", ClassType.Boss),
        };

        return RunCoordinatedStoryChain("STEP3A_FSR_NORTHSTAR", northstarSteps, isEnabled: NeedsFSR)
            && RunCoordinatedStoryChain("STEP3A_FSR_ICEDUNGEON", iceDungeonSteps, isEnabled: NeedsFSR)
            && RunSoloOkStep("STEP3A_FSR_FROST_SIGIL",
                () => !NeedsFSR() || core.CheckInventory(25464, 1, toInv: false),
                () =>
                {
                    bool memberCryo = core.CheckInventory(27437, 1, toInv: false);
                    core.Unbank(memberCryo ? 27437 : 27525);
                    core.BuyItem("icedungeon", memberCryo ? 2294 : 2295, 25464, shopItemID: memberCryo ? 48001 : 48002);
                })
            // Fallen Scythe of Vengeance: required in inventory for Cold Hearted.
            && RunSoloOkStep("STEP3A_FSR_FLAMES_OF_COURAGE",
                () => !NeedsNinth() || HasScythe() || core.CheckInventory("Flame of Courage", 25, toInv: false),
                () =>
                {
                    SetClass(ClassType.Farm);
                    core.RegisterQuests(3955);
                    while (!Bot.ShouldExit && !core.CheckInventory("Flame of Courage", 25))
                    {
                        core.AddDrop("Flame of Courage");
                        core.HuntMonster("frozenruins", "Frost Invader", "Spark of Courage", log: false);
                        Bot.Wait.ForPickup("Flame of Courage");
                    }
                    core.CancelRegisteredQuests();
                    core.ToBank("Frozen Tower Merge Token");
                })
            && Hunt("KAROK_GEM", 0, "northstar", "Karok The Fallen", "Karok's Glaceran Gem", 1,
                () => NeedsNinth() && !HasScythe())
            && RunSoloOkStep("STEP3A_FSR_SCYTHE_BUY",
                () => !NeedsNinth() || HasScythe(),
                () =>
                {
                    Adv.BuyItem("Glacera", 1055, "Scythe of Vengeance");
                    Adv.BuyItem("Glacera", 1055, "Cold Scythe of Vengeance");
                    Adv.BuyItem("Glacera", 1055, "Frigid Scythe of Vengeance");
                    Adv.BuyItem("Glacera", 1055, "Fallen Scythe of Vengeance");
                })
            // Envoy of Kyanos: required in inventory for Ice See You.
            && Hunt("WARRIOR_OF_KYANOS", 0, "icedungeon", "Shade of Kyanos", "Warrior of Kyanos", 1, () => !HasFavored())
            && RunSoloOkStep("STEP3A_FSR_ICY_TOKENS",
                () => HasTokens("Icy Token I", 25, 50) && HasTokens("Icy Token II", 15, 30)
                    && HasTokens("Icy Token III", 10, 20),
                () =>
                {
                    SetClass(ClassType.Farm);
                    FarmIcyToken(core, "Icy Token I", TokenNeed(25, 50), new[] { 7840, 7838 },
                        ("Frosted Banshee", "Frosted Banshee Defeated", 10), ("Frozen Undead", "Frozen Undead Defeated", 10),
                        ("Ice Symbiote", "Ice Symbiote Defeated", 10));
                    FarmIcyToken(core, "Icy Token II", TokenNeed(15, 30), new[] { 7839 },
                        ("Spirit of Ice", "Spirit of Ice Defeated", 10), ("Ice Crystal", "Ice Crystal Defeated", 10),
                        ("Frigid Spirit", "Frigid Spirit Defeated", 10));
                    FarmIcyToken(core, "Icy Token III", TokenNeed(10, 20), new[] { 7840 },
                        ("Living Ice", "Living Ice Defeated", 5),
                        ("Crystallized Elemental", "Crystallized Elemental Defeated", 5),
                        ("Frozen Demon", "Frozen Demon Defeated", 5));
                })
            // Icing on the Cake (7841): Image of Glace, Abel and Shade of Kyanos, one Icy Token IV per round.
            && RunCoordinatedCombatStep("STEP3A_FSR_ICY_TOKEN_IV",
                () => HasTokens("Icy Token IV", 5, 10),
                () => HasTokens("Icy Token IV", 5, 10),
                "*",
                ClassType.Boss,
                () => FarmIcyToken(core, "Icy Token IV", TokenNeed(5, 10), new[] { 7841 },
                    ("Image of Glace", "Glace's Approval", 1), ("Abel", "Abel's Approval", 1),
                    ("Shade of Kyanos", "Kyanos' Approval", 1)),
                targetMap: "icedungeon")
            && RunSoloOkStep("STEP3A_FSR_KYANOS_BUY",
                HasEnvoy,
                () =>
                {
                    if (!HasFavored())
                        Adv.BuyItem("icedungeon", 1948, "Favored of Kyanos");
                    Adv.BuyItem("icedungeon", 1948, "Envoy of Kyanos");
                })
            // Cold Hearted x9: Northern Crown x1, Ice Needle x30, Ice Diamond x3 each (official farmed 100 diamonds).
            && Hunt("NORTHERN_CROWN", ColdHearted, "snowmore", "Jon S'NOOOOOOO", "Northern Crown", NinthLeft(), NeedsNinth)
            && RunSoloOkStep("STEP3A_FSR_ICE_NEEDLE",
                () => !NeedsNinth() || core.CheckInventory("Ice Needle", 30 * NinthLeft(), toInv: false),
                () =>
                {
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(ColdHearted);
                    core.HuntMonster("icestormarena", "Arctic Wolf", "Ice Needle", 30 * NinthLeft(), isTemp: false, log: false);
                })
            && RunSoloOkStep("STEP3A_FSR_ICE_DIAMOND",
                () => !NeedsNinth() || core.CheckInventory("Ice Diamond", 3 * NinthLeft(), toInv: false),
                () =>
                {
                    SetClass(ClassType.Farm);
                    core.AddDrop("Ice Diamond");
                    while (!Bot.ShouldExit && !core.CheckInventory("Ice Diamond", 3 * NinthLeft()))
                    {
                        core.EnsureAccept(7279);
                        core.KillMonster("kingcoal", "r1", "Left", "*", "Frozen Coal", 10, log: false);
                        core.EnsureComplete(7279);
                        Bot.Wait.ForPickup("Ice Diamond");
                    }
                })
            && RunFSRBatchTurnIn(core, "STEP3A_FSR_ICE_NINTH_TURNIN", ColdHearted, "Ice-Ninth", NinthLeft,
                "Frost SpiritReaver's Locks", "Frost SpiritReaver's Hair", "Frost SpiritReaver's Cloak")
            // Cold Blooded x15: needs Glacera rank 10 and FrostSlayer to accept.
            && RunSoloOkStep("STEP3A_FSR_GLACERA_REP",
                () => !NeedsAttunement() || Farm.FactionRank("Glacera") >= 10,
                () =>
                {
                    SetClass(ClassType.Farm);
                    Farm.GlaceraREP();
                })
            && Hunt("FROSTSLAYER", 0, "iceplane", "Enfield", "FrostSlayer", 1, NeedsAttunement)
            // Legion Lich Lord (lv 85, 848k HP): Army composition, never the official dodge class.
            && Hunt("NECROTIC_ORB", ColdBlooded, "frozenlair", "Legion Lich Lord", "Necrotic Orb", 2 * AttunementLeft(),
                NeedsAttunement, "r3", "Left")
            && Hunt("GLACIAL_CRYSTAL", ColdBlooded, "cryowar", "Super-Charged Karok", "Glacial Crystal",
                100 * AttunementLeft(), NeedsAttunement)
            // Frozen Legionnaire mobs; the Lich Lord fight above already drops some Spikes/Splinters.
            && RunSoloOkStep("STEP3A_FSR_SPIKES_SPLINTERS",
                () => !NeedsAttunement()
                    || (core.CheckInventory("Ice Spike", 20 * AttunementLeft(), toInv: false)
                        && core.CheckInventory("Ice Splinter", 20 * AttunementLeft(), toInv: false)),
                () =>
                {
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(ColdBlooded);
                    core.HuntMonster("frozenlair", "Frozen Legionnaire", "Ice Spike", 20 * AttunementLeft(), isTemp: false, log: false);
                    core.HuntMonster("frozenlair", "Frozen Legionnaire", "Ice Splinter", 20 * AttunementLeft(), isTemp: false, log: false);
                })
            // Rewards: the cosmetic armor shares the class name, so only the Blade is banked by name.
            && RunFSRBatchTurnIn(core, "STEP3A_FSR_ATTUNEMENT_TURNIN", ColdBlooded, "Glaceran Attunement", AttunementLeft,
                "Frost SpiritReaver's Blade")
            && RunCoordinatedTurnInStep("STEP3A_FSR_TURNIN",
                () => !NeedsFSR(),
                () => !NeedsFSR(),
                () =>
                {
                    UnbankIfOwned("Ice-Ninth", "Glaceran Attunement", "Envoy of Kyanos");
                    core.AddDrop("Frost SpiritReaver");
                    core.EnsureAccept(IceSeeYou);
                    core.EnsureComplete(IceSeeYou);
                    Bot.Wait.ForPickup("Frost SpiritReaver");
                });
    }

    // Turns in a repeatable FSR quest until its reward stack is full; materials were pre-stocked by the steps before.
    private bool RunFSRBatchTurnIn(CoreBots core, string objectiveName, int questId, string reward, Func<int> left,
        params string[] bankAfter) =>
        RunCoordinatedTurnInStep(objectiveName,
            () => left() == 0,
            () => left() == 0,
            () =>
            {
                Quest? data = TryLoadQuest(questId);
                if (data?.Requirements != null)
                    UnbankIfOwned(data.Requirements.Select(r => r.Name).ToArray());
                UnbankIfOwned(reward);
                core.AddDrop(reward);
                int guard = left() + 2;
                while (!Bot.ShouldExit && left() > 0 && guard-- > 0)
                {
                    core.EnsureAccept(questId);
                    core.EnsureComplete(questId);
                    Bot.Wait.ForPickup(reward);
                }
                BankIfPresent(bankAfter);
            });

    // Same loops as FrostSpiritReaver.Tokens, one tier at a time (Tokens() farms every tier it is not given 0 for).
    private static void FarmIcyToken(CoreBots core, string token, int quant, int[] quests,
        params (string monster, string item, int quant)[] hunts)
    {
        if (quant <= 0 || core.CheckInventory(token, quant))
            return;

        core.AddDrop(token);
        core.FarmingLogger(token, quant);
        core.RegisterQuests(quests);
        while (!Bot.ShouldExit && !core.CheckInventory(token, quant))
        {
            foreach ((string monster, string item, int huntQuant) in hunts)
                core.HuntMonster("icedungeon", monster, item, huntQuant, log: false);
            Bot.Wait.ForPickup(token);
        }
        core.CancelRegisteredQuests();
    }

    // UnlockForgeEnhancements.ForgeCapeEnhancement split into Army steps (user, 2026-12-01). Quest 8758 needs one
    // of each wing (QuestData.json, permanent, stack 1). Its prerequisites (Kitsune via 13LoC, level 30) are
    // done earlier in Step 3A; Blacksmithing rank 4 is re-checked here. Wiki: all three maps have room limit 6,
    // /infernalspire needs /lostruinswar completed; Wings Of Destruction (Malxas) is a 1% drop.
    private bool RunStep3AForgeCape(CoreBots core)
    {
        const int ForgeCapeQuest = 8758;
        bool IsDone() => core.isCompletedBefore(ForgeCapeQuest, log: false);
        bool Needed() => !IsDone();

        bool Wings(string step, string map, string monster, string item) =>
            RunCoordinatedHuntStep($"STEP3A_FORGE_CAPE_{step}", ForgeCapeQuest, map, monster, item, 1, isTemp: false,
                role: ClassType.Boss, isEnabled: Needed);

        if (Army.AllPlayersSatisfy("STEP3A_FORGE_CAPE_ALL_DONE", IsDone))
            return !Bot.ShouldExit;

        return RunBlacksmithingRank4Step("STEP3A_FORGE_CAPE_BS_RANK_4", IsDone)
            && Wings("DIABOLICAL_WARLORD", "lostruinswar", "Diabolical Warlord", "Prismatic Celestial Wings")
            && Wings("INFERNAL_WARLORD", "lostruins", "Infernal Warlord", "Broken Wings")
            && Wings("AZKORATH", "infernalspire", "Azkorath", "Shadow's Wings")
            && Wings("MALXAS", "infernalspire", "Malxas", "Wings Of Destruction")
            && RunCoordinatedTurnInStep("STEP3A_FORGE_CAPE_COMPLETE",
                IsDone,
                IsDone,
                () =>
                {
                    UnbankIfOwned("Prismatic Celestial Wings", "Broken Wings", "Shadow's Wings", "Wings Of Destruction");
                    core.EnsureAccept(ForgeCapeQuest);
                    core.EnsureComplete(ForgeCapeQuest);
                    core.Logger("Enhancement Unlocked: Forge (Cape)");
                });
    }

    private bool RunStep3AForgeWeapons()
    {
        CoreBots core = CoreBots.Instance;

        // 1. Forge Weapon Enhancement (Quest 8738 - Blacksmithing Rank 4, Level 30)
        if (!RunStep3AForgeWeaponUnlock(core))
            return false;

        // 2. Praxis (Quest 9171 - Another One Bites the Dust, Blacksmithing Rank 6)
        if (!RunStep3APraxis(core))
            return false;
        return !Bot.ShouldExit;
    }

    private bool RunStep3AForgeWeaponUnlock(CoreBots core)
    {
        bool IsForgeWeaponDone() => core.isCompletedBefore(8738, log: false);

        if (!Army.AllPlayersSatisfy("STEP3A_FORGE_WEAPON_ALL_DONE", IsForgeWeaponDone))
        {
            if (!RunBlacksmithingRank4Step("STEP3A_FORGE_WEAPON_BS_RANK_4", IsForgeWeaponDone))
                return false;
        }

        if (
            !RunSubgroupCooperativeObjective(
                0,
                "STEP3A_FORGE_WEAPON_ESCHERION",
                () => IsForgeWeaponDone() || core.CheckInventory("1st Lord Of Chaos Helm", toInv: false),
                () =>
                {
                    if (IsForgeWeaponDone() || core.CheckInventory("1st Lord Of Chaos Helm"))
                        return;
                    core.EnsureAccept(8738);
                    SetClass(ClassType.Solo);
                    if (!Army.TryJoinWorkMap("escherion"))
                        return;
                    core.KillEscherion("1st Lord Of Chaos Helm");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", targetMap: "escherion");
                },
                targetMap: "escherion"
            )
            || !RunSubgroupCooperativeObjective(
                4,
                "STEP3A_FORGE_WEAPON_VATH",
                () => IsForgeWeaponDone() || core.CheckInventory("Chaos Dragonlord Helm", toInv: false),
                () =>
                {
                    if (IsForgeWeaponDone() || core.CheckInventory("Chaos Dragonlord Helm"))
                        return;
                    core.EnsureAccept(8738);
                    SetClass(ClassType.Solo);
                    if (!Army.TryJoinWorkMap("stalagbite"))
                        return;
                    core.KillVath("Chaos Dragonlord Helm");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", targetMap: "stalagbite");
                },
                targetMap: "stalagbite"
            )
            || !RunSubgroupCooperativeObjective(
                4,
                "STEP3A_FORGE_WEAPON_KITSUNE",
                () => IsForgeWeaponDone() || core.CheckInventory("Chaos Shogun Helmet", toInv: false),
                () =>
                {
                    if (IsForgeWeaponDone() || core.CheckInventory("Chaos Shogun Helmet"))
                        return;
                    core.EnsureAccept(8738);
                    SetClass(ClassType.Solo);
                    if (!Army.TryJoinWorkMap("kitsune"))
                        return;
                    core.KillKitsune("Chaos Shogun Helmet");
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", targetMap: "kitsune");
                },
                targetMap: "kitsune"
            )
            || !RunCoordinatedHuntStep(
                "STEP3A_FORGE_WEAPON_WOLFWING",
                8738,
                "wolfwing",
                "Wolfwing",
                "Wolfwing Mask",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !IsForgeWeaponDone()
            )
            || !RunCoordinatedTurnInStep(
                "STEP3A_FORGE_WEAPON_COMPLETE",
                IsForgeWeaponDone,
                IsForgeWeaponDone,
                () =>
                {
                    core.EnsureAccept(8738);
                    core.EnsureComplete(8738);
                }
            )
        )
            return false;

        return true;
    }

    private bool RunStep3APraxis(CoreBots core)
    {
        bool IsPraxisDone() => core.isCompletedBefore(9171, log: false);

        if (!Army.AllPlayersSatisfy("STEP3A_PRAXIS_ALL_DONE", IsPraxisDone))
        {
            if (!RunCoordinatedBlacksmithingRankStep("STEP3A_PRAXIS_BS_RANK_6", 6, 12, IsPraxisDone))
                return false;
        }

        if (
            !RunCooperativeObjective(
                "STEP3A_PRAXIS_CHRONOSPAN_REP_10",
                () =>
                    IsPraxisDone()
                    || core.CheckInventory("Thief of Hours Armor")
                    || Farm.FactionRank("ChronoSpan") >= 10,
                () =>
                {
                    if (
                        IsPraxisDone()
                        || core.CheckInventory("Thief of Hours Armor")
                        || Farm.FactionRank("ChronoSpan") >= 10
                    )
                        return;
                    SetClass(ClassType.Farm);
                    Farm.ChronoSpanREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", targetMap: "thespan");
                }
            )
            || !RunCooperativeObjective(
                "STEP3A_PRAXIS_YOKAI_REP_10",
                () =>
                    IsPraxisDone()
                    || core.CheckInventory("Imperial Chunin Clone")
                    || Farm.FactionRank("Yokai") >= 10,
                () =>
                {
                    if (
                        IsPraxisDone()
                        || core.CheckInventory("Imperial Chunin Clone")
                        || Farm.FactionRank("Yokai") >= 10
                    )
                        return;
                    SetClass(ClassType.Farm);
                    Farm.YokaiREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", targetMap: "dragonkoiz");
                }
            )
        )
            return false;

        bool HasPraxisShopArmors() =>
            IsPraxisDone()
            || (
                core.CheckInventory("Thief of Hours Armor")
                && core.CheckInventory("Hashashin Armor")
                && core.CheckInventory("Imperial Chunin Clone")
            );

        if (
            !RunCoordinatedGoldStep(
                "STEP3A_PRAXIS_GOLD",
                250000,
                () => HasPraxisShopArmors() && core.CheckInventory(59465, toInv: false)
            )
            || !RunCoordinatedTurnInStep(
                "STEP3A_PRAXIS_BUY_ARMORS",
                HasPraxisShopArmors,
                HasPraxisShopArmors,
                () =>
                {
                    core.EnsureAccept(9171);
                    if (!core.CheckInventory("Thief of Hours Armor"))
                        Adv.BuyItem("thespan", 439, "Thief of Hours Armor");
                    if (!core.CheckInventory("Hashashin Armor"))
                        Adv.BuyItem("yulgar", 69, "Hashashin Armor");
                    if (!core.CheckInventory("Imperial Chunin Clone"))
                        Adv.BuyItem("dragonkoiz", 95, "Imperial Chunin Clone");
                }
            )
            || !RunCoordinatedHuntStep(
                "STEP3A_PRAXIS_DRAGON_ROGUE",
                9171,
                "ectocave",
                "Ektorax",
                "Dragon Rogue",
                1,
                isTemp: false,
                role: ClassType.Solo,
                softRetryLimit: 0,
                isEnabled: () => !IsPraxisDone()
            )
        )
            return false;

        // /darkally story (Quests 7419-7428) required for Quest 7409 ("The Path to Power" -> Yami)
        bool IsDarkAllyDone() =>
            IsPraxisDone()
            || core.CheckInventory("Yami", 3)
            || core.isCompletedBefore(7428, log: false);

        var darkAllySteps = DarkAllySteps();

        if (!RunCoordinatedStoryChain("STEP3A_PRAXIS_DARKALLY", darkAllySteps, isEnabled: () => !IsDarkAllyDone()))
            return false;

        if (
            !RunSubgroupCooperativeObjective(
                0,
                "STEP3A_PRAXIS_YAMI",
                () => IsPraxisDone() || core.CheckInventory("Yami", 3, toInv: false),
                () =>
                {
                    if (IsPraxisDone() || core.CheckInventory("Yami", 3))
                        return;
                    core.EnsureAccept(9171);
                    core.AddDrop("Yami");
                    SetClass(ClassType.Farm);
                    core.RegisterQuests(7409);
                    while (!Bot.ShouldExit && !core.CheckInventory("Yami", 3))
                        core.KillMonster("darkally", "r2", "Left", "*", log: false);
                    core.CancelRegisteredQuests();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", targetMap: "darkally");
                },
                targetMap: "darkally"
            )
        )
            return false;

        ApplySubgroupRoomSettings(4);
        try
        {
            if (
                !RunCooperativeObjective(
                    "STEP3A_PRAXIS_DS_TOKENS",
                    () =>
                        IsPraxisDone()
                        || core.CheckInventory(59465, toInv: false)
                        || core.CheckInventory(DragonShinobiTokenId, 100, toInv: false),
                    () =>
                    {
                        if (
                            IsPraxisDone()
                            || core.CheckInventory(59465)
                            || core.CheckInventory(DragonShinobiTokenId, 100)
                        )
                            return;
                        ApplyCurrentArmyRoomSettings();
                        core.EnsureAccept(9171);
                        if (!core.isCompletedBefore(7924, log: false))
                        {
                            SetClass(ClassType.Solo);
                            core.EnsureAccept(7924);
                            core.HuntMonster(
                                "shadowfortress",
                                "1st Head of Orochi",
                                "Perfectly Preserved Dragon Tooth",
                                log: false
                            );
                            core.EnsureComplete(7924);
                        }
                        core.AddDrop(DragonShinobiTokenId);
                        SetClass(ClassType.Solo);
                        core.RegisterQuests(7924);
                        while (!Bot.ShouldExit && !core.CheckInventory(DragonShinobiTokenId, 100))
                            core.HuntMonster(
                                "shadowfortress",
                                "1st Head of Orochi",
                                "Perfectly Preserved Dragon Tooth",
                                log: false
                            );
                        core.CancelRegisteredQuests();
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                    {
                        ApplyCurrentArmyRoomSettings();
                        Army.CoordinateFollowAndCombat(
                            targetPlayerName,
                            "1st Head of Orochi",
                            targetMap: "shadowfortress"
                        );
                    },
                    maxPlayersPerSubgroup: 4,
                    resolveSubgroupCap: () => ProbeMapSubgroupCapForArmy("shadowfortress"),
                    prepareForCombat: () =>
                    {
                        ApplyCurrentArmyRoomSettings();
                        PrepareCombatLoadoutForArmy(ClassType.Solo, "shadowfortress");
                    }
                )
            )
                return false;
        }
        finally
        {
            ApplyArmyRoomSettings();
        }

        if (
            !RunCoordinatedTurnInStep(
                "STEP3A_PRAXIS_COMPLETE",
                IsPraxisDone,
                IsPraxisDone,
                () =>
                {
                    core.EnsureAccept(9171);
                    if (!core.CheckInventory(59465))
                        Adv.BuyItem("shadowfortress", 1968, 59465, shopItemID: 6869);
                    core.EnsureComplete(9171);
                }
            )
            || !RunCoordinatedSmiteForge("STEP3A_SMITE")
        )
            return false;

        if (!RunStep3AForgeCape(core))
            return false;

        if (
            !RunCoordinatedTurnInStep(
                "STEP3A_FORGE_ENHANCE_EQUIPPED",
                () => false,
                () => true,
                () =>
                {
                    if (!ShouldPreserveEquippedGear() && !IsDisableAutoEnhanceEnabled())
                    {
                        string? currentClass = Bot.Player.CurrentClass?.Name;
                        if (!string.IsNullOrWhiteSpace(currentClass))
                        {
                            ApplyAndRecordSmartEnhance(currentClass);
                            Army.StartClassSkills(currentClass);
                        }
                    }
                }
            )
        )
            return false;

        _syncedClassType = ClassType.None;
        SetClass(rankUpIfNeeded: false);

        return true;
    }
    #endregion Step 3A: Level 75 Progression (13 LoC, LoO Daily, Additional Classes & Forge Weapons)

    #region Step 3B: Level 80 Progression (BBoA, Dragon of Time, ArchFiend, Yami no Ronin, Dage's Scroll Fragment Daily)
    /// <summary>
    /// Step 3B: Level 80 Progression.
    /// - Level 80 + Enhance + Best Boost Gear
    /// - Dailies: LoO (7156-7165), Dage's Scroll Fragment (3596)
    /// - Burning Blade of Abezeth (+30% All Damage, solo-only /celestialarenad)
    /// - Dragon of Time (subgroup 1-4 / 5-7 for /towerofdoom*, bypass via EnsureMapAccessBypass)
    /// - ArchFiend (50x Bone Dust pre-check + subgroup 1-4 / 5-7 for /tercessuinotlim)
    /// - Yami no Ronin (synchronized Fail to the King [793] Legion vs Non-Legion route)
    /// </summary>
    public bool RunStep3B()
    {
        CoreBots core = CoreBots.Instance;
        core.Logger(
            "Step 3B: Starting Level 80 Progression (BBoA, Dragon of Time, ArchFiend, Yami no Ronin & Dage's Scroll Fragment)..."
        );

        if (!Army.SyncArmy("STEP3B_80_START"))
            return false;

        if (!RunBracketLevelAndEnhance("STEP3B_LEVEL_80", 80))
            return false;

        EnsureBestStaticBoostGearEquipped();

        if (!RunLordOfOrderProgression("STEP3B"))
            return false;

        BankQuestExtras(7156, "Lord of Order");

        if (!RunDagesScrollFragmentDaily())
            return false;

        if (!RunStep3BBurningBladeOfAbezeth())
            return false;

        if (!RunStep3BDragonOfTime())
            return false;

        if (!RunStep3BArchFiend())
            return false;

        if (!RunStep3BYamiNoRonin())
            return false;

        EnsureBestStaticBoostGearEquipped();
        _syncedClassType = ClassType.None;
        SetClass(rankUpIfNeeded: false);

        if (!Army.SyncArmy("STEP3B_80_END"))
            return false;

        core.Logger("Step 3B: Level 80 Progression completed.");
        return !Bot.ShouldExit;
    }

    private bool RunStep3BBurningBladeOfAbezeth()
    {
        CoreBots core = CoreBots.Instance;
        bool HasBBoAOrSkip() =>
            ShouldPreserveEquippedGear()
            || core.CheckInventory("Burning Blade Of Abezeth", 1, toInv: false);

        // /celestialarena* and /celestialarenad are strict 1-player solo maps; helpers cannot join,
        // so every account fights its own Battle chain with the solo-map class (ArchPaladin).
        // BBoA.GetBBoA() re-equips core.SoloClass itself, which SetClass already pointed at it.
        if (
            !RunCooperativeObjective(
                "STEP3B_BBOA",
                HasBBoAOrSkip,
                () =>
                {
                    if (HasBBoAOrSkip())
                        return;

                    PrepareCombatLoadoutForArmy(ClassType.Solo, singlePlayerMap: true);
                    BBoA.GetBBoA();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Bot.Sleep(1000);
                },
                prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Solo, singlePlayerMap: true)
            )
        )
            return false;

        EnsureBestStaticBoostGearEquipped();
        return !Bot.ShouldExit;
    }

    private bool RunStep3BDragonOfTime()
    {
        CoreBots core = CoreBots.Instance;
        bool HasDoT() => core.CheckInventory("Dragon of Time", 1, toInv: false);

        // DoT.GetDoT used to run as one per-account doWork: the 7 accounts ended on 7 different maps
        // and P1 soloed Trigoras Phase 2 for 1h22m (2026-11-30). The chain (DragonOfTime.cs, 7716-7724
        // plus GBoF, PBoD/Doomwood 3, Reshaper, Shifting Pyramid, Collector, Mysterious Egg) now runs
        // as synced steps: bosses are Army fights, mundane farms run per account between barriers.
        if (!Army.AllPlayersSatisfy("STEP3B_DOT_ALL_HAVE", HasDoT))
        {
            ApplyArmyRoomSettings();
            if (!RunStep3BDoTChain())
                return false;
        }
        else if (!Army.SyncArmy("STEP3B_DOT_CLASS_SKIP"))
            return false;

        RankUpClassForArmy("Dragon of Time");
        return !Bot.ShouldExit;
    }

    #region Step 3B: Dragon of Time chain (coordinated)
    private bool HasDragonOfTime() => CoreBots.Instance.CheckInventory("Dragon of Time", 1, toInv: false);

    private bool IsDoTQuestDone(int questId) => HasDragonOfTime() || IsStoryQuestDone(questId);

    // Army fight for one item of a DoT quest: every account still missing it hunts in the same
    // room (map cap probed), finished accounts help. Quest items are checked with toInv so a
    // banked copy is pulled back for the turn-in.
    private bool RunDoTHunt(
        int questId,
        string step,
        string map,
        string monster,
        string item,
        int quant = 1,
        ClassType role = ClassType.Boss,
        string? cell = null,
        string? pad = null,
        Action<CoreBots>? beforeHunt = null,
        Func<bool>? isNeeded = null
    ) =>
        RunCoordinatedHuntStep(
            $"STEP3B_DOT_{questId}_{step}",
            questId,
            map,
            monster,
            item,
            quant,
            isTemp: false,
            role: role,
            cell: cell,
            pad: pad,
            checkBankAlso: false,
            beforeHunt: beforeHunt,
            isEnabled: () => !IsDoTQuestDone(questId) && (isNeeded == null || isNeeded())
        );

    // Army fight with custom work (special boss handling copied from the official script).
    private bool RunDoTFight(int questId, string step, string map, string helpMonster, ClassType role, Func<bool> hasResult, Action work) =>
        RunCoordinatedCombatStep(
            $"STEP3B_DOT_{questId}_{step}",
            () => IsDoTQuestDone(questId) || hasResult(),
            () => IsDoTQuestDone(questId) || hasResult(),
            helpMonster,
            role,
            work,
            targetMap: map
        );

    // Runs an official farm with Core.SoloClass set to the class already worn, so its
    // Core.EquipClass(Solo) call has nothing to equip and cannot spin in CoreBots' untimed loop.
    private void WithSoloClassPinnedToCurrent(Action work)
    {
        CoreBots core = CoreBots.Instance;
        string? worn = Bot.Player.CurrentClass?.Name?.Trim();
        if (string.IsNullOrWhiteSpace(worn))
        {
            work();
            return;
        }

        string previousSolo = core.SoloClass;
        core.SoloClass = worn;
        try
        {
            work();
        }
        finally
        {
            core.SoloClass = previousSolo;
        }
    }

    // Seats per room on solo steps once accounts finish: the pending account + helpers.
    private const int SoloStepHelperSeats = 6;

    // Mundane work (rep, XP, currency farms, shop buys): each pending account starts in its own
    // room, barrier at the end. Accounts that finish switch to helper mode: they join the rooms of
    // the accounts still working (up to SoloStepHelperSeats per room) and kill alongside them,
    // instead of idling in /whitemap (user request, 2026-12-01).
    private bool RunSoloOkStep(string objectiveName, Func<bool> isDone, Action work) =>
        RunSubgroupCooperativeObjective(
            1,
            objectiveName,
            isDone,
            () =>
            {
                if (isDone())
                    return;
                LeaveCombatRoomForEquipmentChange();
                work();
            },
            (targetPlayerNumber, targetPlayerName) =>
            {
                if (string.IsNullOrWhiteSpace(targetPlayerName))
                {
                    Bot.Sleep(1000);
                    return;
                }
                Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm);
            },
            maxWorkAttempts: 3,
            helperSeatsPerRoom: SoloStepHelperSeats
        );

    private bool RunDoTLevel(int questId, int level) =>
        RunSoloOkStep(
            $"STEP3B_DOT_{questId}_LEVEL_{level}",
            () => IsDoTQuestDone(questId) || Bot.Player.Level >= level,
            () =>
            {
                EnsureBestStaticBoostGearEquipped(BoostObjective.Exp);
                SetClass(ClassType.Farm);
                Farm.Experience(level);
                EnsureBestStaticBoostGearEquipped(BoostObjective.Balanced);
            }
        );

    private bool RunDoTTurnIn(int questId, bool chainQuest, params string[] bankAfter)
    {
        CoreBots core = CoreBots.Instance;
        return RunCoordinatedTurnInStep(
            $"STEP3B_DOT_{questId}_TURNIN",
            () => IsDoTQuestDone(questId),
            () => IsDoTQuestDone(questId),
            () =>
            {
                Quest? quest = TryLoadQuest(questId);
                if (quest?.Requirements != null)
                    UnbankIfOwned(quest.Requirements.Select(r => r.Name).ToArray());
                core.EnsureAccept(questId);
                if (chainQuest)
                    Story.ChainQuest(questId);
                else
                    core.EnsureComplete(questId);
                Bot.Wait.ForPickup("*");
                BankIfPresent(bankAfter);
            }
        );
    }

    private bool RunStep3BDoTChain() =>
        RunDoT7716()
        && RunDoT7717()
        && RunDoT7718()
        && RunDoT7719()
        && RunDoT7720()
        && RunDoT7721()
        && RunDoT7722()
        && RunDoT7723()
        && RunDoT7724()
        && !Bot.ShouldExit;

    // 7716 Acquiring Ancient Secrets
    private bool RunDoT7716()
    {
        CoreBots core = CoreBots.Instance;
        const int Q = 7716;
        return RunDoTHunt(Q, "HIEROGLYPH", "mummies", "Mummy", "Lost Hieroglyphic", 30, ClassType.Farm, "Enter", "Spawn",
                beforeHunt: _ => Bot.Quests.UpdateQuest(4614))
            && RunSoloOkStep("STEP3B_DOT_7716_LOREMASTER_REP",
                () => IsDoTQuestDone(Q) || Farm.FactionRank("Loremaster") >= 4,
                () =>
                {
                    SetClass(ClassType.Farm);
                    Farm.LoremasterREP(4);
                })
            && RunSoloOkStep("STEP3B_DOT_7716_MYTHS_BUY",
                () => IsDoTQuestDone(Q) || core.CheckInventory("Myths of Lore"),
                () => Adv.BuyItem("librarium", 651, "Myths of Lore"))
            && RunDoTHunt(Q, "HISTORIA", "timelibrary", "*", "Historia Page", 100, ClassType.Farm, "FrameAQ", "Left")
            && RunDoTHunt(Q, "FROST_KING", "kingcoal", "Frost King", "Frost King's Story", 1, ClassType.Solo)
            && RunDoTHunt(Q, "MEMORIES", "baconcatyou", "*", "Your Own Memories", 1, ClassType.Farm, "Enter", "Spawn")
            && RunDoTTurnIn(Q, true, "Dragon of Time Helm", "Dragon of Time Ponytail");
    }

    // 7717 Time to Train Yourself
    private bool RunDoT7717()
    {
        CoreBots core = CoreBots.Instance;
        const int Q = 7717;
        return RunDoTHunt(Q, "DESOLOTH", "dragonchallenge", "Desoloth the Final", "Desoloth's Destructive Aura")
            && RunDoTHunt(Q, "NYTHERA", "blindingsnow", "Nythera", "Nythera's Patience", 1, ClassType.Solo,
                beforeHunt: _ => Bot.Quests.UpdateQuest(899))
            && RunDoTHunt(Q, "GOREGOLD", "greed", "Goregold", "Goregold's Luck",
                beforeHunt: c => c.AddDrop("Key of Greed"))
            && RunDoTHunt(Q, "VICTORIOUS", "darkplane", "Victorious", "Victorious's Dignity")
            // Ancient Trigoras has 2 phases (wiki: 82k / 166k HP, Icey Tomb chain-stun); the official script
            // farms the Tenacity in Phase 2 (cell r4a). Soloed, P1 never got it in 1h22m: the room fights it now.
            && RunDoTFight(Q, "TRIGORAS", "trigoras", "Trigoras", ClassType.Boss,
                () => core.CheckInventory("Trigoras's Tenacity", 3),
                () =>
                {
                    core.AddDrop("Trigoras's Tenacity");
                    core.EnsureAccept(Q);
                    core.KillTrigoras("Trigoras's Tenacity", 3, Phase: 2);
                })
            && RunDoTTurnIn(Q, true, "Dragon of Time Runes", "Dragon of Time Wings", "Dragon of Time Tail");
    }

    // 7718 Do You Have the Time?
    private bool RunDoT7718()
    {
        CoreBots core = CoreBots.Instance;
        const int Q = 7718;
        bool NeedsCodex() => !core.CheckInventory("Chronomancer's Codex");
        return RunDoTLevel(Q, 31)
            && RunDoTGoldenBladeOfFate()
            && RunDoTPinkBladeOfDestruction()
            && RunDoTHunt(Q, "LAKEN", "underworld", "Laken", "Cross-Era Stabilizer", 1, ClassType.Solo)
            // Iadoa's Astral Shift halves the haste of anyone without Dragonoid of Hours: Dragonoid first.
            && RunDoTHunt(Q, "DRAGONOID", "mqlesson", "Dragonoid", "Dragonoid of Hours", 1, ClassType.Solo, isNeeded: NeedsCodex)
            && RunDoTHunt(Q, "IADOA", "timespace", "Chaos Lord Iadoa", "Chronomancer's Codex", 1, ClassType.Solo, isNeeded: NeedsCodex)
            && RunDoTHunt(Q, "TIMESTREAM", "arena", "Timestream Rider", "Timestream String", 100, ClassType.Farm)
            && RunDoTTurnIn(Q, true, "Dragon of Time FangBlade", "Dual Dragon of Time FangBlades");
    }

    // GoldenBladeOfFate.GetGBoF: 5669-5679.
    private bool RunDoTGoldenBladeOfFate()
    {
        CoreBots core = CoreBots.Instance;
        bool Needed() => !IsDoTQuestDone(7718) && !core.CheckInventory("Golden Blade of Fate", toInv: false);
        CoordinatedStoryStep[] steps =
        {
            StoryKill(5669, "tutor", "Horc Tutor Trainer"),
            StoryKill(5670, "prison", "Piggy Drake"),
            StoryKill(5671, "lavarun", "Phedra", ClassType.Solo),
            StoryKill(5672, "chaoscrypt", "Chaorrupted Armor"),
            StoryKill(5673, "j6", "Sketchy Frogzard"),
            StoryMapItem(5674, "orcpath", 5143, 3),
            StoryKill(5675, "lair", "Red Dragon", ClassType.Solo),
            StoryMapItem(5676, "well", 5144),
            StoryKill(5677, "cellar", "GreenRat"),
            new(5678, "sepulchure", "Dark Sepulchure", c =>
            {
                c.EnsureAccept(5678);
                if (!c.CheckInventory(38354))
                    c.HuntMonster("sepulchure", "Dark Sepulchure", "Dark Spirit");
                c.EnsureComplete(5678);
            }, ClassType.Solo),
            new(5679, "yulgar", "*", c =>
            {
                c.AddDrop("Golden Blade of Fate");
                c.EnsureAccept(5679);
                c.GetMapItem(5145, 1, "yulgar");
                c.EnsureComplete(5679);
                Bot.Wait.ForPickup("Golden Blade of Fate");
            }, isCombat: false),
        };
        return RunCoordinatedStoryChain("STEP3B_DOT_GBOF", steps, isEnabled: Needed);
    }

    // PinkBladeOfDestruciton.GetPBoD: Doomwood Part 3, Fuchsia Dye, Spirit Orbs, Zealous Badges, Ultra Lab drops, 7650.
    private bool RunDoTPinkBladeOfDestruction()
    {
        CoreBots core = CoreBots.Instance;
        const int PBoDQuest = 7650;
        bool Needed() => !IsDoTQuestDone(7718) && !core.CheckInventory("Pink Blade of Destruction", toInv: false);
        bool Done(Func<bool> has) => !Needed() || has();

        return RunDoTDoomwoodPart3(Needed)
            && RunSoloOkStep("STEP3B_DOT_PBOD_FUCHSIA_DYE",
                () => Done(() => core.CheckInventory("Fuchsia Dye", 50)),
                () =>
                {
                    SetClass(ClassType.Farm);
                    core.AddDrop("Fuchsia Dye");
                    core.EnsureAccept(PBoDQuest);
                    while (!Bot.ShouldExit && !core.CheckInventory("Fuchsia Dye", 50))
                    {
                        core.EnsureAccept(1487);
                        core.HuntMonster("natatorium", "Anglerfish", "Pink Coral", 3, log: false);
                        core.HuntMonster("bloodtuskwar", "Chaotic Vulture", "Amaranth Flower", 5, log: false);
                        core.EnsureComplete(1487);
                    }
                })
            && RunSoloOkStep("STEP3B_DOT_PBOD_MINE_CRAFTING",
                () => Done(() => core.isCompletedBefore(2084, log: false)),
                () => BLoD.UnlockMineCrafting())
            && RunSoloOkStep("STEP3B_DOT_PBOD_SPIRIT_ORBS",
                () => Done(() => core.CheckInventory("Spirit Orb", 500)),
                () =>
                {
                    SetClass(ClassType.Farm);
                    // CoreBLOD.SoulSearching calls Core.EquipClass(Solo), whose equip loop has no
                    // timeout: P5/P6 hung there silently for 15 min when the equip never landed
                    // (2026-11-30). Skeletons/jellyfish need no boss class, so keep the farm class.
                    WithSoloClassPinnedToCurrent(() => BLoD.SpiritOrb(500));
                })
            // Zealous Badge (7616): 7 Kalron the Cryptborg drops + 30 DoomBorg Guard scraps per badge, x5.
            && RunCoordinatedCombatStep("STEP3B_DOT_PBOD_ZEALOUS_BADGES",
                () => Done(() => core.CheckInventory("Zealous Badge", 5)),
                () => Done(() => core.CheckInventory("Zealous Badge", 5)),
                "*",
                ClassType.Boss,
                () =>
                {
                    core.AddDrop("Zealous Badge");
                    core.EnsureAccept(PBoDQuest);
                    while (!Bot.ShouldExit && !core.CheckInventory("Zealous Badge", 5))
                    {
                        core.EnsureAccept(7616);
                        core.HuntMonster("techdungeon", "Kalron the Cryptborg", "Immutable Dedication", 7, log: false);
                        core.HuntMonster("techdungeon", "DoomBorg Guard", "Paladin Armor Scraps", 30, log: false);
                        core.EnsureComplete(7616);
                    }
                },
                targetMap: "techdungeon")
            && RunCoordinatedHuntStep("STEP3B_DOT_PBOD_BRUTALCORN", PBoDQuest, "undergroundlabb", "Ultra BrutalCorn",
                "Unicorn Essence", 5, isTemp: false, role: ClassType.Boss, checkBankAlso: false, isEnabled: Needed)
            && RunCoordinatedHuntStep("STEP3B_DOT_PBOD_BATTLE_GEM", PBoDQuest, "undergroundlabb", "Ultra Battle Gem",
                "Gem Power", 5, isTemp: false, role: ClassType.Boss, checkBankAlso: false, isEnabled: Needed)
            && RunCoordinatedTurnInStep("STEP3B_DOT_PBOD_TURNIN",
                () => !Needed(),
                () => !Needed(),
                () =>
                {
                    UnbankIfOwned("Fuchsia Dye", "Zealous Badge", "Spirit Orb", "Unicorn Essence", "Gem Power");
                    core.AddDrop("Pink Blade of Destruction");
                    core.EnsureAccept(PBoDQuest);
                    core.EnsureComplete(PBoDQuest, 55884);
                    Bot.Wait.ForPickup("Pink Blade of Destruction");
                });
    }

    // CoreDoomwood.DoomwoodPart3: Thorngarde, Stonewood, Tech Dungeon, Stonewood Forest, Tech Fortress (7589-7653).
    private bool RunDoTDoomwoodPart3(Func<bool> needed)
    {
        static void Cutscene(CoreBots c)
        {
            c.Logger("Cutscene > Wait > Jump > Continue");
            IScriptInterface.Instance.Wait.ForCellChange("Cut2");
            c.Sleep(2500);
            c.JumpWait();
        }

        const string Tg = "thorngarde", Sw = "stonewood", Td = "techdungeon", Swd = "stonewooddeep", Tf = "techfortress";
        CoordinatedStoryStep[] steps =
        {
            StoryHunt(7589, Tg, ClassType.Farm, null,
                ("CryptHacker", "CryptHacker Slain", 4), ("NecroDrone", "NecroDrone Slain", 1), ("NecroMech", "NecroMech Slain", 1)),
            StoryHunt(7590, Tg, ClassType.Farm, new[] { (7485, 5) }, ("NecroMech", "Deadtech Key", 5)),
            StoryKill(7591, Tg, "NecroMech"),
            StoryKill(7592, Tg, "CryptHacker"),
            StoryHunt(7593, Tg, ClassType.Farm, null,
                ("CryptHacker", "Cured Meat", 3), ("NecroMech", "Bag of Grain", 3), ("NecroDrone", "Jug of Water", 5)),
            StoryMapItem(7594, Tg, 7486),
            StoryHunt(7595, Tg, ClassType.Farm, new[] { (7487, 1), (7488, 1) }, ("NecroDrone", "Kyger's Bunny", 1)),
            StoryHunt(7596, Tg, ClassType.Farm, new[] { (7489, 1), (7490, 1), (7491, 1) }, ("NecroMech", "NecroMech Slain", 3)),
            StoryKill(7597, Tg, "CryptHacker"),
            StoryHunt(7598, Tg, ClassType.Farm, null, ("CryptHacker", "CryptHacker Headgear", 1), ("NecroDrone", "Deadtech Pieces", 5)),
            StoryHunt(7599, Tg, ClassType.Farm, null,
                ("NecroMech", "NecroMech Slain", 5), ("CryptHacker", "CryptHacker Slain", 5), ("NecroDrone", "NecroDrone Slain", 5)),
            StoryKill(7600, Tg, "Zyrus the BioKnight", ClassType.Solo),
            StoryHunt(7601, Tg, ClassType.Solo, null,
                ("NecroDrone", "Deadtech Power Core", 7), ("NecroMech", "NecroMech Targeting Systems", 5),
                ("CryptHacker", "CryptHacker Circuitry", 15), ("Zyrus the BioKnight", "BioKnight Engine", 3)),

            StoryKill(7603, Sw, "NecroDrone"),
            StoryHunt(7604, Sw, ClassType.Farm, new[] { (7510, 6) }, ("Doomwood Treeant", "Treeant Pollen", 8)),
            StoryHunt(7605, Sw, ClassType.Farm, null, ("NecroDrone", "Fresh Marrow", 8), ("NecroMech", "Pristine Wishbone", 1)),
            new(7606, Sw, "*", () =>
            {
                Story.MapItemQuest(7606, Sw, 7511, 4);
                Story.MapItemQuest(7606, Sw, 7512);
            }, isCombat: false),
            StoryKill(7607, Sw, "BioKnight", ClassType.Solo),
            StoryMapItem(7608, Sw, 7513),

            StoryKill(7609, Td, "NecroMech"),
            StoryHunt(7610, Td, ClassType.Farm, new[] { (7515, 6) }, ("Rotting Rat", "Rat Slain", 10)),
            StoryCellHunt(7611, Td, ClassType.Farm,
                ("r4", "Left", "DoomBorg Guard", "Guard Armor Piece", 5), ("r4", "Left", "DoomBorg Guard", "Guard Helm", 1),
                ("r4", "Left", "DoomBorg Guard", "Deadtech Polearm", 1)),
            StoryMapItem(7612, Td, 7514),
            StoryMapItem(7613, Td, 7516),
            StoryHunt(7614, Td, ClassType.Farm, new[] { (7517, 1) }, ("DoomBorg Guard", "Deadtech Guard Slain", 12)),
            StoryKill(7615, Td, "Kalron the Cryptborg", ClassType.Boss),

            new(7623, Swd, "*", c =>
            {
                c.EnsureAccept(7623);
                c.GetMapItem(7528, 1, Swd);
                c.EnsureComplete(7623);
                Cutscene(c);
            }, isCombat: false),
            StoryCellHunt(7624, Swd, ClassType.Solo, ("r2", "Right", "Asherion", "Defeat Asherion", 1)),
            new(7625, Swd, "*", c =>
            {
                c.EnsureAccept(7625);
                c.GetMapItem(7529, 1, Swd);
                c.EnsureComplete(7625);
                Cutscene(c);
            }, isCombat: false),
            new(7626, Swd, "Doomwood Treeant", c =>
            {
                c.EnsureAccept(7626);
                c.KillMonster(Swd, "r2", "Right", "Doomwood Treeant", "Sturdy Wood", 8);
                Story.MapItemQuest(7626, Swd, 7530, 8);
            }),
            new(7627, Swd, "Doomwood Treeant", c =>
            {
                c.EnsureAccept(7627);
                c.KillMonster(Swd, "r3", "Right", "Doomwood Treeant", "Area Cleared", 10);
                c.GetMapItem(7531, 6, Swd);
                c.EnsureComplete(7627);
                c.Jump("r2");
                c.Sleep(2500);
                c.Jump("r3");
            }),
            StoryCellHunt(7628, Swd, ClassType.Farm, ("r3", "Left", "Target Dummy", "Target Dummy Slain", 6)),
            StoryCellHunt(7629, Swd, ClassType.Farm, ("r3", "Right", "Doomwood Slime", "Slime Slain", 10)),
            StoryCellHunt(7630, Swd, ClassType.Farm, ("r3", "Right", "Doomwood Slime", "Stolen Armor", 7)),
            StoryCellHunt(7631, Swd, ClassType.Farm,
                ("r7", "Left", "CryptHacker", "Crypthacker Slain", 10), ("r7", "Left", "CryptHacker", "Unidentified Clue", 1)),
            StoryKill(7632, Swd, "CryptHacker"),
            StoryCellHunt(7633, Swd, ClassType.Farm,
                ("r3", "Right", "Doomwood Slime", "Acid Ooze", 6), ("r7", "Right", "NecroDrone", "Explosive Tech", 6)),
            StoryMapItem(7634, Swd, 7532),
            new(7635, Swd, "*", c =>
            {
                Story.MapItemQuest(7635, Swd, 7533);
                Cutscene(c);
            }, isCombat: false),
            StoryKill(7636, Swd, "Sir Kut", ClassType.Boss),

            StoryKill(7637, Tf, "CryptHacker"),
            StoryKill(7638, Tf, "NecroDrone"),
            StoryKill(7639, Tf, "CryptHacker"),
            StoryHunt(7640, Tf, ClassType.Farm, new[] { (7561, 1) }, ("NecroDrone", "Flare", 1)),
            StoryHunt(7641, Tf, ClassType.Farm, null, ("NecroDrone", "NecroMedals", 5)),
            StoryKill(7642, Tf, "NecroMech"),
            StoryKill(7643, Tf, "CPU", ClassType.Solo),
            StoryKill(7644, Tf, "DoomBorg Guard"),
            StoryKill(7645, Tf, "DoomBorg Guard"),
            StoryKill(7646, Tf, "Vortrix", ClassType.Boss),
            StoryKill(7653, Tf, "MechaVortrix", ClassType.Boss),
        };
        return RunCoordinatedStoryChain("STEP3B_DOT_DOOMWOOD3", steps, isEnabled: needed);
    }

    // 7719 Through the Wormhole
    private bool RunDoT7719()
    {
        const int Q = 7719;
        return RunDoTLevel(Q, 40)
            && RunDoTHunt(Q, "INCARNATION", "cathedral", "Incarnation of Time", "Time Loop Broken")
            && RunDoTHunt(Q, "ANOMALY", "portalwar", "*", "Anomaly Silenced", 100, ClassType.Farm, "r4", "Right")
            && RunDoTHunt(Q, "CHRONOLORD", "portalmaze", "ChronoLord", "Chronolord Stopped", 50, ClassType.Farm)
            && RunDoTHunt(Q, "CORNHOLIO", "ubear", "Cornholio", "Is This a Wormhole?")
            && RunDoTTurnIn(Q, false);
    }

    // 7720 Rend
    private bool RunDoT7720()
    {
        const int Q = 7720;
        return RunDoTLevel(Q, 60)
            && RunDoTHunt(Q, "SUMMONER", "lairdefend", "Dragon Summoner", "Dimensional Dragon Portal", 2, ClassType.Solo)
            && RunDoTHunt(Q, "INBUNCHE", "bosschallenge", "Grievous Inbunche", "Brutal Slash Studied", 10)
            && RunDoTHunt(Q, "HYDRA", "hydrachallenge", "*", "Epic Hydra Fang", 125, ClassType.Boss, "h90", "Left")
            && RunDoTTurnIn(Q, true, "Dragon of Time Daggers", "Dragon of Time Cleaver");
    }

    // 7721 Confluence of Fates
    private bool RunDoT7721()
    {
        CoreBots core = CoreBots.Instance;
        const int Q = 7721;
        return RunDoTLevel(Q, 60)
            && RunDoTHunt(Q, "IVOLISS", "ivoliss", "Ivoliss", "Sword of Voids")
            && RunSoloOkStep("STEP3B_DOT_7721_DARKON_RECEIPTS",
                () => IsDoTQuestDone(Q) || core.CheckInventory("Darkon's Receipt", 100),
                () =>
                {
                    SetClass(ClassType.Farm);
                    Darkon.FarmReceipt(100);
                })
            && RunDoTReshaper()
            && RunDoTFight(Q, "SEMIRAMIS_FEATHER", "guardiantree", "Terrane", ClassType.Boss,
                () => core.CheckInventory("Semiramis Feather"),
                () =>
                {
                    // Take Down Terrane (6286) again when the feather is missing, as in the official script.
                    core.AddDrop("Semiramis Feather");
                    core.EnsureAccept(6286);
                    core.KillMonster("guardiantree", "r12", "Left", "Terrane");
                    core.EnsureComplete(6286);
                    Bot.Wait.ForPickup("Semiramis Feather");
                })
            && RunDoTHunt(Q, "CROSS_DIMENSIONAL", "aqw3d", "*", "Cross-Dimensional Weapons", 300, ClassType.Farm, "r13", "Bottom")
            && RunDoTShiftingPyramid()
            && RunDoTFight(Q, "STARLIGHT_SINGULARITY", "whitehole", "Mehensi Serpent", ClassType.Solo,
                () => core.CheckInventory("Starlight Singularity"),
                () =>
                {
                    // Serpent of the Stars (5186) again, as in the official script.
                    core.AddDrop("Starlight Singularity");
                    core.EnsureAccept(5186);
                    core.HuntMonster("whitehole", "Mehensi Serpent", "Mehen Slain");
                    core.EnsureComplete(5186);
                    Bot.Wait.ForPickup("Starlight Singularity");
                })
            && RunDoTCollector()
            && RunSoloOkStep("STEP3B_DOT_7721_COLLECTION_BUY",
                () => IsDoTQuestDone(Q) || core.CheckInventory(56815),
                () => Adv.BuyItem("collection", 325, 56815, shopItemID: 6448))
            && RunDoTTurnIn(Q, true, "Ascended Dragon of Time Runes", "Runes Of Time");
    }

    // CoreQOM.TheReshaper: Pilgrimage, Guardian Tree, Twisted Cavern, Broken Woods, Kolyaban (5849-5877).
    private bool RunDoTReshaper()
    {
        const string Pg = "pilgrimage", Gt = "guardiantree", Tc = "twistedcavern", Bw = "brokenwoods", Ko = "kolyaban";
        CoordinatedStoryStep[] steps =
        {
            StoryHunt(5849, Pg, ClassType.Farm, null, ("SpiderWing", "Spiderwing Captured", 4), ("Urstrix", "Urstrix Captured", 4)),
            StoryKill(5850, Pg, "Ravenous Parasite"),
            StoryKill(5851, Pg, "Extrikiti"),
            StoryHunt(5852, Pg, ClassType.Farm, new[] { (5289, 1), (5288, 3) }, ("Extrikiti", "Tuft of Fur", 3), ("Extrikiti", "Lucky's Collar", 1)),
            new(5853, Pg, "*", c =>
            {
                c.EnsureAccept(5853);
                c.GetMapItem(5290, 6, Pg);
                c.GetMapItem(5291, 1, Pg);
                c.EnsureComplete(5853);
            }, isCombat: false),
            StoryHunt(5854, Pg, ClassType.Farm, new[] { (5292, 1) }, ("Ravenous Parasite", "Monsters Slain", 10)),
            StoryKill(5855, Pg, "Lucky", ClassType.Solo),
            StoryHunt(6276, Gt, ClassType.Farm, new[] { (5769, 5) }, ("Blossoming Treeant", "Treeant Cuttings", 5)),
            new(6277, Gt, "*", () =>
            {
                Story.MapItemQuest(6277, Gt, 5776, 5);
                Story.MapItemQuest(6277, Gt, 5770, 5);
            }, isCombat: false),
            StoryKill(6278, Gt, "Corrupted Zard"),
            new(6279, Gt, "Seed Spitter", c =>
            {
                c.EnsureAccept(6279);
                c.KillMonster(Gt, "r2a", "Bottom", "Seed Spitter", "Perfect Seed");
                c.GetMapItem(5771, 1, Gt);
                c.EnsureComplete(6279);
            }),
            StoryMapItem(6280, Gt, 5772),
            StoryKill(6281, Gt, "Blossoming Treeant"),
            StoryHunt(6282, Gt, ClassType.Farm, new[] { (5773, 1) }, ("Pollen Cloud", "Pollen Clouds Destroyed", 5)),
            StoryCellHunt(6283, Gt, ClassType.Farm, ("r8", "Left", "Seed Spitter", "Life Energy", 8)),
            StoryMapItem(6284, Gt, 5774),
            StoryHunt(6285, Gt, ClassType.Farm, new[] { (5775, 2) }, ("Myconid", "Fungal Spores", 6)),
            new(6286, Gt, "Terrane", c =>
            {
                c.EnsureAccept(6286);
                c.KillMonster(Gt, "r12", "Left", "Terrane");
                c.EnsureComplete(6286);
            }, ClassType.Boss),
            StoryHunt(5856, Tc, ClassType.Farm, new[] { (5293, 1) }, ("Extrikiti", "Extrikitis Slain", 8)),
            StoryKill(5857, Tc, "Infesting Swarm"),
            StoryHunt(5858, Tc, ClassType.Farm, null,
                ("Fungal Lord", "Fungal Lord Slain", 6), ("Seed Stalker", "Seed Stalker Slain", 6), ("Seed Stalker", "Scrap of Brown Cloth", 1)),
            StoryKill(5859, Tc, "Seed Stalker"),
            StoryHunt(5860, Tc, ClassType.Farm, new[] { (5294, 1) }, ("SpiderWing", "Spiderwings Slain", 8)),
            StoryMapItem(5861, Tc, 5295, 6),
            StoryHunt(5862, Tc, ClassType.Farm, null, ("Urstrix", "Urstrix Slain", 6), ("Fungal Lord", "Fungal Lord Slain", 4)),
            StoryKill(5863, Tc, "Wall of Vines"),
            StoryKill(5864, Tc, "Lore Golem", ClassType.Solo),
            StoryHunt(5866, Bw, ClassType.Farm, null, ("Urstrix", "Urstrix Dosed", 3), ("SpiderWing", "Spiderwing Dosed", 3)),
            // Three maps: the step's map is only the room/cap reference, so no map probe.
            new(5867, Bw, "*", c =>
            {
                c.EnsureAccept(5867);
                c.HuntMonster("brightoak", "Hootbear", "Hootbear Feathers", 2);
                c.HuntMonster(Bw, "Urstrix", "Urstrix Feathers", 2);
                c.HuntMonster("pines", "LeatherWing", "LeatherWing Claws", 2);
                c.HuntMonster(Bw, "SpiderWing", "SpiderWing Claws", 2);
                c.EnsureComplete(5867);
            }, skipMapVerify: true),
            StoryHunt(5868, Bw, ClassType.Farm, new[] { (5296, 4), (5297, 4) }, ("Fungal Lord", "Fungal Lord Slime", 4)),
            StoryKill(5869, Bw, "Extrikiti"),
            StoryHunt(5870, Bw, ClassType.Farm, null, ("Urstrix", "Urstrix Dosed", 3), ("SpiderWing", "Spiderwing Dosed", 3)),
            StoryHunt(5871, "charredpath", ClassType.Farm, null,
                ("Ravenous Parasite", "Captured Parasite", 3), ("Plague Spreader", "Captured Plague Spreader", 3)),
            new(5872, "arcangrove", "*", c =>
            {
                c.EnsureAccept(5872);
                c.BuyItem("embersea", 1100, 1749, 25);
                c.HuntMonster("arcangrove", "Seed Spitter", "Uncorrupted Spitter Seeds", 3);
                c.HuntMonster("poisonforest", "Treeant", "Treeant Berries", 4);
                c.EnsureComplete(5872);
            }, skipMapVerify: true),
            StoryKill(5873, Bw, "Hive"),
            StoryHunt(5874, Ko, ClassType.Farm, null, ("Poisonous Darkblood", "Acolyte's Medallion", 4)),
            StoryKill(5876, Ko, "Twisted Aria", ClassType.Solo),
            StoryKill(5877, Ko, "Kolyaban", ClassType.Boss),
        };
        return RunCoordinatedStoryChain("STEP3B_DOT_RESHAPER", steps, isEnabled: () => !IsDoTQuestDone(7721));
    }

    // CoreToD.ShiftingPyramid: /whitehole 5166-5187.
    private bool RunDoTShiftingPyramid()
    {
        const string Wh = "whitehole";
        CoordinatedStoryStep[] steps =
        {
            StoryCellHunt(5166, Wh, ClassType.Farm, ("r2", "Left", "Vortex Mage", "Infinity Text Page", 8)),
            StoryHunt(5167, Wh, ClassType.Farm, null, ("Vortex Naga", "Naga Slain", 3), ("Vortex Hawk", "Hawk Slain", 3)),
            StoryHunt(5168, Wh, ClassType.Farm, null, ("Gate Goblin", "Balm Cartouche", 1)),
            StoryHunt(5169, Wh, ClassType.Farm, null, ("Vortex Walker", "Scale Cartouche Fragment", 5)),
            StoryHunt(5170, Wh, ClassType.Farm, null,
                ("Dimensional Crystal", "Quartz", 3), ("Gate Goblin", "Lime", 2), ("Vortex Matter", "Natron", 1)),
            StoryMapItem(5171, Wh, 4539),
            StoryCellHunt(5172, Wh, ClassType.Farm,
                ("r3", "Left", "Dimensional Crystal", "Quartz", 4), ("r6", "Left", "Gate Goblin", "Lime", 1), ("r10", "Left", "Vortex Matter", "Ash", 3)),
            new(5173, Wh, "*", () =>
            {
                Story.MapItemQuest(5173, Wh, 4540, 4);
                Story.MapItemQuest(5173, Wh, 4542);
            }, isCombat: false),
            StoryHunt(5174, Wh, ClassType.Farm, null, ("Vortex Hawk", "Feather of Ma'at", 1)),
            StoryHunt(5175, Wh, ClassType.Solo, null, ("Hand of Ma'at", "Judgement Passed", 1)),
            StoryHunt(5176, Wh, ClassType.Farm, null, ("Vortex Mage", "Scroll Cartouche", 1)),
            StoryMapItem(5177, Wh, 4541, 4),
            StoryHunt(5178, Wh, ClassType.Farm, null, ("Vortex Naga", "Cartouche Fragment", 6)),
            StoryMapItem(5179, Wh, 4543),
            StoryHunt(5180, Wh, ClassType.Farm, null, ("Vortex Crystal", "Natron", 5)),
            StoryHunt(5181, Wh, ClassType.Solo, null, ("Vortex Guardian", "Guardian Slain", 1)),
            StoryHunt(5182, Wh, ClassType.Farm, null,
                ("Dimensional Crystal", "Quartz", 2), ("Gate Goblin", "Lime", 4), ("Vortex Matter", "Ash", 1)),
            StoryMapItem(5183, Wh, 4544),
            StoryHunt(5184, Wh, ClassType.Farm, null,
                ("Dimensional Crystal", "Sun Cartouche", 1), ("Dimensional Crystal", "Sky Cartouche", 1),
                ("Vortex Matter", "Star Cartouche", 1), ("Vortex Crystal", "Moon Cartouche", 1)),
            StoryMapItem(5185, Wh, 4545, 4),
            StoryHunt(5186, Wh, ClassType.Solo, null, ("Mehensi Serpent", "Mehen Slain", 1)),
            StoryMapItem(5187, Wh, 4546),
        };
        return RunCoordinatedStoryChain("STEP3B_DOT_PYRAMID", steps, isEnabled: () => !IsDoTQuestDone(7721));
    }

    // CoreSummer.Collector: Terrarium, Prehistoric, Future (1293-1348).
    private bool RunDoTCollector()
    {
        const string Te = "terrarium", Pr = "prehistoric", Fu = "future";
        CoordinatedStoryStep[] steps =
        {
            StoryMapItem(1293, Te, 586),
            StoryKill(1294, Te, "Dustbunny of Doom"),
            StoryMapItem(1295, Te, 587, 10),
            StoryMapItem(1296, Te, 588, 12),
            StoryKill(1297, Te, "Death on Wings"),
            StoryMapItems(1298, Te, 589, 590, 591, 592, 593),
            StoryMapItems(1299, Te, 593, 594, 595, 596, 604),
            StoryKill(1300, Te, "Death on Wings"),
            StoryHunt(1308, Te, ClassType.Farm, null,
                ("Doppleganger Of Fred", "Doppelganger Demolished!", 1), ("Doppleganger of Will", "Doppelganger Destroyed!", 1)),
            StoryMapItem(1309, Te, 604),
            StoryKill(1339, Pr, "Gigantosaurus", ClassType.Solo),
            StoryMapItem(1340, Pr, 630, 11),
            StoryKill(1341, Pr, "Gigantosaurus", ClassType.Solo),
            StoryMapItem(1342, Pr, 631, 4),
            StoryKill(1343, Pr, "Mother TerrorDOOMKill", ClassType.Solo),
            StoryKill(1344, Fu, "Alien Dino"),
            StoryMapItem(1345, Fu, 632, 2),
            StoryMapItem(1346, Fu, 633, 7),
            StoryHunt(1347, Fu, ClassType.Farm, null,
                ("Red-Eyed Alien", "Small Fragment Acquired", 5), ("Red-Eyed Alien", "Medium Piece Acquired", 5)),
            StoryHunt(1348, Fu, ClassType.Solo, null, ("The Collector", "Collector Vanquished", 1)),
        };
        return RunCoordinatedStoryChain("STEP3B_DOT_COLLECTOR", steps, isEnabled: () => !IsDoTQuestDone(7721));
    }

    // 7722 Dragon's Will
    private bool RunDoT7722()
    {
        const int Q = 7722;
        return RunDoTLevel(Q, 65)
            && RunDoTHunt(Q, "SLIME", "moonlab", "Slime Mold", "Unyielding Slime", 300, ClassType.Farm)
            && RunDoTHunt(Q, "VOID_DRAGON", "bosschallenge", "Mutated Void Dragon", "Omnipotent Cells", 20)
            // The official dodge class is only needed solo; the full Army composition kills it. A rank 10
            // Chaos Slayer (any variant) is still worn when owned, as CoreBots.KillArchFiendDragonLord does.
            && RunDoTHunt(Q, "ARCHFIEND_DRAGONLORD", "underlair", "ArchFiend DragonLord", "Dragon's Plasma", 20,
                beforeHunt: _ => TryEquipRank10ChaosSlayer())
            && RunDoTHunt(Q, "CHAOS_KRAKEN", "chaoskraken", "Chaos Kraken", "Chaotic Invertebrae", 20)
            && RunDoTHunt(Q, "DREAD_FANG", "towerofdoom9", "Dread Fang", "Cryostatic Essence", 20,
                beforeHunt: _ => Bot.Quests.UpdateQuest(9, 159))
            && RunDoTHunt(Q, "ULTRA_CHAOS_DRAGON", "castleroof", "Ultra Chaos Dragon", "Salvaged Chaos Dragon Biomass", 20)
            && RunDoTTurnIn(Q, true, "Dragon of Time Reaper", "Dragon of Time WingBlade");
    }

    // 7723 Burning Fates
    private bool RunDoT7723()
    {
        const int Q = 7723;
        return RunDoTLevel(Q, 70)
            && RunDoTHunt(Q, "FIRE_IMP", "volcano", "Fire Imp", "Fire Essence", 3000, ClassType.Farm, "r10", "Left")
            && RunDoTHunt(Q, "AKRILOTH", "charredplains", "Akriloth", "Akriloth's Flametongue", 100)
            && RunDoTHunt(Q, "ULTRA_PHEDRA", "ultraphedra", "Ultra Phedra", "Immortal Embers", 50)
            && RunDoTHunt(Q, "REAPER", "thevoid", "Reaper", "Ashes from the Void Realm", 50)
            && RunDoTTurnIn(Q, true, "Ascended Dragon of Time");
    }

    // 7724 Hero's Heartbeat (rewards the Dragon of Time class)
    private bool RunDoT7724()
    {
        CoreBots core = CoreBots.Instance;
        const int Q = 7724;
        return RunDoTLevel(Q, 75)
            && RunSoloOkStep("STEP3B_DOT_7724_BLADE_OF_AWE",
                () => IsDoTQuestDone(Q) || core.CheckInventory("Blade of Awe"),
                () =>
                {
                    SetClass(ClassType.Farm);
                    Farm.BladeofAweREP(6, true);
                })
            && RunDoTMysteriousEgg()
            && RunDoTFight(Q, "CONQUERED_PAST", "chaoslord", "*", ClassType.Boss,
                () => core.CheckInventory("Conquered Past"),
                () =>
                {
                    core.AddDrop("Conquered Past");
                    core.EnsureAccept(Q);
                    int chaosProgress = Bot.Flash.CallGameFunction<int>("world.getQuestValue", 182);
                    try
                    {
                        Bot.Quests.UpdateQuest(3880);
                        core.KillMonster("chaoslord", "r2", "Left", "*", "Conquered Past", isTemp: false);
                    }
                    finally
                    {
                        Bot.Quests.UpdateQuest(chaosProgress, 182);
                    }
                })
            && RunDoTHunt(Q, "SLUGBUTTER", "towerofdoom10", "Slugbutter", "Slugbutter Trophy", 100,
                beforeHunt: _ => Bot.Quests.UpdateQuest(10, 159))
            // Official script uses the dodge class only because it solos; the full Army composition kills it.
            && RunDoTHunt(Q, "ICEWING", "icewing", "Warlord Icewing", "Icewing's Laurel", 30)
            && RunDoTTurnIn(Q, true, "Ascended Dragon of Time Morph", "Ascended Dragon of Time Wings");
    }

    // MysteriousEgg.GetMysteriousEgg: the seven keys of the Deadly Dragons, then 6171. DoT 7724 uses the egg up;
    // Awescended (Hatch the Egg, 6914) needs a second one, with its own prefix and need.
    private bool RunDoTMysteriousEgg(string prefix = "STEP3B_DOT_EGG", Func<bool>? needed = null)
    {
        CoreBots core = CoreBots.Instance;
        const int EggQuest = 6171;
        bool Needed() => needed?.Invoke() ?? (!IsDoTQuestDone(7724) && !core.CheckInventory("Mysterious Egg"));

        bool Key(string step, string map, string monster, string key, string? cell = null, string? pad = null, Action<CoreBots>? before = null) =>
            RunCoordinatedHuntStep($"{prefix}_{step}", EggQuest, map, monster, key, 1, isTemp: false,
                role: ClassType.Boss, cell: cell, pad: pad, checkBankAlso: false, beforeHunt: before, isEnabled: Needed);

        return Key("PRIDE", "pride", "Valsarian", "Key of Pride", "r13", "Left")
            && Key("GLUTTONY", "gluttony", "Deflated Glutus", "Key of Gluttony", "Enter2", "Top")
            && Key("GREED", "greed", "Goregold", "Key of Greed", "r16", "Left")
            && RunDoTSlothKey(Needed, EggQuest, prefix)
            && Key("LUST", "lust", "Lascivia", "Key of Lust")
            && Key("ENVY", "maloth", "Maloth", "Key of Envy", before: _ => Bot.Quests.UpdateQuest(6000))
            && Key("WRATH", "wrath", "Gorgorath", "Key of Wrath")
            && RunCoordinatedTurnInStep($"{prefix}_TURNIN",
                () => !Needed(),
                () => !Needed(),
                () =>
                {
                    UnbankIfOwned("Key of Pride", "Key of Gluttony", "Key of Greed", "Key of Sloth", "Key of Lust", "Key of Envy", "Key of Wrath");
                    core.AddDrop("Mysterious Egg");
                    core.EnsureAccept(EggQuest);
                    core.EnsureComplete(EggQuest, 42497);
                    Bot.Wait.ForPickup("Mysterious Egg");
                });
    }
    // /sloth is quarantined: no one passes the gate without a Hazmat Suit (wiki, Lim's quest
    // "Protective Gear Required"). Core7DD.HazMatSuit gets the temp suit (quest 5944) and equips it
    // by packet, so every account (helpers too) takes one before the Phlegnn fight.
    private bool RunDoTSlothKey(Func<bool> eggNeeded, int eggQuest, string prefix)
    {
        CoreBots core = CoreBots.Instance;
        bool HasKey() => !eggNeeded() || core.CheckInventory("Key of Sloth");

        if (Army.AllPlayersSatisfy($"{prefix}_SLOTH_ALL_HAVE", HasKey))
            return !Bot.ShouldExit;

        return RunSoloOkStep($"{prefix}_SLOTH_HAZMAT",
                () => Bot.TempInv.Contains(40710),
                () => DD.HazMatSuit())
            && RunCoordinatedCombatStep($"{prefix}_SLOTH",
                HasKey,
                HasKey,
                "Phlegnn",
                ClassType.Boss,
                () =>
                {
                    core.AddDrop("Key of Sloth");
                    core.EnsureAccept(eggQuest);
                    DD.HazMatSuit();
                    core.HuntMonster("sloth", "Phlegnn", "Key of Sloth", isTemp: false);
                },
                targetMap: "sloth",
                beforeHelp: () => DD.HazMatSuit());
    }

    // CoreBots.KillArchFiendDragonLord prefers a rank 10 Chaos Slayer (any variant) for this boss.
    private void TryEquipRank10ChaosSlayer()
    {
        InventoryItem? chaosSlayer = Bot.Inventory?.Items.FirstOrDefault(i =>
            i != null
            && i.Category == ItemCategory.Class
            && i.Name?.StartsWith("Chaos Slayer", StringComparison.OrdinalIgnoreCase) == true
            && i.Quantity >= Rank10ClassPoints
        );
        if (chaosSlayer == null)
            return;

        if (!string.Equals(Bot.Player.CurrentClass?.Name, chaosSlayer.Name, StringComparison.OrdinalIgnoreCase))
        {
            LeaveCombatRoomForEquipmentChange();
            if (!EquipClassById(chaosSlayer.Name))
                return;
        }

        EnsureCombatEnhancementReady(chaosSlayer.Name, allowFullGearEnhance: true);
        Army.StartClassSkills(chaosSlayer.Name);
    }
    #endregion Step 3B: Dragon of Time chain (coordinated)

    private bool RunStep3BArchFiend()
    {
        CoreBots core = CoreBots.Instance;
        bool HasArchFiend() => core.CheckInventory("ArchFiend", 1, toInv: false);

        // All accounts (including helpers) need 50 Bone Dust in inventory to enter /tercessuinotlim.
        if (
            !RunCoordinatedCombatStep(
                "STEP3B_AF_BONE_DUST",
                () => HasArchFiend() || core.CheckInventory("Bone Dust", 50, toInv: false),
                () => HasArchFiend() || core.CheckInventory("Bone Dust", 50, toInv: false),
                "*",
                ClassType.Farm,
                () =>
                {
                    if (HasArchFiend() || core.CheckInventory("Bone Dust", 50))
                        return;
                    core.HuntMonster("battleunderb", "Skeleton Warrior", "Bone Dust", 50, isTemp: false);
                },
                targetMap: "battleunderb"
            )
        )
            return false;

        // ArchFiend.GetArchfiend used to run as one per-account doWork (same drift as DoT, 2026-11-30).
        // Void Promotion (8476, rewards the Abyssal Contract that merges into ArchFiend) is split into synced steps; the Nation currency farms keep the
        // official multi-method logic but run as group farms (they kill Escherion, Vath, Hydra,
        // Taro and the Void Aura bosses), shop buys run per account.
        if (!Army.AllPlayersSatisfy("STEP3B_AF_ALL_HAVE", HasArchFiend))
        {
            ApplyArmyRoomSettings();
            if (!RunStep3BArchFiendChain())
                return false;
        }
        else if (!Army.SyncArmy("STEP3B_AF_CLASS_SKIP"))
            return false;

        RankUpClassForArmy("ArchFiend");
        return !Bot.ShouldExit;
    }

    #region Step 3B: ArchFiend chain (coordinated)
    // Official currency farm run by every account still missing the item, in the shared Army
    // room (same maps and cells), finished accounts help. targetMap (when the farm runs in one known
    // map) splits the Army by that map's real room cap, e.g. /hydrachallenge (6) -> 4 + 3.
    private bool RunGroupFarmStep(string objectiveName, ClassType role, Func<bool> isDone, Action work, string? targetMap = null) =>
        RunCoordinatedCombatStep(
            objectiveName,
            isDone,
            isDone,
            "*",
            role,
            () =>
            {
                if (!isDone())
                    work();
            },
            targetMap: targetMap
        );

    // Map of the Supplies farm when it runs at the Hydras (option on), else null (official multi-map farm).
    private static string? HydraSuppliesMap => Bot.Config?.Get<bool>("SuppliesViaHydra") != false ? "hydrachallenge" : null;

    // User rule (2026-11-30): wherever Supplies to Spin the Wheel of Chance is farmed, use the Hydra room
    // (/hydrachallenge h90: 3 Hydra Heads, all drop Relic of Chaos), far faster with the whole Army.
    // The Nation farms call Supplies without that option, so Supplies runs first with HydraChallenge;
    // the official farm then only covers what is still missing.
    // Option "SuppliesViaHydra" (default on) turns it off.
    private static void FarmNationViaHydraSupplies(string item, int quant, bool returnItem, Action officialFarm)
    {
        if (Bot.Config?.Get<bool>("SuppliesViaHydra") != false)
            Nation.Supplies(item, quant, ReturnItem: returnItem ? item : null, HydraChallenge: true);
        officialFarm();
    }

    private bool RunStep3BArchFiendChain()
    {
        CoreBots core = CoreBots.Instance;
        const int ContractQuest = 8476;
        bool HasArchFiend() => core.CheckInventory("ArchFiend", 1, toInv: false);
        bool HasContract() => HasArchFiend() || core.CheckInventory("Abyssal Contract");
        bool NeedsAbyssalStar() => !HasContract() && !core.CheckInventory("Abyssal Star");
        bool NeedsBloodStar() => !HasContract() && !core.CheckInventory("Blood Star of the Archfiend");
        bool Has(string item, int quant) => core.CheckInventory(item, quant);

        void Accept()
        {
            core.AddDrop(Nation.bagDrops);
            core.AddDrop("Abyssal Contract");
            core.EnsureAccept(ContractQuest);
        }

        bool Buy(string step, Func<bool> isDone, Action buy) =>
            RunSoloOkStep($"STEP3B_AF_{step}", isDone, () =>
            {
                Accept();
                buy();
            });

        bool GroupFarm(string step, ClassType role, Func<bool> isDone, Action farm, string? targetMap = null) =>
            RunGroupFarmStep($"STEP3B_AF_{step}", role, isDone, () =>
            {
                Accept();
                farm();
            }, targetMap);

        bool Fight(string step, string map, string monster, string item) =>
            RunCoordinatedHuntStep($"STEP3B_AF_{step}", ContractQuest, map, monster, item, 1, isTemp: false,
                role: ClassType.Boss, checkBankAlso: false, beforeHunt: _ => core.AddDrop(Nation.bagDrops),
                isEnabled: () => !HasContract());

        return RunSoloOkStep("STEP3B_AF_LEVEL_50",
                () => HasContract() || Bot.Player.Level >= 50,
                () =>
                {
                    SetClass(ClassType.Farm);
                    Farm.Experience(50);
                })
            && GroupFarm("UNI13", ClassType.Farm,
                () => HasContract() || Has(Nation.Uni(13), 3),
                () => FarmNationViaHydraSupplies(Nation.Uni(13), 3, false, () => Nation.FarmUni13(3)),
                HydraSuppliesMap)
            && Buy("PINK_STAR_BUY",
                () => HasContract() || core.CheckInventory("Pink Star Diamond of Nulgath"),
                () => Adv.BuyItem("tercessuinotlim", 1951, "Pink Star Diamond of Nulgath"))
            && Fight("MERCUTIO", "mercutio", "Mercutio", "Immortal Joe's Black Star")
            // Abyssal Star (only when missing): Dark Crystal Shard, Tainted Gem, Gem of Nulgath, /evilwarnul shop.
            && GroupFarm("DARK_CRYSTAL_SHARD", ClassType.Boss,
                () => !NeedsAbyssalStar() || Has("Dark Crystal Shard", 200),
                () => FarmNationViaHydraSupplies("Dark Crystal Shard", 200, true, () => Nation.FarmDarkCrystalShard(200)),
                HydraSuppliesMap)
            && GroupFarm("TAINTED_GEM", ClassType.Farm,
                () => !NeedsAbyssalStar() || Has("Tainted Gem", 300),
                () => FarmNationViaHydraSupplies("Tainted Gem", 300, true, () => Nation.FarmTaintedGem(300)),
                HydraSuppliesMap)
            && GroupFarm("GEM_OF_NULGATH", ClassType.Farm,
                () => !NeedsAbyssalStar() || Has("Gem of Nulgath", 200),
                () => FarmNationViaHydraSupplies("Gem of Nulgath", 200, true, () => Nation.FarmGemofNulgath(200)),
                HydraSuppliesMap)
            && Buy("ABYSSAL_STAR_BUY",
                () => !NeedsAbyssalStar(),
                () => core.BuyItem("evilwarnul", 456, "Abyssal Star"))
            && Buy("GOLD_STAR_BUY",
                () => HasContract() || core.CheckInventory("Gold Star of Avarice"),
                () => Adv.BuyItem("tercessuinotlim", 1951, "Gold Star of Avarice"))
            // Blood Star of the Archfiend (only when missing): Blood Gems, Totems, Void Auras, Favor, /shadowblast shop.
            && GroupFarm("BLOOD_GEM", ClassType.Boss,
                () => !NeedsBloodStar() || Has("Blood Gem of the Archfiend", 20),
                () => Nation.FarmBloodGem(20))
            && GroupFarm("TOTEM", ClassType.Boss,
                () => !NeedsBloodStar() || Has("Totem of Nulgath", 8),
                () => Nation.FarmTotemofNulgath(8))
            && GroupFarm("VOID_AURAS", ClassType.Boss,
                () => !NeedsBloodStar() || Has("Void Aura", 2),
                () =>
                {
                    if (!core.CheckInventory("Sepulchure's DoomKnight Armor"))
                        NSoD.RetrieveVoidAuras(2);
                    else
                        NSoD.VoidAuras(2);
                })
            && GroupFarm("ARCHFIEND_FAVOR", ClassType.Farm,
                () => !NeedsBloodStar() || Has("Archfiend's Favor", 999),
                () => Nation.ApprovalAndFavor(0, 999))
            && Buy("BLOOD_STAR_BUY",
                () => !NeedsBloodStar(),
                () => core.BuyItem("shadowblast", 1206, "Blood Star of the Archfiend"))
            && Fight("DIRTLICKER", "fiendshard", "Dirtlicker", "Dirtlicker Demoted")
            && RunCoordinatedTurnInStep("STEP3B_AF_CONTRACT_TURNIN",
                HasContract,
                HasContract,
                () =>
                {
                    Accept();
                    UnbankIfOwned("Unidentified 13", "Pink Star Diamond of Nulgath", "Immortal Joe's Black Star",
                        "Abyssal Star", "Gold Star of Avarice", "Blood Star of the Archfiend", "Dirtlicker Demoted");
                    core.EnsureComplete(ContractQuest);
                    Bot.Wait.ForPickup("Abyssal Contract");
                })
            && RunSoloOkStep("STEP3B_AF_CLASS_BUY",
                HasArchFiend,
                () => core.BuyItem("tercessuinotlim", 695, 18894, shopItemID: 1925));
    }
    #endregion Step 3B: ArchFiend chain (coordinated)

    private bool RunStep3BYamiNoRonin()
    {
        // By class ID (as CoreYnR): "Yami no Ronin" is also a cosmetic armor (53863) that a name check matches.
        bool HasYnR() => HasClassInInventory(53841);

        // The scrolls used to run as two per-account doWorks (CoreYnR); now synced steps (2026-11-30).
        if (!Army.AllPlayersSatisfy("STEP3B_YNR_ALL_HAVE", HasYnR))
        {
            ApplyArmyRoomSettings();
            if (!RunStep3BYnRChain())
                return false;
        }
        else if (!Army.SyncArmy("STEP3B_YNR_SKIP"))
            return false;

        RankUpClassForArmy("Yami no Ronin");
        return !Bot.ShouldExit;
    }

    #region Step 3B: Yami no Ronin chain (coordinated)
    // CoreYnR: Yami no Ronin (7408) = Blademaster Sword Scroll + Yokai Sword Scroll.
    private bool RunStep3BYnRChain()
    {
        CoreBots core = CoreBots.Instance;
        bool HasYnR() => HasClassInInventory(53841);
        bool HasBMScroll() => HasYnR() || core.CheckInventory("Blademaster Sword Scroll", toInv: false);
        bool HasYokaiScroll() => HasYnR() || core.CheckInventory("Yokai Sword Scroll", toInv: false);
        // Route per account, exactly as CoreYnR.BlademasterSwordScroll decides (it ignores its nonLegion argument):
        // Fail to the King (793) done -> The Path to Power (7443), else Legion Sword Training (7410).
        bool IsLegion() => core.isCompletedBefore(793, log: false);
        int BMQuest() => IsLegion() ? 7443 : 7410;
        bool NeedsLegionBM() => !HasBMScroll() && IsLegion();
        bool NeedsNonLegionBM() => !HasBMScroll() && !IsLegion();
        // 7445 requires "Shadow Katana Blade" (QuestData.json); CoreYnR checks "Shadow Blade Katana", a name
        // that does not exist, so it re-forged the katana every time.
        bool NeedsKatana() => !HasYokaiScroll() && !core.CheckInventory("Shadow Katana Blade");
        bool NeedsFoldedSteel() => NeedsKatana() && !core.CheckInventory("Folded Steel");

        bool Hunt(string step, int questId, Func<int>? questOf, string map, string monster, string item, int quant,
            ClassType role, Func<bool> needed, string? cell = null, string? pad = null) =>
            RunCoordinatedHuntStep($"STEP3B_YNR_{step}", questId, map, monster, item, quant, isTemp: false,
                role: role, cell: cell, pad: pad, acceptQuest: questOf == null, checkBankAlso: false,
                beforeHunt: questOf == null ? null : c => c.EnsureAccept(questOf()), isEnabled: needed);

        bool GroupFarm(string step, ClassType role, Func<bool> isDone, Action farm) =>
            RunGroupFarmStep($"STEP3B_YNR_{step}", role, isDone, farm);

        return RunCoordinatedStoryChain("STEP3B_YNR_DARKALLY", DarkAllySteps(),
                isEnabled: () => !HasYnR() && !core.isCompletedBefore(7428, log: false))
            // Blademaster Sword Scroll. Official uses the dodge class for the Lich Lord only because it solos.
            && Hunt("BM_SAPPHIRE_ORB_LEGION", 0, BMQuest, "frozenlair", "Legion Lich Lord", "Sapphire Orb", 13, ClassType.Boss,
                NeedsLegionBM, "r3", "Left")
            && Hunt("BM_SAPPHIRE_ORB", 0, BMQuest, "frozenlair", "Legion Lich Lord", "Sapphire Orb", 26, ClassType.Boss,
                NeedsNonLegionBM, "r3", "Left")
            && Hunt("BM_AEACUS_LEGION", 0, BMQuest, "judgement", "Ultra Aeacus", "Aeacus Empowered", 50, ClassType.Boss,
                NeedsLegionBM, "r10a", "Spawn")
            && Hunt("BM_AEACUS", 0, BMQuest, "judgement", "Ultra Aeacus", "Aeacus Empowered", 100, ClassType.Boss,
                NeedsNonLegionBM, "r10a", "Spawn")
            && GroupFarm("BM_LEGION_TOKENS", ClassType.Farm,
                () => !NeedsLegionBM() || core.CheckInventory("Legion Token", 17500),
                () =>
                {
                    core.EnsureAccept(7443);
                    Legion.FarmLegionToken(17500);
                })
            && RunSoloOkStep("STEP3B_YNR_BM_MEDITATION",
                () => !NeedsLegionBM() || core.CheckInventory("Meditation"),
                () => FarmMeditationForBlademasterScroll(core))
            && Hunt("BM_TRAITORS_TRACT", 7410, null, "darkally", "Underfiend", "Traitor's Tract", 250, ClassType.Boss, NeedsNonLegionBM)
            && Hunt("BM_OGRE_TITAN", 7410, null, "shadowsong", "Oh'Garr", "Ogre Titan's Resonance", 250, ClassType.Boss, NeedsNonLegionBM)
            && Hunt("BM_SHADOW_DRAGONLORD", 7410, null, "shadowgrove", "Titan Shadow Dragonlord", "Shadow Dragonlord's Shroud", 250,
                ClassType.Boss, NeedsNonLegionBM)
            && Hunt("BM_DISCIPLINE", 7410, null, "evilwardage", "Blade Master", "Discipline", 1, ClassType.Solo, NeedsNonLegionBM)
            // Dage PvP: each account in its own room (see RunDagePvPInOwnRoom).
            && RunSoloOkStep("STEP3B_YNR_BM_DAGE_PVP",
                () => !NeedsNonLegionBM() || HasDagePvPRewards(400, 50, 1000),
                () =>
                {
                    core.EnsureAccept(7410);
                    RunDagePvPInOwnRoom(400, 50, 1000);
                })
            && RunCoordinatedTurnInStep("STEP3B_YNR_BM_TURNIN",
                HasBMScroll,
                HasBMScroll,
                () =>
                {
                    int quest = BMQuest();
                    Quest? data = TryLoadQuest(quest);
                    if (data?.Requirements != null)
                        UnbankIfOwned(data.Requirements.Select(r => r.Name).ToArray());
                    core.AddDrop("Blademaster Sword Scroll");
                    core.EnsureAccept(quest);
                    core.EnsureComplete(quest);
                    Bot.Wait.ForPickup("Blademaster Sword Scroll");
                })
            // Yokai Sword Scroll (7445): Orochi scales, Darkened Essence, Oni Skull Charm, Shadow Katana Blade.
            && Hunt("YOKAI_OROCHI_SCALES", 7445, null, "shadowfortress", "*", "Perfect Orochi Scales", 888, ClassType.Farm,
                () => !HasYokaiScroll(), "r12", "Top")
            && Hunt("YOKAI_DARKENED_ESSENCE", 7445, null, "shadowrealmpast", "*", "Darkened Essence", 600, ClassType.Farm,
                () => !HasYokaiScroll(), "Enter", "Spawn")
            && RunSoloOkStep("STEP3B_YNR_YOKAI_ONI_CHARM_BUY",
                () => HasYokaiScroll() || core.CheckInventory("Oni Skull Charm"),
                () => Adv.BuyItem("akiba", 131, "Oni Skull Charm"))
            // Shadow Katana Blade: 10 Yami, Folded Steel (7444), 15 Platinum Paragon Medals, /underworld shop.
            && GroupFarm("KATANA_YAMI", ClassType.Farm,
                () => !NeedsKatana() || core.CheckInventory("Yami", 10),
                () => YnR.Yami(10))
            && Hunt("FOLDED_ETERNITY_FLAME", 7444, null, "fotia", "Amia the Cult Leader", "Eternity Flame", 1, ClassType.Boss, NeedsFoldedSteel)
            && Hunt("FOLDED_KATANA_BLUEPRINT", 7444, null, "shadowfortress", "Jaaku", "Shadow Katana Blueprint", 1, ClassType.Boss,
                NeedsFoldedSteel)
            && GroupFarm("FOLDED_OBSIDIAN_ROCK", ClassType.Farm,
                () => !NeedsFoldedSteel() || core.CheckInventory("Obsidian Rock", 108),
                () =>
                {
                    if (!IsLegion())
                        Legion.ObsidianRock(108);
                    else
                    {
                        Legion.SoulForgeHammer();
                        Legion.FarmLegionToken(220);
                        core.BuyItem("underworld", 577, "Obsidian Rock", 108);
                    }
                })
            && GroupFarm("FOLDED_FLAME_FORGED_METAL", ClassType.Boss,
                () => !NeedsFoldedSteel() || core.CheckInventory("Flame-Forged Metal", 13),
                () => YnR.FlameForgedMetal(13))
            && Hunt("FOLDED_WEAPON_IMPRINT", 7444, null, "doomvaultb", "Undead Raxgore", "Weapon Imprint", 15, ClassType.Boss,
                NeedsFoldedSteel, "r26", "Left")
            && RunCoordinatedTurnInStep("STEP3B_YNR_FOLDED_STEEL_TURNIN",
                () => !NeedsFoldedSteel(),
                () => !NeedsFoldedSteel(),
                () =>
                {
                    UnbankIfOwned("Flame-Forged Metal", "Obsidian Rock", "Eternity Flame", "Weapon Imprint", "Shadow Katana Blueprint");
                    core.AddDrop("Folded Steel");
                    core.EnsureAccept(7444);
                    core.EnsureComplete(7444);
                    Bot.Wait.ForPickup("Folded Steel");
                })
            && RunSoloOkStep("STEP3B_YNR_KATANA_BUY",
                () => !NeedsKatana(),
                () =>
                {
                    Adv.BuyItem("underworld", 238, "Platinum Paragon Medal", 15);
                    Adv.BuyItem("underworld", 577, "Shadow Katana Blade", 1);
                })
            && RunCoordinatedTurnInStep("STEP3B_YNR_YOKAI_TURNIN",
                HasYokaiScroll,
                HasYokaiScroll,
                () =>
                {
                    UnbankIfOwned("Shadow Katana Blade", "Perfect Orochi Scales", "Oni Skull Charm", "Darkened Essence");
                    core.AddDrop("Yami no Ronin Katana", "Yokai Sword Scroll");
                    core.EnsureAccept(7445);
                    core.EnsureComplete(7445);
                    Bot.Wait.ForPickup("Yokai Sword Scroll");
                })
            && RunCoordinatedTurnInStep("STEP3B_YNR_TURNIN",
                HasYnR,
                HasYnR,
                () =>
                {
                    core.AddDrop("Yami no Ronin");
                    core.EnsureAccept(7408);
                    core.Unbank("Blademaster Sword Scroll", "Yokai Sword Scroll");
                    core.EnsureComplete(7408);
                    Bot.Wait.ForPickup("Yami no Ronin");
                });
    }

    private static bool HasDagePvPRewards(int trophies, int techniques, int scrolls)
    {
        CoreBots core = CoreBots.Instance;
        return core.CheckInventory("Legion Combat Trophy", trophies)
            && core.CheckInventory("Technique Observed", techniques)
            && core.CheckInventory("Sword Scroll Fragment", scrolls);
    }

    // Same routine as CoreLegion.DagePvP, but in a room of its own: the official one always joins
    // "dagepvp-999999", so the whole Army would land in one PvP room and on the wrong teams. User rule:
    // every account needs an independent room no other account uses. Rooms sit past the subgroup
    // (0-6) and overflow (10-17) offsets of the Army room number.
    private const int DagePvPRoomBaseOffset = 40;

    private void RunDagePvPInOwnRoom(int trophyQuant, int techniqueQuant, int scrollQuant)
    {
        CoreBots core = CoreBots.Instance;
        if (HasDagePvPRewards(trophyQuant, techniqueQuant, scrollQuant))
            return;

        int room = ComputeArmyRoomNumber(DagePvPRoomBaseOffset + Math.Max(1, GetLocalPlayerNumber())) ?? 0;
        string pvpRoom = room > 0 ? $"dagepvp-{room}" : "dagepvp-999999";
        bool canSoloBoss = core.CBOBool("PvP_SoloPvPBoss", out bool _);
        core.AddDrop("Legion Combat Trophy", "Technique Observed", "Sword Scroll Fragment");
        core.EquipClass(ClassType.Solo);
        core.Logger($"Dage PvP in own room '{pvpRoom}'.");

        void LeavePvP()
        {
            while (!Bot.ShouldExit && Bot.Map.Name != "battleon")
            {
                if (!Bot.Player.Alive)
                    Bot.Wait.ForTrue(() => Bot.Player.Alive, 100);
                Bot.Combat.CancelTarget();
                Bot.Wait.ForCombatExit();
                Bot.Map.Join("battleon-999999");
                Bot.Wait.ForMapLoad("battleon");
                core.Sleep(1500);
            }
        }

        bool DiedOrReset() => !Bot.Player.Alive || Bot.Player.Cell == "Enter0";

        while (!Bot.ShouldExit && !HasDagePvPRewards(trophyQuant, techniqueQuant, scrollQuant))
        {
            core.FarmingLogger("Legion Combat Trophy", trophyQuant);
            core.FarmingLogger("Technique Observed", techniqueQuant);
            core.FarmingLogger("Sword Scroll Fragment", scrollQuant);
            core.Join(pvpRoom, "Enter0", "Spawn");

            core.PvPMove(1, "r2", 475, 269);
            core.PvPMove(4, "r4", 963, 351);
            core.PvPMove(7, "r5", 843, 189);
            core.PvPMove(9, "r6", 937, 389);

            if (scrollQuant > 0 && !core.CheckInventory("Sword Scroll Fragment", scrollQuant))
            {
                core.PvPMove(11, "r7", 513, 286);
                core.PvPMove(15, "r10", 832, 347);
                core.PVPKilling();
                if (DiedOrReset())
                {
                    LeavePvP();
                    continue;
                }
                core.PvPMove(20, "r11", 943, 391);
                core.PVPKilling();
                if (DiedOrReset())
                {
                    LeavePvP();
                    continue;
                }
                core.PvPMove(21, "r10", 9, 397);
                core.PvPMove(19, "r7", 7, 392);
                core.PvPMove(14, "r6", 482, 483);
            }

            if (core.CheckInventory("Legion Combat Trophy", trophyQuant) && core.CheckInventory("Technique Observed", techniqueQuant))
            {
                LeavePvP();
                continue;
            }

            bool died = false;
            foreach ((int mtcid, string cell, int x, int y) in new[] { (12, "r12", 758, 338), (23, "r13", 933, 394), (25, "r14", 846, 181) })
            {
                core.PvPMove(mtcid, cell, x, y);
                if (!canSoloBoss)
                    core.PVPKilling();
                if (DiedOrReset())
                {
                    died = true;
                    break;
                }
            }
            if (died)
            {
                LeavePvP();
                continue;
            }

            core.PvPMove(28, "r15", 941, 348);
            int startTrophy = Bot.Inventory.GetQuantity("Legion Combat Trophy");
            int startTechnique = Bot.Inventory.GetQuantity("Technique Observed");
            int startScroll = Bot.Inventory.GetQuantity("Sword Scroll Fragment");
            Bot.Kill.Monster(27);
            if (!DiedOrReset())
            {
                Bot.Wait.ForDrop("Legion Combat Trophy", 40);
                Bot.Wait.ForPickup("Legion Combat Trophy");
                Bot.Wait.ForTrue(
                    () => Bot.Inventory.GetQuantity("Legion Combat Trophy") > startTrophy
                        || Bot.Inventory.GetQuantity("Technique Observed") > startTechnique
                        || Bot.Inventory.GetQuantity("Sword Scroll Fragment") > startScroll,
                    60
                );
            }
            LeavePvP();
        }

        if (Bot.Map.Name == "dagepvp")
            core.Join("Battleon-99999");
    }

    // CoreYnR's Meditation pick (7411-7414): the BladeMaster/SwordMaster class this account owns, ranked up, then 1 Bone Sigil.
    private void FarmMeditationForBlademasterScroll(CoreBots core)
    {
        core.AddDrop("Meditation");
        int questId;
        if (core.CheckInventory(22933))
        {
            questId = 7412;
            Adv.RankUpClass("BladeMaster");
        }
        else if (core.CheckInventory(22859))
        {
            questId = 7411;
            Adv.RankUpClass("BladeMaster");
        }
        else if (core.CheckInventory(53836))
        {
            questId = 7413;
            Adv.RankUpClass("SwordMaster");
        }
        else
        {
            if (!core.CheckInventory("SwordMaster"))
                SM.GetSwordMaster();
            questId = 7414;
            Adv.RankUpClass("SwordMaster");
        }

        SetClass(ClassType.Solo);
        core.EnsureAccept(questId);
        Legion.BoneSigil(1);
        core.EnsureComplete(questId);
        Bot.Wait.ForPickup("Meditation");
    }

    // /darkally story (7419-7428), required for Yami (7409). Shared by Praxis (3A) and Yami no Ronin (3B).
    private CoordinatedStoryStep[] DarkAllySteps()
    {
        CoreBots core = CoreBots.Instance;
        return new CoordinatedStoryStep[]
        {
            new(
                7419,
                "darkally",
                "Shadow",
                () =>
                {
                    Story.MapItemQuest(7419, "darkally", 7179, 6);
                    core.KillMonster("darkally", "r2", "Left", "Shadow", "Shadow Destroyed", 10, log: false);
                    core.EnsureComplete(7419);
                }
            ),
            new(
                7420,
                "darkally",
                "Underworld Golem",
                () =>
                {
                    core.EnsureAccept(7420);
                    core.HuntMonster("darkally", "Underworld Golem", "Underworld Granite", 8, log: false);
                    core.HuntMonster("darkally", "Underworld Golem", "Underworld Diamond", 8, log: false);
                    core.EnsureComplete(7420);
                }
            ),
            new(
                7421,
                "darkally",
                "*",
                () =>
                {
                    Story.MapItemQuest(7421, "darkally", 7180, 1);
                    Story.MapItemQuest(7421, "darkally", 7181, 8);
                }
            ),
            new(
                7422,
                "darkally",
                "Dark Makai",
                () =>
                {
                    core.EnsureAccept(7422);
                    core.Join("darkally", "r2", "Left");
                    while (!Bot.ShouldExit && !core.CheckInventory(53855, 10))
                        core.KillMonster("darkally", "r2", "Left", "Dark Makai", log: false);
                    core.EnsureComplete(7422);
                }
            ),
            new(
                7423,
                "darkally",
                "*",
                () =>
                {
                    core.EnsureAccept(7423);
                    core.KillMonster("darkally", "r2", "Left", 4452, "Shredded Shadow", 9, log: false);
                    core.EnsureComplete(7423);
                }
            ),
            new(
                7424,
                "darkally",
                "Legion Defector",
                () =>
                {
                    core.EnsureAccept(7424);
                    core.HuntMonster("darkally", "Legion Defector", "Defectors Slain", 10, log: false);
                    core.HuntMonster("darkally", "Legion Defector", "Legion Soul", 5, log: false);
                    core.EnsureComplete(7424);
                }
            ),
            new(
                7425,
                "darkally",
                "Frozen Pyromancer",
                () => Story.KillQuest(7425, "darkally", "Frozen Pyromancer"),
                ClassType.Solo
            ),
            new(
                7426,
                "darkally",
                "Underworld Golem",
                () => Story.KillQuest(7426, "darkally", "Underworld Golem")
            ),
            new(7427, "darkally", "*", () => Story.MapItemQuest(7427, "darkally", 7182, 1)),
            new(
                7428,
                "darkally",
                "Underfiend",
                () => Story.KillQuest(7428, "darkally", "Underfiend"),
                ClassType.Solo
            ),
        };
    }

    #endregion Step 3B: Yami no Ronin chain (coordinated)
    #endregion Step 3B: Level 80 Progression

    #region Step 3C: Level 90 Progression (Verus DoomKnight & Forge Capes)
    /// <summary>
    /// Step 3C: Level 90 Progression.
    /// - Level 90 + Enhance + Best Boost Gear
    /// - Dailies: LoO (7156-7165), Dage's Scroll Fragment (3596)
    /// - Verus DoomKnight (Rank 10 Evil + coordinated /terminatemple questline + Rank 10)
    /// - Forge Capes (Blacksmithing Rank 9 + Good Rank 10 + Absolution -> Vainglory -> Avarice -> Penitence -> Lament)
    /// </summary>
    public bool RunStep3C()
    {
        CoreBots core = CoreBots.Instance;
        core.Logger("Step 3C: Starting Level 90 Progression (Verus DoomKnight & Forge Capes)...");

        if (!Army.SyncArmy("STEP3C_90_START"))
            return false;

        if (!RunBracketLevelAndEnhance("STEP3C_LEVEL_90", 90))
            return false;

        EnsureBestStaticBoostGearEquipped();

        if (!RunLordOfOrderProgression("STEP3C"))
            return false;

        BankQuestExtras(7156, "Lord of Order");

        if (!RunDagesScrollFragmentDaily())
            return false;

        // Before VDK too: VDK farms in /terminatemple and /seavoice, which this story opens.
        if (!RunStep3CAgeOfRuinStory())
            return false;

        if (!RunStep3CVerusDoomKnight())
            return false;

        if (!RunStep3CForgeCapes())
            return false;

        if (!RunStep3CScionOfFlames())
            return false;

        if (!RunStep3CLibertaAeterna())
            return false;

        if (!RunStep3CKathoolAdept())
            return false;

        EnsureBestStaticBoostGearEquipped();
        _syncedClassType = ClassType.None;
        SetClass(rankUpIfNeeded: false);

        if (!Army.SyncArmy("STEP3C_90_END"))
            return false;

        core.Logger("Step 3C: Level 90 Progression completed.");
        return !Bot.ShouldExit;
    }

    private bool RunStep3CVerusDoomKnight()
    {
        CoreBots core = CoreBots.Instance;
        bool HasVDK() => core.CheckInventory("Verus DoomKnight", 1, toInv: false);

        if (
            !RunCooperativeObjective(
                "STEP3C_VDK_EVIL_REP_10",
                () => HasVDK() || Farm.FactionRank("Evil") >= 10,
                () =>
                {
                    if (HasVDK() || Farm.FactionRank("Evil") >= 10)
                        return;

                    PrepareCombatLoadoutForArmy(ClassType.Farm);
                    Farm.EvilREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm);
                },
                prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Farm)
            )
            || !RunStep3CVDKChain(core, HasVDK)
        )
            return false;

        RankUpClassForArmy("Verus DoomKnight");
        return !Bot.ShouldExit;
    }

    #region Step 3C: Verus DoomKnight chain (coordinated)
    // VerusDoomKnightClass.GetClass split into Army steps (user, 2026-12-01). QuestData.json: every requirement is
    // permanent and stacks to the amount asked, so each item is its own step and each quest is turned in together.
    // Bosses: Army composition, together. Mob farms, gold and shop buys: each account, helpers join.
    // Old story bosses (Doomwood zombies, Mysterious Dungeon, ADK's LoC lords) are trivial at level 80, so those
    // official chains run per account (user rule: solo only for mundane work or really easy bosses).
    private bool RunStep3CVDKChain(CoreBots core, Func<bool> HasVDK)
    {
        bool QuestDone(int questId) => HasVDK() || core.isCompletedBefore(questId, log: false);
        bool Has(string item, int quant = 1) => HasVDK() || core.CheckInventory(item, quant, toInv: false);
        bool Need9414() => !QuestDone(9414);

        if (Army.AllPlayersSatisfy("STEP3C_VDK_ALL_DONE", HasVDK))
            return !Bot.ShouldExit;

        bool Fight(string step, string map, string helpMonster, Func<bool> done, Action work,
            ClassType role = ClassType.Boss, Action? beforeHelp = null) =>
            RunCoordinatedCombatStep($"STEP3C_VDK_{step}", done, done, helpMonster, role,
                () =>
                {
                    if (!done())
                        work();
                },
                targetMap: map, beforeHelp: beforeHelp);

        // Boss drop for questId (accepted first; updateQuest replays the official Bot.Quests.UpdateQuest).
        bool Hunt(string step, Func<bool> skip, int questId, string map, string monster, string item, int quant,
            int updateQuest = 0) =>
            Fight(step, map, monster, () => skip() || Has(item, quant), () =>
            {
                if (updateQuest > 0)
                    Bot.Quests.UpdateQuest(updateQuest);
                core.EnsureAccept(questId);
                core.AddDrop(item);
                core.HuntMonster(map, monster, item, quant, isTemp: false);
            });

        // Same, for the official HuntMonsterMapID calls (monster names from the SkuaSim collector in comments).
        bool HuntId(string step, Func<bool> skip, int questId, string map, int monsterMapId, string item, int quant,
            Action? before = null) =>
            Fight(step, map, "*", () => skip() || Has(item, quant), () =>
            {
                before?.Invoke();
                core.EnsureAccept(questId);
                core.AddDrop(item);
                core.HuntMonsterMapID(map, monsterMapId, item, quant, isTemp: false);
            });

        bool Solo(string step, Func<bool> done, Action work) => RunSoloOkStep($"STEP3C_VDK_{step}", done, work);

        bool FarmMob(string step, Func<bool> skip, int questId, string map, string monster, string item, int quant) =>
            Solo(step, () => skip() || Has(item, quant), () =>
            {
                SetClass(ClassType.Farm);
                core.EnsureAccept(questId);
                core.AddDrop(item);
                core.HuntMonster(map, monster, item, quant, isTemp: false);
            });

        bool TurnIn(int questId, int rewardId = -1, Func<bool>? done = null) =>
            RunCoordinatedTurnInStep($"STEP3C_VDK_{questId}_TURNIN",
                done ?? (() => QuestDone(questId)),
                done ?? (() => QuestDone(questId)),
                () =>
                {
                    Quest? data = TryLoadQuest(questId);
                    if (data?.Requirements != null)
                        UnbankIfOwned(data.Requirements.Select(r => r.Name).ToArray());
                    core.EnsureAccept(questId);
                    core.EnsureComplete(questId, rewardId);
                    Bot.Wait.ForPickup("*");
                });

        Func<bool> Q(int questId) => () => QuestDone(questId);

        bool Level80 = Solo("LEVEL_80", () => HasVDK() || Bot.Player.Level >= 80, () =>
        {
            EnsureBestStaticBoostGearEquipped(BoostObjective.Exp);
            SetClass(ClassType.Farm);
            Farm.Experience(80);
            EnsureBestStaticBoostGearEquipped(BoostObjective.Balanced);
        });
        if (!Level80)
            return false;

        // 9411 Body, Soul and Domination.
        if (!(Hunt("9411_FEARS_BONES", Q(9411), 9411, "underrealm", "Fear", "Fear's Bones", 13)
            && Hunt("9411_GRAY_MATTER", Q(9411), 9411, "brainmeat", "Brain Matter", "Gray Matter", 13)
            && Hunt("9411_TITANIC_SPINE", Q(9411), 9411, "titanattack", "Titanic DoomKnight", "Titanic Spine", 13,
                updateQuest: 8777)
            && HuntId("9411_DK_PLATING", Q(9411), 9411, "valleyofdoom", 25, "Doom Knight Plating", 13)
            && TurnIn(9411)))
            return false;

        // 9412 Of the Same Cloak. necrodungeon 47 = Dracolich Head 4, stonewooddeep 16 = Sir Kut.
        if (!(HuntId("9412_MASK_OF_THE_SKULLS", Q(9412), 9412, "necrodungeon", 47, "The Mask of the Skulls", 1)
            && Hunt("9412_WORSHIPPER_BLADE", Q(9412), 9412, "lumafortress", "Corrupted Luma",
                "Doom Worshipper's Blade of Doom", 1)
            && Hunt("9412_SHADOWCLOAK", Q(9412), 9412, "innershadows", "Krahen", "Empress' ShadowCloak", 1)
            && Hunt("9412_CYBERNETIC_BLADE", Q(9412), 9412, "techfortress", "MechaVortrix", "Cybernetic Doom Blade", 1,
                updateQuest: 7646)
            && HuntId("9412_ASHERION_ARMOR", Q(9412), 9412, "stonewooddeep", 16, "Asherion Armor", 1, () =>
            {
                core.GhostItem(55823, "Kyger", 1, false, ItemCategory.Pet, "Time for training!", 1);
                Bot.Quests.UpdateQuest(7650);
            })
            && TurnIn(9412)))
            return false;

        // 9413 Refracted Light.
        if (!(FarmMob("9413_SHADOWFLAME_SPIKE", Q(9413), 9413, "brightshadow", "Shadowflame Paladin", "Shadowflame Spike", 150)
            && FarmMob("9413_LIGHT_FIEND_HORN", Q(9413), 9413, "fiendshard", "Paladin Fiend", "Light Fiend Horn", 150)
            && FarmMob("9413_SOUL_GLOW", Q(9413), 9413, "legionarena", "Dark Legion Paladin", "Underworld Soul Glow", 50)
            && Hunt("9413_GOLD_HAMMER_CHIP", Q(9413), 9413, "noxustower", "General Goldhammer", "Gold Hammer Chip", 1)
            && Hunt("9413_SHIMMERING_TENTACLE", Q(9413), 9413, "chaoslab", "Chaos Artix", "Shimmering Tentacle", 20)
            && TurnIn(9413)))
            return false;

        // 9417 Life Carve (official replays UpdateQuest(3773) before accepting). wanders 46 = Sek-Duat.
        if (!(HuntId("9417_TRACE_OF_LIGHT", Q(9417), 9417, "wanders", 46, "Trace of Light", 8,
                () => Bot.Quests.UpdateQuest(3773))
            && Hunt("9417_TRACE_OF_DARK", Q(9417), 9417, "lightguardwar", "Extreme Noxus", "Trace of Dark", 8, 3773)
            && Hunt("9417_TRACE_OF_WIND", Q(9417), 9417, "eternalchaos", "Bandit Drakath", "Trace of Wind", 8, 3773)
            && Hunt("9417_TRACE_OF_EARTH", Q(9417), 9417, "quibblehunt", "Entropy Dragon", "Trace of Earth", 8, 3773)
            && Hunt("9417_TRACE_OF_ENERGY", Q(9417), 9417, "crashsite", "ProtoSartorium", "Trace of Energy", 8, 3773)
            && Hunt("9417_TRACE_OF_ICE", Q(9417), 9417, "northlands", "Aisha's Drake", "Trace of Ice", 8, 3773)
            && Hunt("9417_TRACE_OF_WATER", Q(9417), 9417, "deepchaos", "Kathool", "Trace of Water", 8, 3773)
            && Hunt("9417_TRACE_OF_FIRE", Q(9417), 9417, "drakonnan", "Ultra Drakonnan", "Trace of Fire", 8, 3773)
            && Hunt("9417_TRACE_OF_BACON", Q(9417), 9417, "battlefowl", "Zeuster Projection", "Trace of Bacon", 1, 3773)
            && TurnIn(9417)))
            return false;

        // 9416 Soul Fracture.
        if (!(Hunt("9416_SOUL_OF_ALTEON", Q(9416), 9416, "ultraalteon", "Ultra Chaos Alteon", "Soul of Alteon", 40)
            && Hunt("9416_SOUL_OF_DETHRIX", Q(9416), 9416, "ebondungeon", "Dethrix", "Soul of Dethrix", 40)
            && Hunt("9416_SOUL_OF_SEPULCHUROTH", Q(9416), 9416, "shadowstrike", "Sepulchuroth", "Soul of Sepulchuroth", 40)
            && Hunt("9416_SOUL_OF_DRAKATH", Q(9416), 9416, "ultradrakath", "Champion of Chaos", "Soul of Drakath", 40)
            && Hunt("9416_SOUL_OF_GRAVELYN", Q(9416), 9416, "ebilcorphq", "Gravelyn", "Soul of Gravelyn", 40)
            && Hunt("9416_SOUL_OF_DOOM", Q(9416), 9416, "shadowvoid", "Fragment of Doom", "Soul of Doom", 40)
            && TurnIn(9416)))
            return false;

        // 9418 Doom Spikes.
        if (!(Fight("9418_DOOMKITTEN_MOLAR", "doomkitten", "*", () => QuestDone(9418) || Has("Doomkitten's Molar", 20),
                () =>
                {
                    core.EnsureAccept(9418);
                    KillDoomKittenForArmy("Doomkitten's Molar", 20, isTemp: false);
                })
            // /infernalarena is a strict 1-player map: each account alone with the solo-map class (ArchPaladin).
            // InfernalArenaLW (released; user 2026-12-03): custom Deadly Duo fight, as the official VDK uses.
            && RunSubgroupCooperativeObjective(1, "STEP3C_VDK_9418_DEADLY_DUO",
                () => QuestDone(9418) || Has("Deadly Duo's Decayed Denture", 10),
                () =>
                {
                    if (QuestDone(9418) || Has("Deadly Duo's Decayed Denture", 10))
                        return;
                    PrepareCombatLoadoutForArmy(ClassType.Solo, "infernalarena", singlePlayerMap: true);
                    core.EnsureAccept(9418);
                    core.AddDrop("Deadly Duo's Decayed Denture");
                    InfernalLW.FarmDeadlyDuo("Deadly Duo's Decayed Denture", 10);
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3)
            && RunVoiceInTheSeaStep(core, "STEP3C_VDK_9418_MAW_OF_THE_SEA", 9418, "Maw of the Sea", 10,
                () => QuestDone(9418) || Has("Maw of the Sea", 10))
            && Solo("9418_XYFRAG_NERFKITTEN",
                () => QuestDone(9418) || (Has("Xyfrag's Slimy Tooth", 5) && Has("Nerfkitten's Fang", 3)),
                () =>
                {
                    SetClass(ClassType.Farm);
                    int energyNeeded = 0;
                    if (!core.CheckInventory("Xyfrag's Slimy Tooth", 5))
                        energyNeeded += 250;
                    if (!core.CheckInventory("Nerfkitten's Fang", 3))
                        energyNeeded += 150;
                    if (energyNeeded > 0)
                        core.HuntMonster("thevoid", "Ninja", "Void Energy", energyNeeded, isTemp: false);
                    Adv.BuyItem("thevoid", 1406, "Xyfrag's Slimy Tooth", 5);
                    Adv.BuyItem("thevoid", 1406, "Nerfkitten's Fang", 3);
                })
            && TurnIn(9418)))
            return false;

        // 9414 Necrotic Blade: five items, each an official sub-chain split below.
        if (!(RunVDKShadowReaperOfDoom(core, Need9414, Has, Fight, Solo)
            && RunVDKSepulchuresOriginalHelm(core, Need9414, Has, Fight, Solo)
            && RunVDKArchDoomKnightHelm(core, Need9414, Has, Hunt, Fight, Solo, FarmMob)
            // Dragonlord of Evil (Termina Temple Merge, collector): Gold Voucher 25k x4, Termina Sigil x60, Void Aura x60.
            && Solo("9414_TERMINA_SIGIL", () => !Need9414() || Has("Dragonlord of Evil") || Has("Termina Sigil", 60), () =>
            {
                SetClass(ClassType.Farm);
                core.AddDrop("Termina Sigil");
                core.RegisterQuests(9215);
                while (!Bot.ShouldExit && !core.CheckInventory("Termina Sigil", 60))
                {
                    core.HuntMonster("terminatemple", "Termina Defender", "Defender Sparred With", 8, log: false);
                    Bot.Wait.ForPickup("Termina Sigil");
                }
                core.CancelRegisteredQuests();
            })
            && RunGroupFarmStep("STEP3C_VDK_9414_VOID_AURA", ClassType.Boss,
                () => !Need9414() || Has("Dragonlord of Evil") || Has("Void Aura", 60),
                () =>
                {
                    if (!core.CheckInventory("Sepulchure's DoomKnight Armor"))
                        NSoD.RetrieveVoidAuras(60);
                    else
                        NSoD.VoidAuras(60);
                })
            // The merge buys the Gold Vouchers itself (CoreAdvanced handles Gold Voucher requirements).
            && Solo("9414_DRAGONLORD_OF_EVIL", () => !Need9414() || Has("Dragonlord of Evil"), () =>
            {
                SetClass(ClassType.Farm);
                TTMerge.BuyAllMerge("Dragonlord of Evil");
            })
            // DoomTech DoomKnight: Gallaeon's Piece of Eight x8 (wiki), /doompirate (room limit 7, open all year).
            && RunGroupFarmStep("STEP3C_VDK_9414_DOOMTECH", ClassType.Boss,
                () => !Need9414() || Has("DoomTech DoomKnight"),
                () => DPHMerge.BuyAllMerge("DoomTech DoomKnight"))
            && TurnIn(9414)))
            return false;

        // 9419 Unleash Doom (QuestData: 1,000,000 of each mob item, 100,000 skulls).
        return FarmMob("9419_INQUISITOR_BONES", Q(9419), 9419, "citadelruins", "Inquisitor Hobo", "Inquisitor Bones", 1000000)
            && FarmMob("9419_REFINED_METAL", Q(9419), 9419, "deltavcore", "Pistol Guard", "Refined Metal", 1000000)
            && FarmMob("9419_DRAGON_SKIN", Q(9419), 9419, "etherwardes", "Earth Dragon Warrior", "Dragon Skin", 1000000)
            && Hunt("9419_PALADINSLAYER_SKULL", Q(9419), 9419, "necrocavern", "Chaos Vordred", "PaladinSlayer's Skull", 100000)
            && TurnIn(9419)
            && Solo("CLASS_BUY", HasVDK, () => core.BuyItem("terminatemple", 2343, "Verus DoomKnight"));
    }

    private delegate bool VDKFight(string step, string map, string helpMonster, Func<bool> done, Action work,
        ClassType role = ClassType.Boss, Action? beforeHelp = null);
    private delegate bool VDKHunt(string step, Func<bool> skip, int questId, string map, string monster, string item,
        int quant, int updateQuest = 0);
    private delegate bool VDKStep(string step, Func<bool> done, Action work);
    private delegate bool VDKFarmMob(string step, Func<bool> skip, int questId, string map, string monster, string item,
        int quant);

    // SRoD.ShadowReaperOfDoom (LoC Xiang is done in Step 3A). mirrorportal 1 = Chaos Harpy (lv 46, 60k).
    private bool RunVDKShadowReaperOfDoom(CoreBots core, Func<bool> need9414, Func<string, int, bool> has,
        VDKFight fight, VDKStep solo)
    {
        bool Done() => !need9414() || has("ShadowReaper Of Doom", 1);
        return fight("9414_SROD_MIRROR_TOKENS", "mirrorportal", "*", () => Done() || has("Mirror Realm Token", 300), () =>
            {
                core.AddDrop("Mirror Realm Token");
                core.HuntMonsterMapID("mirrorportal", 1, "Mirror Realm Token", 300, isTemp: false);
            })
            && fight("9414_SROD_UNDEAD_ARTIX", "overworld", "Undead Artix", () => Done() || has("Undead Paladin Token", 1),
                () =>
                {
                    core.AddDrop("Undead Paladin Token");
                    core.KillMonster("overworld", "boss1", "Left", "Undead Artix", "Undead Paladin Token", isTemp: false);
                })
            && solo("9414_SROD_BUY", Done, () => core.BuyItem("overworld", 618, "ShadowReaper Of Doom", shopItemID: 1220));
    }

    // SepulchuresOriginalHelm.DoAll: with Sepulchure's DoomKnight Armor it is a plain buy; otherwise
    // Gravelyn's DoomFire Token (5455-5461) + Lore's Champion Seal (Royal ShadowScythe Blade, 1M gold) -> 6555.
    private bool RunVDKSepulchuresOriginalHelm(CoreBots core, Func<bool> need9414, Func<string, int, bool> has,
        VDKFight fight, VDKStep solo)
    {
        bool HasHelm() => !need9414() || has("Sepulchure's Original Helm", 1);
        bool HasSDKA() => core.CheckInventory("Sepulchure's DoomKnight Armor", toInv: false);
        bool HasToken() => HasHelm() || core.CheckInventory(37033, 1, toInv: false);
        bool TokenPartDone(string item) => HasToken() || HasSDKA() || core.CheckInventory(item, toInv: false);

        void SubQuest(int questId, Action kill, string reward)
        {
            core.AddDrop(reward);
            core.EnsureAccept(questId);
            kill();
            core.EnsureComplete(questId);
            Bot.Wait.ForPickup(reward);
        }

        return solo("9414_SOH_SDKA_BUY", () => HasHelm() || !HasSDKA(),
                () => core.BuyItem("shadowfall", 1642, "Sepulchure's Original Helm"))
            // Prerequisite stories (Doomwood zombies 2093-2128, Mysterious Dungeon 5428-5451): easy bosses at 80.
            && solo("9414_SOH_STORIES",
                () => HasHelm() || HasSDKA()
                    || (core.isCompletedBefore(2128, log: false) && core.isCompletedBefore(5451, log: false)),
                () =>
                {
                    core.ChangeAlignment(Alignment.Evil);
                    SetClass(ClassType.Solo);
                    DWCore.AQWZombies();
                    ToDCore.MysteriousDungeon();
                    // CoreToD passes AutoCompleteQuest: false for 5446-5451; CoreStory.TryComplete ignores that flag
                    // today and turns them in anyway. Turn them in here too so 5451 never depends on that.
                    for (int quest = 5446; quest <= 5451; quest++)
                    {
                        if (core.isCompletedBefore(quest, log: false))
                            continue;
                        core.EnsureAccept(quest);
                        core.EnsureComplete(quest);
                    }
                })
            // Gravelyn's Blessing: 5455 with Necrotic Sword of Doom, else 5457 (Doom Overlord, necrodungeon 9, 666k HP).
            && fight("9414_SOH_GRAVELYNS_BLESSING", "necrodungeon", "*", () => TokenPartDone("Gravelyn's Blessing"), () =>
                {
                    if (core.CheckInventory("Necrotic Sword of Doom"))
                    {
                        core.EnsureAccept(5461);
                        core.ChainComplete(5455);
                        Bot.Wait.ForPickup("Gravelyn's Blessing");
                        return;
                    }
                    Farm.EvilREP(10);
                    SubQuest(5457,
                        () => core.HuntMonsterMapID("necrodungeon", 9, "Essence of the Doomlord", log: false),
                        "Gravelyn's Blessing");
                })
            && fight("9414_SOH_DOOMED_MEMORIES", "swordhavenfalls", "*", () => TokenPartDone("Painful Memory Bubble"),
                () => SubQuest(5458, () => core.KillMonster("swordhavenfalls", "r10", "Left", 1, "Doomed Memories"),
                    "Painful Memory Bubble"))
            && fight("9414_SOH_SEPULCHUROTH", "shadowstrike", "Sepulchuroth", () => TokenPartDone("Burning Passion Flame"),
                () => SubQuest(5459,
                    () => core.HuntMonster("shadowstrike", "Sepulchuroth", "Sepulchuroth's Undying Flame"),
                    "Burning Passion Flame"))
            && fight("9414_SOH_SHADOW_OF_THE_PAST", "shadowfall", "Shadow of the Past",
                () => TokenPartDone("Father's Sorrowful Tear"),
                () => SubQuest(5460, () => core.HuntMonster("shadowfall", "Shadow of the Past", "Father's Anger"),
                    "Father's Sorrowful Tear"))
            && fight("9414_SOH_EMPOWERED_ESSENCE", "shadowrealmpast", "*",
                () => HasToken() || HasSDKA() || core.CheckInventory("Empowered Essence", 13, toInv: false),
                () =>
                {
                    core.EnsureAccept(5461);
                    core.AddDrop("Empowered Essence");
                    core.KillMonster("shadowrealmpast", "Enter", "Spawn", "*", "Empowered Essence", 13, isTemp: false);
                },
                ClassType.Farm)
            && RunCoordinatedTurnInStep("STEP3C_VDK_9414_SOH_DOOMFIRE_TOKEN",
                () => HasToken() || HasSDKA(),
                () => HasToken() || HasSDKA(),
                () =>
                {
                    UnbankIfOwned("Gravelyn's Blessing", "Painful Memory Bubble", "Empowered Essence",
                        "Burning Passion Flame", "Father's Sorrowful Tear");
                    SubQuest(5461, () => { }, "Gravelyn's DoomFire Token");
                })
            && solo("9414_SOH_ROYAL_SHADOWSCYTHE",
                () => HasHelm() || HasSDKA() || core.CheckInventory("Lore's Champion Seal", toInv: false)
                    || core.CheckInventory("Royal ShadowScythe Blade", toInv: false),
                () =>
                {
                    SetClass(ClassType.Farm);
                    Farm.Gold(1000000);
                    Farm.EvilREP(10);
                    core.BuyItem("shadowfall", 1639, "Royal ShadowScythe Blade", shopItemID: 26666);
                })
            && solo("9414_SOH_LORES_CHAMPION_SEAL",
                () => HasHelm() || HasSDKA() || core.CheckInventory("Lore's Champion Seal", toInv: false),
                () => core.BuyItem("shadowfall", 993, "Lore's Champion Seal"))
            && RunCoordinatedTurnInStep("STEP3C_VDK_9414_SOH_HELM",
                HasHelm,
                HasHelm,
                () =>
                {
                    core.ChangeAlignment(Alignment.Evil);
                    UnbankIfOwned("Gravelyn's DoomFire Token", "Lore's Champion Seal");
                    core.AddDrop("Sepulchure's Original Helm");
                    core.ChainComplete(6555);
                    Bot.Wait.ForPickup("Sepulchure's Original Helm");
                    core.SellItem("Royal ShadowScythe Blade");
                });
    }

    // ArchDoomKnight.AMeansToAnEnd(HelmOnly) with its prerequisites 6795-6797.
    private bool RunVDKArchDoomKnightHelm(CoreBots core, Func<bool> need9414, Func<string, int, bool> has,
        VDKHunt hunt, VDKFight fight, VDKStep solo, VDKFarmMob farmMob)
    {
        bool HasHelm() => !need9414() || has("Arch DoomKnight Helm", 1);
        bool QuestOrHelm(int questId) => HasHelm() || core.isCompletedBefore(questId, log: false);

        return solo("9414_ADK_6795_GATHERING_POWER", () => QuestOrHelm(6795), () => ADKCore.GatheringPower())
            && fight("9414_ADK_6796_DEATH", "shadowattack", "Death", () => QuestOrHelm(6796), () =>
            {
                core.AddDrop("Death's Power", "Souls of the Dead", "Arch DoomKnight Cape Sword", "Arch DoomKnight Polearm");
                core.EnsureAccept(6796);
                core.KillMonster("shadowattack", "Boss", "Left", "Death", "Death's Power", 1, isTemp: false);
                core.KillMonster("shadowattack", "Boss", "Left", "Death", "Souls of the Dead", 400, isTemp: false);
                core.EnsureComplete(6796);
            })
            // 6797 Chaotic Lords: 13 LoC lords + Drakath, all story bosses the Army beat long ago: group farm.
            && RunGroupFarmStep("STEP3C_VDK_9414_ADK_6797_CHAOTIC_LORDS", ClassType.Boss, () => QuestOrHelm(6797),
                () => ADKCore.ChaoticLords())
            && farmMob("9414_ADK_DARKNESS_GEM", HasHelm, 6798, "shadowfallwar", "Skeletal Fire Mage",
                "Ultimate Darkness Gem", 50)
            && solo("9414_ADK_UNDEAD_ENERGY", () => HasHelm() || core.CheckInventory("Undead Energy", 2000, toInv: false),
                () =>
                {
                    SetClass(ClassType.Farm);
                    core.EnsureAccept(6798);
                    Farm.BattleUnderB("Undead Energy", 2000);
                })
            && hunt("9414_ADK_ULTRA_VORDRED", HasHelm, 6798, "epicvordred", "Ultra Vordred", "(Necro) Scroll of Dark Arts", 2)
            && hunt("9414_ADK_ULTRA_SEPULCHURE", HasHelm, 6798, "sepulchurebattle", "ULTRA Sepulchure", "Doom Heart", 1)
            && hunt("9414_ADK_DARK_SEPULCHURE", HasHelm, 6798, "sepulchure", "Dark Sepulchure", "Dread Knight Cleaver", 1)
            && hunt("9414_ADK_REAPER", HasHelm, 6798, "thevoid", "Reaper", "Reaper's Soul", 1)
            && hunt("9414_ADK_DESOLICH", HasHelm, 6798, "Desolich", "Desolich", "Desolich's Undead Eye", 2)
            // Choice reward: ask for the Helm (47838) explicitly instead of the default pick.
            && RunCoordinatedTurnInStep("STEP3C_VDK_9414_ADK_6798_HELM", HasHelm, HasHelm, () =>
            {
                Quest? data = TryLoadQuest(6798);
                if (data?.Requirements != null)
                    UnbankIfOwned(data.Requirements.Select(r => r.Name).ToArray());
                core.AddDrop("Arch DoomKnight Helm");
                core.EnsureAccept(6798);
                core.EnsureComplete(6798, 47838);
                Bot.Wait.ForPickup("Arch DoomKnight Helm");
            });
    }

    // Voice in the Sea (/seavoice): CoreAOR.FightVoiceInTheSea's mechanic, shared by the farming accounts and the
    // helpers (user, 2026-12-01: replicate it in the helper). On "You will not resist!" every account pauses its
    // skills and uses skill 5 (the Vigil item) until it has the Vigil aura. Reusable for other packet mechanics.
    // isTemp + turnIn: story fight (9348 "Voice in the Sea Defeated" is a temp item turned in right away).
    // registerQuest: repeatable quest auto turned in while farming (9349 Dry Spell -> Bioluminessence).
    private bool RunVoiceInTheSeaStep(CoreBots core, string objectiveName, int questId, string item, int quant,
        Func<bool> done, bool isTemp = false, bool turnIn = false, bool registerQuest = false)
    {
        _seaVoiceCapeChecked = false;
        Bot.Flash.FlashCall += SeaVoiceVigilListener;
        try
        {
            return RunCoordinatedCombatStep(objectiveName, done, done, "*", ClassType.Boss,
                () =>
                {
                    if (done())
                        return;
                    PrepareVigilForSeaVoice(core);
                    if (registerQuest)
                    {
                        // Keep the quest's non-temp requirements (e.g. Algal Bloom) so the auto turn-in can happen.
                        Quest? data = TryLoadQuest(questId);
                        if (data?.Requirements != null)
                            core.AddDrop(data.Requirements.Where(r => !r.Temp).Select(r => r.Name).ToArray());
                        core.RegisterQuests(questId);
                    }
                    else
                        core.EnsureAccept(questId);
                    if (!isTemp)
                        core.AddDrop(item);
                    try
                    {
                        core.KillMonster("seavoice", "r2", "Left", "*", item, quant, isTemp: isTemp);
                    }
                    finally
                    {
                        if (registerQuest)
                            core.CancelRegisteredQuests();
                    }
                    if (turnIn)
                        core.EnsureComplete(questId);
                },
                targetMap: "seavoice",
                beforeHelp: () => PrepareVigilForSeaVoice(core));
        }
        finally
        {
            Bot.Flash.FlashCall -= SeaVoiceVigilListener;
            _seaVoiceCapeChecked = false;
        }
    }

    private bool _seaVoiceCapeChecked;
    private int _seaVoiceVigilRunning;

    private void PrepareVigilForSeaVoice(CoreBots core)
    {
        // Vainglory compounds Voice in the Sea's healing reduction (CoreAOR): strip it once per objective.
        if (!_seaVoiceCapeChecked)
        {
            _seaVoiceCapeChecked = true;
            InventoryItem? cape = Bot.Inventory.Items.Find(i => i.Equipped && i.Category == ItemCategory.Cape
                && i.EnhancementPatternID == (int)CapeSpecial.Vainglory);
            if (cape != null)
                Adv.EnhanceItem(cape.Name, EnhancementType.Lucky, CapeSpecial.None, HelmSpecial.None, WeaponSpecial.None,
                    logging: false, bypassDisableAutoEnhance: true);
        }

        if (Bot.Inventory.IsEquipped("Vigil"))
            return;
        if (!core.CheckInventory("Vigil", 10))
            Adv.BuyItem("seavoice", 2320, "Vigil", 1000, 12023);
        core.Equip("Vigil");
        if (!Bot.Inventory.IsEquipped("Vigil"))
            core.Logger("Voice in the Sea: Vigil could not be equipped.");
    }

    private void SeaVoiceVigilListener(string name, object[] args)
    {
        try
        {
            if (name != "pext" || args.Length == 0)
                return;
            string rawPacket = args[0]?.ToString() ?? string.Empty;
            if (rawPacket.IndexOf("You will not resist!", StringComparison.OrdinalIgnoreCase) < 0)
                return;
            if (System.Threading.Interlocked.Exchange(ref _seaVoiceVigilRunning, 1) == 1)
                return;

            Bot.Skills.Pause();
            CoreBots.Instance.Logger("Voice in the Sea: charge detected, using Vigil.");
            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    // Official loop has no timeout; 10s keeps a missed aura from freezing the skills for good.
                    DateTime until = DateTime.Now.AddSeconds(10);
                    while (!Bot.ShouldExit && Bot.Player.Alive && !Bot.Self.HasActiveAura("Vigil") && DateTime.Now < until)
                    {
                        if (Bot.Skills.CanUseSkill(5))
                            Bot.Skills.UseSkill(5);
                        System.Threading.Thread.Sleep(50);
                    }
                }
                finally
                {
                    Bot.Skills.Resume();
                    System.Threading.Interlocked.Exchange(ref _seaVoiceVigilRunning, 0);
                }
            });
        }
        catch { }
    }
    #endregion

    #region Step 3C: Age of Ruin story (coordinated)
    // CoreAOR.DoAll (+ its SoW.ManaCradle prerequisite) as synced Army steps, quest by quest, transcribed from the
    // official CoreAOR/CoreSoW (QuestData.json checked 2026-12-01). Scion of Flames runs AOR.DoAll, Kathool Adept
    // needs SeaVoice (9348) and King's Echo needs TerminaTemple(true, true) (9851), so it runs once for all three.
    // Left out on purpose: SoW parts ManaCradle does not call (ShadowWar..Tyndarius) and side/merge quests that
    // share a slot value with the story quest (8788, 8813, 8815, 9126, 10705, 10735/10736).
    // Special fights replicate the official mechanic on every account, helpers included (as the VDK Vigil):
    // Voice in the Sea (Vigil), Cold Thunder (Bananach's Last Will), Flame of the Beyond (zone A/B walk).
    private bool RunStep3CAgeOfRuinStory()
    {
        CoreBots core = CoreBots.Instance;
        bool NeedsAOR() =>
            !core.CheckInventory("Scion of Flames", 1, toInv: false)
            || !core.CheckInventory("Kathool Adept", 1, toInv: false)
            || (Bot.Player.Level >= 80 && !core.CheckInventory("King's Echo", 1, toInv: false));
        bool StoryDone(int questId) => !NeedsAOR() || IsStoryQuestDone(questId);

        // Last story quest of each slot (QuestData): SoW 471 (8868) / 488 (9125), Termina+Ashray..Twilight 508 (9268),
        // YulgarAria 509 (9274), Midnight..SeaVoice 511 (9351), Balemorale..Loughshine 556 (9764),
        // NaoiseGrave..ColdThunder 557 (9851), Thelima..Aiwass 609 (10384), Albedo..RubedoPeak 616 (10714),
        // Forge Citrinitas 638 (10734).
        if (
            Army.AllPlayersSatisfy(
                "STEP3C_AOR_ALL_DONE",
                () => !NeedsAOR()
                    || new[] { 8868, 9125, 9268, 9274, 9351, 9764, 9851, 10384, 10714, 10734 }.All(IsStoryQuestDone)
            )
        )
            return !Bot.ShouldExit;

        bool Chain(string zone, params CoordinatedStoryStep[] steps) =>
            RunCoordinatedStoryChain($"STEP3C_AOR_{zone}", steps, isEnabled: NeedsAOR);

        // Helpers follow "*" when the official monster name carries a trailing space ("Warden Iseul ").
        CoordinatedStoryStep HuntAny(int questId, string map, ClassType role, (int Id, int Quant)[]? mapItems,
            params (string Monster, string Item, int Quant)[] hunts) =>
            new(questId, map, "*", c =>
            {
                c.EnsureAccept(questId);
                foreach ((int id, int quant) in mapItems ?? Array.Empty<(int, int)>())
                    c.GetMapItem(id, quant, map);
                foreach ((string monster, string item, int quant) in hunts)
                    c.HuntMonster(map, monster, item, quant);
                c.EnsureComplete(questId);
            }, role);

        (int, int)[] Items(params int[] ids) => ids.Select(id => (id, 1)).ToArray();

        const ClassType F = ClassType.Farm;
        const ClassType S = ClassType.Solo;
        const ClassType B = ClassType.Boss;

        return
            // ---- Shadows of War (CoreSoW.ManaCradle chain: RuinedCrown -> ... -> ManaCradle) ----
            Chain("SOW_RUINEDCROWN",
                StoryMapItems(8778, "ruinedcrown", 10380, 10382, 10383),
                StoryHunt(8779, "ruinedcrown", F, null,
                    ("Mana-Burdened Knight", "Busted Helmet", 7), ("Mana-Burdened Minion", "Brittle Bone", 7)),
                StoryMapItem(8780, "ruinedcrown", 10384, 6),
                StoryKill(8781, "ruinedcrown", "Mana-Burdened Mage"),
                StoryHunt(8782, "ruinedcrown", F, null,
                    ("Mana-Burdened Knight", "Swordhaven Crest", 7), ("Mana-Burdened Minion", "Shadowscythe Crest", 7)),
                // 8784 (slot value 6) comes before 8783 (value 7), as in the official.
                StoryMapItem(8784, "ruinedcrown", 10385, 6),
                StoryKill(8783, "ruinedcrown", "Frenzied Mana"),
                StoryKill(8785, "ruinedcrown", "Mana-Burdened Mage"),
                StoryHunt(8786, "ruinedcrown", F, Items(10386), ("Frenzied Mana", "Frienzied Mana Cleared", 6)),
                StoryKill(8787, "ruinedcrown", "Calamitous Warlic", B))
            && Chain("SOW_TIMEKEEP",
                StoryMapItems(8803, "timekeep", 10455, 10456, 10457),
                StoryKill(8804, "timekeep", "Decaying Locust"),
                StoryKill(8805, "timekeep", "Distorted Imp"),
                StoryMapItem(8806, "timekeep", 10458, 6),
                StoryKill(8807, "timekeep", "Mana-Burdened Mage"),
                StoryMapItems(8808, "timekeep", 10459, 10460),
                StoryKill(8809, "timekeep", "Mumbler"),
                StoryHunt(8810, "timekeep", F, null,
                    ("Distorted Imp", "Imp Bones", 7), ("Mana-Burdened Mage", "Mage Quelled", 7)),
                StoryHunt(8811, "timekeep", F, null,
                    ("Mumbler", "Mumbler Crushed", 7), ("Decaying Locust", "Locust Smashed", 7)),
                StoryKill(8812, "timekeep", "Mal-formed Gar", B))
            && Chain("SOW_STREAMWAR",
                StoryHunt(8814, "streamwar", F, null, ("Decaying Locust", "Timestream Medal", 5)),
                StoryKill(8816, "streamwar", "Mumbler"),
                StoryKill(8817, "streamwar", "Decaying Locust"),
                StoryKill(8818, "streamwar", "False Wyvern", S),
                StoryKill(8819, "streamwar", "Second Speaker", B))
            && Chain("SOW_DEADLINES",
                StoryMapItem(8859, "deadlines", 10601, 6),
                StoryHunt(8860, "deadlines", F, Items(10602), ("Frenzied Mana", "Mana Dispelled", 6)),
                StoryHunt(8861, "deadlines", F, Items(10603, 10604), ("Shadowfall Warrior", "Shadowfall Helm", 7)),
                StoryHunt(8862, "deadlines", F, Items(10605, 10606), ("Swordhaven Knight", "Knight's Crest", 7)),
                StoryHunt(8863, "deadlines", F, Items(10607, 10608), ("Shadowfall Warrior", "Shadowfall Bones", 7)),
                StoryHunt(8864, "deadlines", F, Items(10609, 10610), ("Swordhaven Knight", "Knight's Armaments", 7)),
                StoryHunt(8865, "deadlines", F, Items(10611, 10612), ("Frenzied Mana", "Mana Dissipated", 6)),
                StoryHunt(8866, "deadlines", F, Items(10613), ("Chaos Mage", "Mage Hoods", 6)),
                StoryHunt(8867, "deadlines", F, Items(10614), ("Frenzied Mana", "Mana Cleared", 6)),
                StoryKill(8868, "deadlines", "Eternal Dragon", B))
            && Chain("SOW_WORLDSCORE",
                StoryHunt(8956, "worldscore", S, Items(10877), ("False Wyvern", "Disintegrating Scale", 10)),
                StoryHunt(8957, "worldscore", F, new[] { (10878, 5) }, ("Elemental Attempt", "Pulsating Mana Residue", 12)),
                StoryHunt(8958, "worldscore", F, Items(10879), ("Infernal Mockery", "Waxen Horns", 12)),
                StoryHunt(8959, "worldscore", F, new[] { (10880, 4) }, ("Infernal Mockery", "Infernal Shoved", 10)),
                StoryHunt(8960, "worldscore", F, Items(10881), ("Elemental Attempt", "Vanquished Elemental", 14)),
                StoryMapItem(8961, "worldscore", 10882, 4),
                StoryKill(8962, "worldscore", "Crystalized Mana"),
                StoryHunt(8963, "worldscore", F, Items(10883), ("Infernal Mockery", "Rubbery Wings", 14)),
                StoryHunt(8964, "worldscore", F, Items(10884), ("Elemental Attempt", "Sterile Mana", 16)),
                StoryKill(8965, "worldscore", "Mask of Tranquility", B))
            // Malgor and The Mainyu: the official uses a Dodge class; here the Army fights them (no dodge).
            && Chain("SOW_MANACRADLE",
                StoryKill(9116, "manacradle", "Elemental Attempt"),
                StoryKill(9117, "manacradle", "Crystalized Mana"),
                StoryMapItemSet(9118, "manacradle", (11268, 3), (11269, 3)),
                StoryHunt(9119, "manacradle", F, null,
                    ("Crystalized Mana", "Crystal Shard", 8), ("Elemental Attempt", "Elemental Drops", 8)),
                StoryKill(9120, "manacradle", "Dark Tainted Mana"),
                StoryKill(9121, "manacradle", "Darkness Elemental"),
                StoryMapItem(9122, "manacradle", 11270, 5),
                StoryHunt(9123, "manacradle", F, Items(11271),
                    ("Darkness Elemental", "Dark Shard", 10), ("Dark Tainted Mana", "Dark Residue", 10)),
                StoryKill(9124, "manacradle", "Malgor", B),
                StoryKill(9125, "manacradle", "The Mainyu", B))

            // ---- Age of Ruin: Termina Temple + the sea zones ----
            && Chain("TERMINATEMPLE",
                StoryHunt(9213, "terminatemple", F, Items(11625, 11626, 11627), ("Termina Defender", "Defender Trained", 7)),
                StoryHunt(9214, "terminatemple", F, Items(11628, 11629, 11630), ("Clandestine Guard", "Guard Fought", 7)))
            && Chain("ASHRAY",
                StoryKill(9225, "ashray", "Kitefin Shark Bait"),
                StoryHunt(9226, "ashray", F, Items(11663, 11664), ("Ashray Fisherman", "Fisherman's Trident", 4)),
                StoryKill(9227, "ashray", "Ghostly Eel"),
                StoryHunt(9228, "ashray", F, Items(11665), ("Stagnant Water", "Elemental Cleared", 8)),
                StoryHunt(9229, "ashray", F, Items(11666), ("Ashray Fisherman", "Fisherman Repelled", 8)),
                StoryKill(9230, "ashray", "Kitefin Shark Bait"),
                StoryHunt(9231, "ashray", F, Items(11667), ("Ghostly Eel", "Excorsized Eel", 8)),
                StoryHunt(9232, "ashray", F, Items(11668), ("Stagnant Water", "Water Samples", 3)),
                StoryMapItems(9233, "ashray", 11669, 11670),
                StoryKill(9234, "ashray", "Seafoam Elemental", B))
            && Chain("SUNLIGHTZONE",
                StoryKill(9242, "sunlightzone", "Blighted Water"),
                StoryKill(9243, "sunlightzone", "Spectral Jellyfish"),
                StoryHunt(9244, "sunlightzone", F, Items(11705, 11706), ("Blighted Water", "Mopped Water", 6)),
                StoryHunt(9245, "sunlightzone", F, new[] { (11707, 3) }, ("Spectral Jellyfish", "Jelly Filling", 6)),
                StoryHunt(9246, "sunlightzone", F, null,
                    ("Spectral Jellyfish", "Stinging Tentacles", 6), ("Blighted Water", "Grainy Water", 6)),
                StoryMapItems(9247, "sunlightzone", 11708, 11709, 11710),
                StoryHunt(9248, "sunlightzone", F, Items(11711), ("Astravian Illusion", "Astravian Dispelled", 10)),
                StoryHunt(9249, "sunlightzone", F, new[] { (11712, 5) }, ("Infernal Illusion", "Infernal Dispelled", 10)),
                StoryHunt(9250, "sunlightzone", F, Items(11713), ("Seraphic Illusion", "Seraph Dispelled", 10)),
                StoryKill(9251, "sunlightzone", "Marine Snow", B))
            && Chain("TWILIGHTZONE",
                StoryKill(9258, "twilightzone", "Whale Louse"),
                StoryKill(9259, "twilightzone", "Polymelia Lamprey"),
                StoryMapItemSet(9260, "twilightzone", (11749, 1), (11750, 4)),
                StoryHunt(9261, "twilightzone", F, null,
                    ("Whale Louse", "Louse Antennae", 6), ("Polymelia Lamprey", "Lamprey Tooth", 6)),
                StoryMapItems(9262, "twilightzone", 11751, 11752),
                StoryKill(9263, "twilightzone", "Decay Spirit"),
                StoryKill(9264, "twilightzone", "Ice Guardian"),
                StoryMapItems(9265, "twilightzone", 11753, 11754, 11755),
                StoryHunt(9266, "twilightzone", F, null,
                    ("Decay Spirit", "Spirit Restrained", 7), ("Ice Guardian", "Guardian Restrained", 7)),
                StoryHunt(9267, "twilightzone", B, null, ("Leviathan", "Leviathan Fought", 1)),
                StoryMapItem(9268, "twilightzone", 11756))
            // Yulgar's Aria (slot 509): part of AOR.DoAll, independent of the zones after it.
            && Chain("YULGARARIA",
                StoryKill(9270, "twilightzone", "Polymelia Lamprey"),
                StoryKill(9271, "sunlightzone", "Blighted Water"),
                StoryHunt(9272, "sunlightzone", F, null,
                    ("Infernal Illusion", "Infernal Dispersed", 4), ("Astravian Illusion", "Astravian Dispersed", 4)),
                StoryKill(9273, "sunlightzone", "Marine Snow", B),
                StoryHunt(9274, "twilightzone", B, null, ("Leviathan", "Leviathan's Tendril", 3)))
            && Chain("MIDNIGHTZONE",
                StoryMapItems(9292, "midnightzone", 11842, 11843, 11844),
                StoryHunt(9293, "midnightzone", F, Items(11845), ("Polymelia Lamprey", "Lamprey Limb", 8)),
                StoryHunt(9294, "midnightzone", F, null,
                    ("Vowed Shadowslayer", "Slayer Subdued", 8), ("Vowed Shadowslayer", "Key Card", 1)),
                StoryHunt(9295, "midnightzone", F, Items(11846), ("Undead Prisoner", "Prisoner Subdued", 10)),
                StoryHunt(9296, "midnightzone", F, Items(11847),
                    ("Undead Prisoner", "Bone Sample", 6), ("Vowed Shadowslayer", "Slayer's Written Vow", 6)),
                StoryHunt(9297, "midnightzone", F, new[] { (11848, 3) }, ("Shadow Viscera", "Viscera Sample", 6)),
                StoryKill(9298, "midnightzone", "Venerated Wraith"),
                StoryHunt(9299, "midnightzone", F, null,
                    ("Shadow Viscera", "Shadow Captured", 7), ("Venerated Wraith", "Wraith Appeased", 7)),
                StoryMapItemSet(9300, "midnightzone", (11849, 4), (11850, 1)),
                StoryHunt(9301, "midnightzone", B, null, ("Sparagmos", "Sparagmos A.I. Defeated", 1)))
            && Chain("ABYSSALZONE",
                StoryHunt(9306, "abyssalzone", F, Items(11914), ("Kitefin Shark Bait", "Shark Fin", 8)),
                StoryMapItemSet(9307, "abyssalzone", (11893, 6), (11894, 1)),
                StoryKill(9308, "abyssalzone", "Blighted Water"),
                StoryHunt(9309, "abyssalzone", F, new[] { (11895, 3) }, ("Shadow Viscera", "Shadow Sample", 7)),
                StoryHunt(9310, "abyssalzone", F, null,
                    ("Shadow Viscera", "Shadow Organs", 6), ("Blighted Water", "Decayed Elemental Gem", 6)),
                StoryHunt(9311, "abyssalzone", F, Items(11896), ("Foam Scavenger", "Foamy Residue", 10)),
                StoryMapItemSet(9312, "abyssalzone", (11897, 6), (11898, 1)),
                StoryKill(9313, "abyssalzone", "Necro Adipocere"),
                StoryHunt(9314, "abyssalzone", F, Items(11899),
                    ("Necro Adipocere", "Necro Wax", 3), ("Foam Scavenger", "Scavenger Tentacle", 7)),
                StoryHunt(9315, "abyssalzone", B, null, ("The Ashray", "The Ashray Vanquished", 1)))
            && Chain("DEEPWATER",
                StoryHunt(9329, "trenchobserve", F, Items(11975), ("Venerated Wraith", "Wraith I.D Card", 8)),
                StoryHunt(9330, "trenchobserve", F, Items(11976), ("Seabase Turret", "Turret Screws", 8)),
                StoryMapItem(9331, "trenchobserve", 11977, 4),
                StoryKill(9332, "trenchobserve", "Venerated Wraith"),
                StoryHunt(9333, "trenchobserve", F, new[] { (11978, 4) }, ("Seabase Turret", "Turret Disarmed", 6)),
                StoryMapItemSet(9334, "trenchobserve", (11979, 1), (11981, 1), (11980, 2)),
                StoryKill(9335, "trenchobserve", "Sea Spirit"),
                StoryKill(9336, "trenchobserve", "Necro Adipocere"),
                StoryHunt(9337, "trenchobserve", F, Items(11982),
                    ("Necro Adipocere", "Waxen Limb", 3), ("Sea Spirit", "Spirit Stinger", 7)),
                StoryHunt(9338, "trenchobserve", B, null, ("Lady Noelle", "Lady Noelle Defeated", 1)))
            && RunVoiceInTheSeaStep(core, "STEP3C_AOR_9348_VOICE_IN_THE_SEA", 9348, "Voice in the Sea Defeated", 1,
                () => StoryDone(9348), isTemp: true, turnIn: true)
            && Chain("TERMINA_MOPPING_UP", StoryMapItems(9351, "terminatemple", 12050, 12051))

            // ---- Age of Ruin: Skye / Glacera arc ----
            && Chain("BALEMORALE",
                StoryMapItem(9719, "balemorale", 12933),
                StoryKill(9720, "balemorale", "Lightguard Paladin"),
                StoryKill(9721, "balemorale", "Noble's Knight"),
                StoryMapItems(9722, "balemorale", 13177, 13178),
                StoryHunt(9723, "balemorale", F, Items(13179, 13180), ("Chaos Spider", "Spider Legs", 128)),
                StoryCellHunt(9724, "balemorale", F, ("r13", "Left", "*", "Chaotic Shard", 50)),
                StoryMapItemSet(9725, "balemorale", (13181, 5), (13182, 1)),
                StoryHunt(9726, "balemorale", F, Items(13183),
                    ("Chaos Spider", "Chaotic Venom", 9), ("Chaos Crystal", "Violet Core", 9)),
                StoryKill(9727, "balemorale", "Skye Warrior"),
                StoryMapItemSet(9728, "balemorale", (13184, 7), (13185, 1)),
                StoryHunt(9729, "balemorale", B, null, ("Queen Victoria", "Queen Victoria Defeated", 1)))
            && Chain("CASTLEEBLANA",
                StoryKill(9732, "castleeblana", "Skye Warrior"),
                StoryMapItemSet(9733, "castleeblana", (13202, 5), (13203, 1)),
                StoryKill(9734, "castleeblana", "Skye Executor"),
                StoryHunt(9735, "castleeblana", F, Items(13204),
                    ("Skye Warrior", "Warrior's Shockstone", 6), ("Skye Executor", "Executor's Shockstone", 9)),
                StoryKill(9736, "castleeblana", "Bananach Raven"),
                StoryHunt(9737, "castleeblana", F, Items(13205), ("Fear Gorta", "Gorta Rag", 10)),
                StoryHunt(9738, "castleeblana", F, Items(13206),
                    ("Fear Gorta", "Hunger Leaves", 9), ("Bananach Raven", "Electrified Feather", 9)),
                StoryMapItems(9739, "castleeblana", 13207, 13208),
                StoryKill(9740, "castleeblana", "Skye Warrior"),
                StoryKill(9741, "castleeblana", "Warden Indradeep", B))
            && Chain("LOUGHSHINE",
                StoryHunt(9755, "loughshine", F, Items(13273), ("Skye Cailleach", "Cailleach's Shockstone", 5)),
                StoryKill(9756, "loughshine", "Scorched Elder Yew"),
                StoryMapItemSet(9757, "loughshine", (13274, 5), (13275, 1)),
                StoryHunt(9758, "loughshine", F, null,
                    ("Skye Cailleach", "Cailleach's Twine", 3), ("Scorched Elder Yew", "Yew Aril", 3)),
                StoryMapItem(9759, "loughshine", 13276),
                StoryKill(9760, "loughshine", "Skye Executor"),
                StoryHunt(9761, "loughshine", F, Items(13277), ("Energy Elemental", "Electric Plasma", 12)),
                StoryMapItemSet(9762, "loughshine", (13278, 5), (13279, 1)),
                StoryHunt(9763, "loughshine", F, Items(13280),
                    ("Skye Executor", "Executor's Initials", 8), ("Energy Elemental", "Energy Core", 8)),
                StoryKill(9764, "loughshine", "Warden Iseul", B))
            // 9774 (slot value 3) before 9770 (value 4), as in the official.
            && Chain("NAOISEGRAVE",
                StoryHunt(9768, "naoisegrave", F, Items(13296), ("Bananach Raven", "Corvus Feather", 10)),
                StoryHunt(9769, "naoisegrave", F, Items(13297), ("Energy Elemental", "Overdriven Electron", 10)),
                StoryMapItems(9774, "naoisegrave", 13298, 13299),
                StoryHunt(9770, "naoisegrave", F, Items(13300),
                    ("Energy Elemental", "Frozen Lightning", 6), ("Bananach Raven", "Warm Raven Tear", 10)),
                StoryKill(9771, "naoisegrave", "Ice Guardian"),
                StoryKill(9772, "naoisegrave", "Bone Dragonling"),
                HuntAny(9773, "naoisegrave", B, Items(13301), ("Warden Iseul ", "Iseul's Mask", 1)),
                StoryKill(9775, "naoisegrave", "Ice Guardian"),
                StoryKill(9776, "naoisegrave", "Bone Dragonling"),
                StoryKill(9777, "naoisegrave", "Volgritian", B))
            && Chain("LIATARAHILL",
                StoryKill(9805, "liatarahill", "Undead Garde"),
                StoryKill(9806, "liatarahill", "Garde Wraith"),
                HuntAny(9807, "liatarahill", F, null,
                    ("Undead Garde ", "Garde's Sprouts", 6), ("Garde Wraith", "Wraith's Breath", 12)),
                StoryMapItems(9808, "liatarahill", 13364, 13365),
                StoryKill(9809, "liatarahill", "King Duncan", B),
                HuntAny(9810, "liatarahill", F, Items(13368),
                    ("Undead Garde ", "Garde's Bones", 50), ("Garde Wraith", "Wraith's Soul", 3)),
                StoryHunt(9811, "liatarahill", F, Items(13366), ("Ice Guardian", "Icy Fractal", 3)),
                StoryKill(9812, "liatarahill", "Skye Cailleach"),
                StoryHunt(9813, "liatarahill", F, Items(13367),
                    ("Ice Guardian", "Frozen Blessing", 12), ("Skye Cailleach", "Cailleach's Mask", 9)),
                StoryKill(9814, "liatarahill", "Warden Illaria", B))
            && Chain("CASTLEGAHERIS",
                HuntAny(9819, "castlegaheris", F, Items(13378), ("Energy Elemental ", "Electronic Gem", 18)),
                StoryKill(9820, "castlegaheris", "Ice Guardian"),
                StoryMapItems(9821, "castlegaheris", 13379, 13380, 13381),
                HuntAny(9822, "castlegaheris", F, null,
                    ("Energy Elemental ", "Shock Enhancer", 9), ("Ice Guardian", "Frozen Eye", 9)),
                StoryKill(9823, "castlegaheris", "Dark Cage"),
                StoryKill(9824, "castlegaheris", "Glacial Crystal"),
                StoryKill(9825, "castlegaheris", "Elemental Hybrid"),
                StoryMapItems(9826, "castlegaheris", 13382, 13383),
                StoryHunt(9827, "castlegaheris", F, null,
                    ("Glacial Crystal", "Glaceran Ice", 32), ("Elemental Hybrid", "Hybrid Remnants", 32)),
                StoryKill(9828, "castlegaheris", "Thundersnow Storm", B))
            && Chain("COLDTHUNDER", StoryMapItem(9832, "coldthunder", 13403))
            && RunColdThunderStep(core, () => StoryDone(9833))
            && Chain("TERMINA_TELL_TALE_HEART", StoryMapItems(9851, "terminatemple", 13541, 13542))

            // ---- Age of Ruin: the alchemy arc (Thelima City .. Forge Citrinitas) ----
            && Chain("THELIMACITY",
                StoryMapItems(10347, "thelimacity", 14770, 14771),
                StoryQuestHunt(10348, "thelimacity", "Noelle Knight"),
                StoryMapItems(10349, "thelimacity", 14772, 14773),
                StoryHunt(10350, "thelimacity", F, null,
                    ("Drow Soldier", "Black Glass Pendant", 9), ("Dwarven Aegis", "Golden Ram Horn", 9)),
                new(10351, "thelimacity", "Maleno Match", c =>
                {
                    c.EnsureAccept(10351);
                    c.GetMapItem(14774, 1, "thelimacity");
                    c.KillMonster("thelimacity", "r9", "Left", "Maleno Match", "Ashen Key");
                    c.EnsureComplete(10351);
                }),
                StoryMapItem(10352, "thelimacity", 14775, 4),
                StoryQuestHunt(10353, "thelimacity", "Maleno Elemental", S),
                StoryQuestHunt(10354, "thelimacity", "Maleno Match"),
                StoryHunt(10355, "thelimacity", S, null,
                    ("Maleno Elemental", "Black Flame", 3), ("Maleno Match", "Burnt Hair", 12)),
                StoryQuestHunt(10356, "thelimacity", "Flame of Maleno", B))
            && Chain("MOUNTMALENO",
                StoryHunt(10359, "mountmaleno", F, Items(14805), ("Soul Raven", "Soul Song", 15)),
                StoryQuestHunt(10360, "mountmaleno", "Maleno Match"),
                StoryMapItemSet(10361, "mountmaleno", (14806, 1), (14807, 5)),
                StoryHunt(10362, "mountmaleno", F, null,
                    ("Soul Raven", "Soul Feather", 6), ("Maleno Match", "Burnt Letters", 9)),
                StoryMapItems(10363, "mountmaleno", 14808, 14809),
                StoryHunt(10364, "mountmaleno", F, Items(14810), ("Maleno Elemental", "Maleno Steel", 6)),
                StoryHunt(10365, "mountmaleno", F, Items(14811), ("Draconian Bandit", "Putrefied Scale", 15)),
                StoryMapItem(10366, "mountmaleno", 14812),
                StoryHunt(10367, "mountmaleno", S, null,
                    ("Draconian Bandit", "Fused Hoard Coins", 9), ("Maleno Elemental", "Black Lead", 3)),
                StoryQuestHunt(10368, "mountmaleno", "Idalion", B))
            && Chain("SANCTUARYAIWASS",
                StoryKill(10375, "sanctuaryaiwass", "Dove"),
                StoryKill(10376, "sanctuaryaiwass", "Albedo Elemental"),
                StoryKill(10377, "sanctuaryaiwass", "Albedo Match"),
                StoryHunt(10378, "sanctuaryaiwass", F, Items(14865, 14866), ("Leonal", "Leonal's Dream", 15)),
                StoryHunt(10379, "sanctuaryaiwass", S, Items(14867), ("Crystal Prima", "Salt Sigil", 1)),
                StoryHunt(10380, "sanctuaryaiwass", F, Items(14868), ("Albedo Elemental", "Albedo Materia", 1)),
                StoryKill(10381, "sanctuaryaiwass", "Albedo Match"),
                new(10382, "sanctuaryaiwass", "*", c =>
                {
                    c.EnsureAccept(10382);
                    c.HuntMonster("sanctuaryaiwass", "Mercury Prima", "Mercury Sigil", 1);
                    c.KillMonster("sanctuaryaiwass", "r9", "Top", "*", "Sulfur Sigil", 1);
                    c.EnsureComplete(10382);
                }, S),
                StoryMapItemSet(10383, "sanctuaryaiwass", (14869, 8), (14870, 1)),
                StoryKill(10384, "sanctuaryaiwass", "Anima Animus Aiwass", B))
            && Chain("FORGEALBEDO",
                StoryQuestHunt(10413, "forgealbedo", "Albedo Elemental"),
                StoryMapItems(10414, "forgealbedo", 14959, 14960, 14961),
                StoryHunt(10415, "forgealbedo", F, Items(14962), ("Defensive Turret", "Turret Logic Module", 18)),
                StoryHunt(10416, "forgealbedo", F, new[] { (14963, 4) }, ("Runehawk Husk", "Runehawk Student ID", 12)),
                StoryHunt(10417, "forgealbedo", F, new[] { (14964, 4) }, ("Collapsed Husk", "Husk's Stained ID", 3)),
                StoryQuestHunt(10418, "forgealbedo", "Albedo Match"),
                StoryQuestHunt(10419, "forgealbedo", "Defense Droid", S),
                StoryHunt(10420, "forgealbedo", F, new[] { (14965, 6) }, ("Defensive Turret", "Blastproof Shell", 12)),
                StoryHunt(10421, "forgealbedo", F, null,
                    ("Defensive Turret", "Active Fuel Cell", 6), ("Defense Droid", "Rapid Cooling Fluid", 9)),
                StoryQuestHunt(10422, "forgealbedo", "Flame of Albedo", B))
            && Chain("FORTLUMA",
                StoryQuestHunt(10609, "fortluma", "Citrinitas Elemental", S, (15542, 1)),
                StoryQuestHunt(10610, "fortluma", "Luma Lifeform", F, (15543, 1)),
                StoryMapItems(10611, "fortluma", 15544, 15545),
                StoryQuestHunt(10612, "fortluma", "Lightguard Elite"),
                new(10613, "fortluma", "*", c =>
                {
                    c.EnsureAccept(10613);
                    c.HuntMonsterMapID("fortluma", 10, "Astero's Aurum");
                    c.EnsureComplete(10613);
                }, S),
                new(10614, "fortluma", "*", c =>
                {
                    c.EnsureAccept(10614);
                    c.HuntMonster("fortluma", "Lightguard Elite", "Elite Promotion Notice", 6);
                    c.HuntMonster("fortluma", "Citrinitas Elemental", "Cloudy Citrine", 2);
                    c.GetMapItem(15546, 1, "fortluma");
                    c.EnsureComplete(10614);
                    // The turn-in plays a cutscene in a "Cut" cell (official).
                    Bot.Sleep(2500);
                    if (Bot.Player.Cell?.Contains("Cut") == true)
                        c.JumpWait();
                }, S),
                new(10615, "fortluma", "Citrinitas Match", c =>
                {
                    c.EnsureAccept(10615);
                    c.HuntMonster("fortluma", "Citrinitas Match", "Calcified Eyes", 18);
                    c.GetMapItem(15547, 1, "fortluma");
                    c.EnsureComplete(10615);
                }),
                StoryQuestHunt(10616, "fortluma", "Luma Dragon Twins", B),
                new(10617, "fortluma", "*", c =>
                {
                    c.EnsureAccept(10617);
                    c.KillMonster("fortluma", "r10", "Left", "*", "Dark Azoth", 6);
                    c.GetMapItem(15548, 1, "fortluma");
                    c.EnsureComplete(10617);
                }, S),
                new(10618, "fortluma", "Flame of Citrinitas", c =>
                {
                    c.EnsureAccept(10618);
                    c.HuntMonsterQuest(10618, "fortluma", "Flame of Citrinitas");
                    Bot.Sleep(2500);
                    c.JumpWait();
                }, B))
            && Chain("WARWICKFOREST",
                StoryQuestHunt(10678, "warwickforest", "Black Phoenix", S, (15656, 1)),
                StoryQuestHunt(10679, "warwickforest", "Rubedo Elemental", S, (15657, 1)),
                StoryQuestHunt(10680, "warwickforest", "Charred Remnant", S),
                StoryQuestHunt(10681, "warwickforest", "Rubedo Elemental", S, (15658, 1)),
                StoryCellMapHunt(10682, "warwickforest", 15659, "r8", "Smoldering Ashes", 6),
                StoryQuestHunt(10683, "warwickforest", "Rubedo Match", S, (15660, 1)),
                StoryCellMapHunt(10684, "warwickforest", 15661, "r2", "Philosopher's Eye", 15),
                StoryMapItem(10685, "warwickforest", 15662, 5),
                StoryQuestHunt(10686, "warwickforest", "Idea of a Champion", B),
                StoryQuestHunt(10687, "warwickforest", "Flame of Rubedo", B))
            && Chain("MAGNUMOPUS", StoryMapItem(10703, "magnumopus", 15703))
            && RunFlameOfTheBeyondStep(core, () => StoryDone(10704))
            && Chain("RUBEDOPEAK", StoryKill(10714, "rubedopeak", "Rubedo Match"))
            && Chain("FORGECITRINITAS",
                StoryQuestHunt(10725, "forgecitrinitas", "Citrinitas Elemental"),
                StoryMapItems(10726, "forgecitrinitas", 15820, 15821),
                StoryQuestHunt(10727, "forgecitrinitas", "Defensive Turret"),
                StoryQuestHunt(10728, "forgecitrinitas", "Luma Lifeform"),
                StoryMapItem(10729, "forgecitrinitas", 15822),
                StoryQuestHunt(10730, "forgecitrinitas", "Defense Droid"),
                StoryQuestHunt(10731, "forgecitrinitas", "Citrinitas Match"),
                StoryQuestHunt(10732, "forgecitrinitas", "Luma Lifeform"),
                StoryMapItems(10733, "forgecitrinitas", 15823, 15824, 15825),
                StoryQuestHunt(10734, "forgecitrinitas", "Clematis", B));

        // Map item first, then a KillMonster in a fixed cell (WarWick Forest 10682/10684).
        CoordinatedStoryStep StoryCellMapHunt(int questId, string map, int mapItemId, string cell, string item, int quant) =>
            new(questId, map, "*", c =>
            {
                c.EnsureAccept(questId);
                c.GetMapItem(mapItemId, 1, map);
                c.KillMonster(map, cell, "Left", "*", item, quant);
                c.EnsureComplete(questId);
            }, S);
    }

    // Cold Thunder (/coldthunder r3), CoreAOR.ColdThunderBoss: a Shriekward Potion once, then "Bananach's Last Will"
    // in the potion slot, used every time the boss sends "The skies rumble. Prepare yourself!". The official warns
    // the fight is unstable solo: every account (helpers too) runs the potion mechanic.
    private bool RunColdThunderStep(CoreBots core, Func<bool> done)
    {
        _coldThunderPotionsReady = false;
        Bot.Flash.FlashCall += ColdThunderPotionListener;
        try
        {
            return RunCoordinatedCombatStep("STEP3C_AOR_9833_COLD_THUNDER", done, done, "*", ClassType.Boss,
                () =>
                {
                    if (done())
                        return;
                    PrepareColdThunderPotions(core);
                    core.EnsureAccept(9833);
                    core.KillMonster("coldthunder", "r3", "Spawn", "*", "Cold Thunder Defeated");
                    core.EnsureComplete(9833);
                },
                targetMap: "coldthunder",
                beforeHelp: () => PrepareColdThunderPotions(core));
        }
        finally
        {
            Bot.Flash.FlashCall -= ColdThunderPotionListener;
            _coldThunderPotionsReady = false;
        }
    }

    private bool _coldThunderPotionsReady;
    private int _coldThunderPotionRunning;

    private void PrepareColdThunderPotions(CoreBots core)
    {
        if (!_coldThunderPotionsReady)
        {
            _coldThunderPotionsReady = true;
            // Official buys 99 Shriekward and 1000 Bananach's Last Will per run (user OK'd the 1000, 2026-12-01).
            if (!core.CheckInventory("Shriekward Potion"))
                core.BuyItem("mirrorportal", 774, "Shriekward Potion", 99);
            core.Equip("Shriekward Potion");
            Bot.Wait.ForItemEquip("Shriekward Potion");
            core.Sleep();
            core.UsePotion();
            if (!core.CheckInventory("Bananach's Last Will", 10))
                core.BuyItem("coldthunder", 2467, "Bananach's Last Will", 1000);
        }

        if (Bot.Inventory.IsEquipped("Bananach's Last Will"))
            return;
        core.Equip("Bananach's Last Will");
        if (!Bot.Inventory.IsEquipped("Bananach's Last Will"))
            core.Logger("Cold Thunder: Bananach's Last Will could not be equipped.");
    }

    private void ColdThunderPotionListener(string name, object[] args)
    {
        try
        {
            if (name != "pext" || args.Length == 0)
                return;
            string rawPacket = args[0]?.ToString() ?? string.Empty;
            if (rawPacket.IndexOf("The skies rumble. Prepare yourself!", StringComparison.OrdinalIgnoreCase) < 0)
                return;
            if (System.Threading.Interlocked.Exchange(ref _coldThunderPotionRunning, 1) == 1)
                return;

            Bot.Skills.Pause();
            CoreBots.Instance.Logger("Cold Thunder: the skies rumble, using Bananach's Last Will.");
            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    // Official retries until the aura shows, with no timeout; 10s keeps the skills from freezing.
                    DateTime until = DateTime.Now.AddSeconds(10);
                    while (!Bot.ShouldExit && Bot.Player.Alive && !Bot.Self.HasActiveAura("Bananach's Last Will")
                        && DateTime.Now < until)
                    {
                        Bot.Combat.CancelAutoAttack();
                        CoreBots.Instance.UsePotion();
                        System.Threading.Thread.Sleep(200);
                    }
                }
                finally
                {
                    Bot.Skills.Resume();
                    System.Threading.Interlocked.Exchange(ref _coldThunderPotionRunning, 0);
                }
            });
        }
        catch { }
    }

    // Flame of the Beyond (/magnumopus r2, quest 10704), CoreAOR.MagnumOpus: on a zoneSet A/B event walk into the
    // safe box. Listener stays on for the whole objective so helpers dodge too.
    private bool RunFlameOfTheBeyondStep(CoreBots core, Func<bool> done)
    {
        Bot.Events.ExtensionPacketReceived -= FlameOfTheBeyondZoneListener;
        Bot.Events.ExtensionPacketReceived += FlameOfTheBeyondZoneListener;
        try
        {
            return RunCoordinatedCombatStep("STEP3C_AOR_10704_FLAME_OF_THE_BEYOND", done, done, "*", ClassType.Boss,
                () =>
                {
                    if (done())
                        return;
                    core.EnsureAccept(10704);
                    while (!Bot.ShouldExit && !Bot.TempInv.Contains("Flame of the Beyond Defeated"))
                    {
                        if (!string.Equals(Bot.Map?.Name, "magnumopus", StringComparison.OrdinalIgnoreCase))
                            core.Join("magnumopus");
                        if (Bot.Player.Cell != "r2")
                            core.Jump("r2", "Bottom");
                        Bot.Combat.Attack("*");
                        Bot.Sleep(200);
                    }
                    core.EnsureComplete(10704);
                },
                targetMap: "magnumopus");
        }
        finally
        {
            Bot.Events.ExtensionPacketReceived -= FlameOfTheBeyondZoneListener;
        }
    }

    private void FlameOfTheBeyondZoneListener(dynamic packet)
    {
        try
        {
            if (
                Bot.ShouldExit
                || Bot.Player?.Alive != true
                || !string.Equals(Bot.Map?.Name, "magnumopus", StringComparison.OrdinalIgnoreCase)
                || packet?["params"]?.type?.ToString() != "json"
            )
                return;

            dynamic data = packet["params"].dataObj;
            if (data?.cmd?.ToString() != "event")
                return;
            string? zoneSet = data?.args?.zoneSet?.ToString();
            if (string.IsNullOrEmpty(zoneSet))
                return;

            float px = Bot.Player.X;
            float py = Bot.Player.Y;
            int minX, maxX, minY, maxY;
            // Official safe boxes: zone A -> right box, zone B -> left box.
            if (string.Equals(zoneSet, "A", StringComparison.OrdinalIgnoreCase))
                (minX, maxX, minY, maxY) = (550, 678, 339, 465);
            else if (string.Equals(zoneSet, "B", StringComparison.OrdinalIgnoreCase))
                (minX, maxX, minY, maxY) = (211, 426, 359, 445);
            else
                return;

            if (px >= minX && px <= maxX && py >= minY && py <= maxY)
                return;

            int x = Random.Shared.Next(minX, maxX);
            int y = Random.Shared.Next(minY, maxY);
            System.Threading.Tasks.Task.Run(() => Bot.Player.WalkTo(x, y));
        }
        catch { }
    }
    #endregion Step 3C: Age of Ruin story

    private bool RunStep3CForgeCapes()
    {
        CoreBots core = CoreBots.Instance;
        bool IsAllCapesDone() => core.isCompletedBefore(8823, log: false);

        if (
            !RunCoordinatedBlacksmithingRankStep(
                "STEP3C_FORGE_CAPE_BS_RANK9",
                9,
                45,
                () => IsAllCapesDone() || core.isCompletedBefore(8743, log: false)
            )
        )
            return false;

        if (
            !RunCooperativeObjective(
                "STEP3C_FORGE_CAPE_GOOD_REP10",
                () => IsAllCapesDone() || core.isCompletedBefore(8743, log: false) || Farm.FactionRank("Good") >= 10,
                () =>
                {
                    if (IsAllCapesDone() || core.isCompletedBefore(8743, log: false) || Farm.FactionRank("Good") >= 10)
                        return;

                    EnsureBestStaticBoostGearEquipped(BoostObjective.Rep);
                    PrepareCombatLoadoutForArmy(ClassType.Farm);
                    Farm.GoodREP(10);
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Farm);
                },
                prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Farm)
            )
        )
            return false;

        var capeSteps = new (string Objective, int QuestId, Action UnlockAction)[]
        {
            ("STEP3C_FORGE_CAPE_BASE", 8758, () => ForgeUnlock.ForgeCapeEnhancement()),
            ("STEP3C_FORGE_CAPE_ABSOLUTION", 8743, () => ForgeUnlock.Absolution()),
            ("STEP3C_FORGE_CAPE_VAINGLORY", 8744, () => ForgeUnlock.Vainglory()),
            ("STEP3C_FORGE_CAPE_AVARICE", 8745, () => ForgeUnlock.Avarice()),
            ("STEP3C_FORGE_CAPE_PENITENCE", 8822, () => ForgeUnlock.Penitence()),
            ("STEP3C_FORGE_CAPE_LAMENT", 8823, () => ForgeUnlock.Lament()),
        };

        ApplySubgroupRoomSettings(4);
        try
        {
            foreach ((string objective, int questId, Action unlockAction) in capeSteps)
            {
                bool IsCapeDone() => core.isCompletedBefore(questId, log: false);
                if (
                    !RunCooperativeObjective(
                        objective,
                        IsCapeDone,
                        () =>
                        {
                            if (IsCapeDone())
                                return;

                            ApplyCurrentArmyRoomSettings();
                            PrepareCombatLoadoutForArmy(ClassType.Solo);
                            unlockAction();
                        },
                        (targetPlayerNumber, targetPlayerName) =>
                        {
                            ApplyCurrentArmyRoomSettings();
                            Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Solo);
                        },
                        maxPlayersPerSubgroup: 4,
                        prepareForCombat: () =>
                        {
                            ApplyCurrentArmyRoomSettings();
                            PrepareCombatLoadoutForArmy(ClassType.Solo);
                        }
                    )
                )
                    return false;
            }
        }
        finally
        {
            ApplyArmyRoomSettings();
        }

        // Restore best boost Armor after /sloth (HazMat Suit used in Lament) and reset enhancement cache
        // so the next combat loadout re-applies the newly unlocked Forge Cape enhancements.
        LeaveCombatRoomForEquipmentChange();
        EnsureBestStaticBoostGearEquipped();
        _lastSmartEnhancedClass = null;
        return !Bot.ShouldExit;
    }

    // A repeatable farm quest (Legend version for members when it exists) turned in until `quant` of its
    // reward is held. Shared room from the map cap; every account runs the same official loop at its own
    // pace (user, 2026-12-03: free loop, not per-round barriers). `round` switches Farm/Boss per part;
    // accounts that finish help the rest with the Boss composition.
    private bool RunArmyQuestFarm(string objectiveName, string map, Func<bool> needed, string material, int quant,
        int questId, int legendQuestId, Action round)
    {
        CoreBots core = CoreBots.Instance;
        bool Done() => !needed() || core.CheckInventory(material, quant, toInv: false);
        return RunCoordinatedCombatStep(objectiveName, Done, Done, "*", ClassType.Boss,
            () =>
            {
                if (Done())
                    return;
                core.AddDrop(material);
                core.RegisterQuests(core.IsMember && legendQuestId > 0 ? legendQuestId : questId);
                try
                {
                    while (!Bot.ShouldExit && !core.CheckInventory(material, quant))
                        round();
                }
                finally
                {
                    core.CancelRegisteredQuests();
                }
            },
            targetMap: map);
    }

    // Scion of Flames (official ScionofFlames.cs, quest 10716) split into synced Army steps
    // (.agents/plans/sof-split.md). AOR story and Flame Sigil (Bracket 55) are done earlier. Merge route A
    // (the official one): each material is one objective in a shared room where every account runs the
    // official quest loop at its own pace; boss parts use the Boss composition (role by room seat, AP+DPS
    // in 2-player rooms), mob parts the Farm one. Route B (Kolr) is out: /flameusurper fits 2 players.
    private bool RunStep3CScionOfFlames()
    {
        CoreBots core = CoreBots.Instance;
        const string sof = "Scion of Flames";
        const string aleister = "Aleister the Dawnseeker";
        const string plate = "Aleister's Champion Plate";
        const string voucher = "Gold Voucher 100k";
        bool HasSOF() => core.CheckInventory(sof, 1, toInv: false);
        bool Has(string item, int quant = 1) => core.CheckInventory(item, quant, toInv: false);
        bool NeedFlame(string flame) => !HasSOF() && !Has(flame);

        (string Flame, Action<string> Buy)[] flames =
        {
            ("Flame of Rubedo", item => SoFWarwickMerge.BuyAllMerge(item)),
            ("Flame of Citrinitas", item => SoFFortLumaMerge.BuyAllMerge(item)),
            ("Flame of Albedo", item => SoFCarcossaMerge.BuyAllMerge(item)),
            ("Flame of Maleno", item => SoFMalenoMerge.BuyAllMerge(item)),
        };

        int MagnumOpusNeeded() => HasSOF() || Has(aleister) ? 0 : Has(plate) ? 20 : 60;
        int VouchersNeeded() =>
            HasSOF()
                ? 0
                : (Has(aleister) ? 0 : Has(plate) ? 12 : 15) + 15 * flames.Count(f => NeedFlame(f.Flame));
        int VouchersOwned() =>
            (Bot.Inventory?.Items ?? Enumerable.Empty<InventoryItem>())
                .Concat(Bot.Bank?.Items ?? Enumerable.Empty<InventoryItem>())
                .Where(i => string.Equals(i?.Name, voucher, StringComparison.OrdinalIgnoreCase))
                .Sum(i => i.Quantity);
        int GoldNeeded() => Math.Max(0, VouchersNeeded() - VouchersOwned()) * 100_000;

        if (Army.AllPlayersSatisfy("STEP3C_SOF_ALL_HAVE", HasSOF))
        {
            RankUpClassForArmy(sof);
            return !Bot.ShouldExit;
        }

        bool Solo(string step, Func<bool> done, Action work) => RunSoloOkStep($"STEP3C_SOF_{step}", done, work);

        bool QuestFarm(string key, string map, Func<bool> needed, string material, int quant,
            int questId, int legendQuestId, Action round) =>
            RunArmyQuestFarm($"STEP3C_SOF_{key}", map, needed, material, quant, questId, legendQuestId, round);

        if (!Solo("LEVEL_80", () => HasSOF() || Bot.Player.Level >= 80, () =>
            {
                EnsureBestStaticBoostGearEquipped(BoostObjective.Exp);
                SetClass(ClassType.Farm);
                Farm.Experience(80);
                EnsureBestStaticBoostGearEquipped(BoostObjective.Balanced);
            }))
            return false;

        if (!Solo("YEW_REP", () => HasSOF() || Farm.FactionRank("Yew Mountains") >= 10, () =>
            {
                SetClass(ClassType.Farm);
                Farm.YewMountainsREP(10);
            }))
            return false;

        // Flame of the Magnum Opus (10705/10706): Flame of the Beyond in /magnumopus r2, zones A/B on every account.
        Bot.Events.ExtensionPacketReceived -= FlameOfTheBeyondZoneListener;
        Bot.Events.ExtensionPacketReceived += FlameOfTheBeyondZoneListener;
        try
        {
            if (!QuestFarm("MAGNUM_OPUS", "magnumopus", () => MagnumOpusNeeded() > 0,
                "Flame of the Magnum Opus", MagnumOpusNeeded(), 10705, 10706, () =>
                {
                    // Boss loadout already applied by the combat step before the loop.
                    if (!string.Equals(Bot.Map?.Name, "magnumopus", StringComparison.OrdinalIgnoreCase))
                        core.Join("magnumopus");
                    if (Bot.Player.Cell != "r2")
                        core.Jump("r2", "Bottom");
                    Bot.Combat.Attack("*");
                    Bot.Sleep(200);
                }))
                return false;
        }
        finally
        {
            Bot.Events.ExtensionPacketReceived -= FlameOfTheBeyondZoneListener;
        }

        bool ok =
            // Red Flame of Rubedo (10688/10689): 100 Alkahest, Rubedo Flicker (r10), Kolr's Needle (Idea of a Champion).
            QuestFarm("RED_FLAME_OF_RUBEDO", "warwickforest", () => NeedFlame("Flame of Rubedo"),
                "Red Flame of Rubedo", 100, 10688, 10689, () =>
                {
                    SetClass(ClassType.Farm);
                    core.HuntMonster("warwickforest", "Rubedo Match", "Alkahest", 100);
                    SetClass(ClassType.Boss);
                    core.KillMonster("warwickforest", "r10", "Bottom", "*", "Rubedo Flicker");
                    core.HuntMonster("warwickforest", "Idea of a Champion", "Kolr's Needle");
                })
            // Yellow Flame of Citrinitas (10619/10620): three bosses.
            && QuestFarm("YELLOW_FLAME_OF_CITRINITAS", "fortluma", () => NeedFlame("Flame of Citrinitas"),
                "Yellow Flame of Citrinitas", 100, 10619, 10620, () =>
                {
                    SetClass(ClassType.Boss);
                    core.HuntMonster("fortluma", "Flame of Citrinitas", "Citrinitas Flicker");
                    core.HuntMonster("fortluma", "Luma Dragon Twins", "Draconic Contrasoul");
                    core.HuntMonsterMapID("fortluma", 10, "King's Yellow");
                })
            // White Flame of Albedo (10423/10424, 1-4 per turn-in).
            && QuestFarm("WHITE_FLAME_OF_ALBEDO", "forgealbedo", () => NeedFlame("Flame of Albedo"),
                "White Flame of Albedo", 150, 10423, 10424, () =>
                {
                    SetClass(ClassType.Farm);
                    core.HuntMonster("forgealbedo", "Defensive Turret", "Corrosive Sublimate", 9);
                    core.HuntMonster("forgealbedo", "Defense Droid", "Calx", 6);
                    SetClass(ClassType.Boss);
                    core.HuntMonster("forgealbedo", "Flame of Albedo", "Albedo Flicker");
                })
            // Aiwass Diamond (10385/10387). The official hunts the r9 items as non-temp; QuestData says temp.
            && QuestFarm("AIWASS_DIAMOND", "sanctuaryaiwass", () => NeedFlame("Flame of Albedo"),
                "Aiwass Diamond", 50, 10385, 10387, () =>
                {
                    SetClass(ClassType.Farm);
                    core.KillMonster("sanctuaryaiwass", "r9", "Top", "*", "Sal Alembroth");
                    core.KillMonster("sanctuaryaiwass", "r9", "Top", "*", "Milk of Sulfur");
                    SetClass(ClassType.Boss);
                    core.HuntMonster("sanctuaryaiwass", "Anima Animus Aiwass", "Aeon Dream");
                })
            // Black Flame of Maleno (10369/10370, 1-4 per turn-in).
            && QuestFarm("BLACK_FLAME_OF_MALENO", "mountmaleno", () => NeedFlame("Flame of Maleno"),
                "Black Flame of Maleno", 75, 10369, 10370, () =>
                {
                    SetClass(ClassType.Farm);
                    core.HuntMonster("mountmaleno", "Draconian Bandit", "Lapis Infernalis", 9);
                    SetClass(ClassType.Boss);
                    core.HuntMonster("mountmaleno", "Maleno Elemental", "Plumbago", 3);
                    core.HuntMonster("mountmaleno", "Idalion", "Powder of Algaroth");
                })
            // Steel Ingot (10357/10358). Item names from QuestData ("Melano Flicker").
            && QuestFarm("STEEL_INGOT", "thelimacity", () => NeedFlame("Flame of Maleno"),
                "Steel Ingot", 50, 10357, 10358, () =>
                {
                    SetClass(ClassType.Farm);
                    core.HuntMonster("thelimacity", "Maleno Match", "Ferrum Blood", 12);
                    SetClass(ClassType.Boss);
                    core.HuntMonster("thelimacity", "Maleno Elemental", "Elemental Ferrum", 3);
                    core.HuntMonster("thelimacity", "Flame of Maleno", "Melano Flicker");
                });
        if (!ok)
            return false;

        int YewEmberNeeded() => 20 * flames.Count(f => NeedFlame(f.Flame));
        if (!Solo("YEW_EMBER", () => YewEmberNeeded() == 0 || Has("Yew Ember", YewEmberNeeded()), () =>
            {
                SetClass(ClassType.Farm);
                core.HuntMonster("warwickforest", "Rubedo Elemental", "Yew Ember", YewEmberNeeded(), isTemp: false);
            }))
            return false;

        if (!RunCoordinatedGoldStep("STEP3C_SOF_GOLD", (int)Math.Min(int.MaxValue, (long)GoldNeeded()),
                () => GoldNeeded() == 0))
            return false;

        // Merges (vouchers are bought by BuyAllMerge from the gold above).
        if (!Solo("MERGES", () => HasSOF() || (Has(aleister) && flames.All(f => Has(f.Flame))), () =>
            {
                foreach ((string flame, Action<string> buy) in flames)
                    if (!Has(flame))
                        buy(flame);
                if (!Has(aleister))
                    SoFMagnumOpusMerge.BuyAllMerge(aleister);
            }))
            return false;

        if (!RunCoordinatedTurnInStep("STEP3C_SOF_10716_TURNIN", HasSOF, HasSOF, () =>
            {
                UnbankIfOwned(aleister, "Flame of Rubedo", "Flame of Citrinitas", "Flame of Albedo",
                    "Flame of Maleno", "Flame Sigil");
                if (!core.CheckInventory("Flame Sigil"))
                    Adv.BuyItem("fireforge", 1142, "Flame Sigil");
                core.AddDrop(sof);
                core.EnsureAccept(10716);
                core.EnsureComplete(10716);
                Bot.Wait.ForDrop(sof);
                Bot.Wait.ForPickup(sof);
            }))
            return false;

        if (HasSOF())
            RankUpClassForArmy(sof);

        return !Bot.ShouldExit;
    }

    private bool RunStep3CLibertaAeterna()
    {
        CoreBots core = CoreBots.Instance;
        bool HasLiberta() => core.CheckInventory("Liberta Aeterna", 1, toInv: false);

        return RunCooperativeObjective(
            "STEP3C_LIBERTA_AETERNA",
            HasLiberta,
            () =>
            {
                if (HasLiberta())
                    return;

                PrepareCombatLoadoutForArmy(ClassType.Boss);
                ROACCore.BuyAllMerge("Liberta Aeterna");
            },
            (targetPlayerNumber, targetPlayerName) =>
            {
                Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Boss);
            },
            prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Boss)
        );
    }

    // Kathool Adept (official KathoolAdept.cs: Bottom Feeder 10918 / Top of the Food Chain 10919 -> Call of
    // Kathool 10920) split into synced Army steps (.agents/plans/ka-split.md). AOR story (SeaVoice) is done
    // earlier. The 8 Bottom Feeder armors come from 7 AOR zone merges; their materials are farmed first as
    // shared-room quest loops (RunArmyQuestFarm: Boss on zone bosses, Farm on mobs) and Voice in the Sea farms
    // (Vigil on every account), then the merges are pure buys. Quest IDs 10918-10920 are not in QuestData
    // yet: requirements from the official script + wiki.
    private bool RunStep3CKathoolAdept()
    {
        CoreBots core = CoreBots.Instance;
        const string ka = "Kathool Adept";
        const string adeptus = "Adeptus Kathooli";
        const string villager = "Ashray Villager";
        const string director = "Undine Defence Director";
        const string suit = "Evacuation Protocol Suit";
        const string guardian = "Elven Heritage Guardian";
        const string drow = "DeepWater Drow";
        const string warden = "Ashray Elf Warden";
        const string glaucusSage = "Glaucus Sage";
        const string mgMystic = "Midnight Glaucus Mystic";
        const string mgSage = "Midnight Glaucus Sage";
        const string acolyte = "Kathool Acolyte";
        const int kaId = 104429, johnnyfishId = 104533;

        bool HasKA() => core.CheckInventory(kaId, toInv: false);
        bool Has(string item, int quant = 1) => core.CheckInventory(item, quant, toInv: false);
        // 10918 and 10919 advance the same slot, so either one counts.
        bool UnlockDone() => core.isCompletedBefore(10918, log: false) || core.isCompletedBefore(10919, log: false);
        bool NeedArmors() => !HasKA() && !UnlockDone() && !Has(adeptus);
        bool Need(string armor) => NeedArmors() && !Has(armor);

        // DeepWater Drow consumes one Warden, and the quest keeps another: armors do not stack, so merge
        // Warden -> Drow -> Warden. Sea Voice chain: Glaucus Sage -> Midnight Glaucus Mystic -> Midnight Glaucus Sage.
        int WardensToMerge() => NeedArmors() ? Math.Max(0, (Has(drow) ? 0 : 1) + 1 - (Has(warden) ? 1 : 0)) : 0;
        int SageStage() => Has(mgSage) ? 3 : Has(mgMystic) ? 2 : Has(glaucusSage) ? 1 : 0;
        int SageMerges() => NeedArmors() ? 3 - SageStage() : 0;
        int Flag(string armor) => Need(armor) ? 1 : 0;

        int SurgionNeeded() => 50 * Flag(villager);
        int ChestsNeeded() => 30 * Flag(villager);
        int ChitNeeded() => 200 * Flag(director);
        int BadgeNeeded() => 12 * Flag(suit);
        int TentacleNeeded() => 100 * Flag(suit);
        int WaterPearlNeeded() => 40 * Flag(guardian) + (SageMerges() == 3 ? 20 : 0);
        int DarkPearlNeeded() => 30 * Flag(drow) + 12 * Math.Min(2, SageMerges());
        int AntlerNeeded() => 200 * WardensToMerge();
        int BioNeeded() => 30 * SageMerges();
        int ScripNeeded() => 10 * Flag(director) + 14 * Flag(guardian) + 10 * Flag(drow) + 10 * WardensToMerge();
        int VouchersNeeded() =>
            4 * (Flag(villager) + Flag(director) + Flag(suit) + Flag(guardian) + Flag(drow) + WardensToMerge() + SageMerges());
        int VouchersOwned() =>
            (Bot.Inventory?.Items ?? Enumerable.Empty<InventoryItem>())
                .Concat(Bot.Bank?.Items ?? Enumerable.Empty<InventoryItem>())
                .Where(i => string.Equals(i?.Name, "Gold Voucher 25k", StringComparison.OrdinalIgnoreCase))
                .Sum(i => i.Quantity);
        int GoldNeeded() => Math.Max(0, VouchersNeeded() - VouchersOwned()) * 25_000;

        if (Army.AllPlayersSatisfy("STEP3C_KA_ALL_HAVE", HasKA))
        {
            RankUpClassForArmy(ka);
            return !Bot.ShouldExit;
        }

        bool Solo(string step, Func<bool> done, Action work) => RunSoloOkStep($"STEP3C_KA_{step}", done, work);
        bool QuestFarm(string key, string map, Func<int> needed, string material, int questId, Action round) =>
            RunArmyQuestFarm($"STEP3C_KA_{key}", map, () => needed() > 0, material, needed(), questId, 0, round);
        bool MobFarm(string key, Func<int> needed, string item, Action<int> hunt) =>
            Solo(key, () => needed() == 0 || Has(item, needed()), () =>
            {
                SetClass(ClassType.Farm);
                core.AddDrop(item);
                hunt(needed());
            });

        if (!Solo("LEVEL_80", () => HasKA() || Bot.Player.Level >= 80, () =>
            {
                EnsureBestStaticBoostGearEquipped(BoostObjective.Exp);
                SetClass(ClassType.Farm);
                Farm.Experience(80);
                EnsureBestStaticBoostGearEquipped(BoostObjective.Balanced);
            }))
            return false;

        bool ok =
            // Sur-gion Token (9235 Kalamari Kontamination, x1): Ashray Villager.
            QuestFarm("SURGION_TOKEN", "ashray", SurgionNeeded, "Sur-gion Token", 9235, () =>
            {
                SetClass(ClassType.Farm);
                core.KillMonster("ashray", "Enter", "Spawn", "Kitefin Shark Bait", "Shark Fin", 7, log: false);
                core.KillMonster("ashray", "r2", "Left", "Ashray Fisherman", "Ashray Blood Sample", 7, log: false);
                SetClass(ClassType.Boss);
                core.HuntMonster("ashray", "Seafoam Elemental", "Seafoam Bubbles", log: false);
            })
            // Sun Zone Chit (9252 Suckers for Supper, x1-7): Undine Defence Director.
            && QuestFarm("SUN_ZONE_CHIT", "sunlightzone", ChitNeeded, "Sun Zone Chit", 9252, () =>
            {
                SetClass(ClassType.Farm);
                core.HuntMonster("sunlightzone", "Infernal Illusion", "Infernal Sample", 10, log: false);
                core.HuntMonster("sunlightzone", "Seraphic Illusion", "Seraphic Sample", 10, log: false);
                SetClass(ClassType.Boss);
                core.HuntMonster("sunlightzone", "Marine Snow", "Marine Sample", log: false);
            })
            // Sundered Tentacle (9269 Belly-Up, x2): Evacuation Protocol Suit.
            && QuestFarm("SUNDERED_TENTACLE", "twilightzone", TentacleNeeded, "Sundered Tentacle", 9269, () =>
            {
                SetClass(ClassType.Farm);
                core.HuntMonster("twilightzone", "Decay Spirit", "Decay Essence", 8, log: false);
                core.HuntMonster("twilightzone", "Ice Guardian", "Tarnished Icicle", 8, log: false);
                SetClass(ClassType.Boss);
                core.HuntMonster("twilightzone", "Leviathan", "Leviathan Tentacle", log: false);
            })
            // Water Elf Pearl (9302 Sparagmos Andromeda, x1): Elven Heritage Guardian + Glaucus Sage.
            // MidnightZoneMerge hunts Venerated Wraith without the item; QuestData: Wraith Memento x8.
            && QuestFarm("WATER_ELF_PEARL", "midnightzone", WaterPearlNeeded, "Water Elf Pearl", 9302, () =>
            {
                SetClass(ClassType.Farm);
                core.HuntMonster("midnightzone", "Shadow Viscera", "Fleshy Shadows", 8, log: false);
                core.HuntMonster("midnightzone", "Venerated Wraith", "Wraith Memento", 8, log: false);
                SetClass(ClassType.Boss);
                core.HuntMonster("midnightzone", "Sparagmos", "Memory Card", log: false);
            })
            // Water Elf Antler (9316 Burial at Sea, x1 + 1 Undine Base Scrip): 200 per Ashray Elf Warden.
            && QuestFarm("WATER_ELF_ANTLER", "abyssalzone", AntlerNeeded, "Water Elf Antler", 9316, () =>
            {
                SetClass(ClassType.Farm);
                core.HuntMonster("abyssalzone", "Necro Adipocere", "Adipocere Antler", 3, log: false);
                core.HuntMonster("abyssalzone", "Foam Scavenger", "Scavenger Foam", 6, log: false);
                SetClass(ClassType.Boss);
                core.HuntMonster("abyssalzone", "The Ashray", "Ashray Artifacts", log: false);
            })
            // Dark Elf Pearl (9339 Undine's Dredge, x1 + 1 Undine Base Scrip): DeepWater Drow + Sea Voice chain.
            // The merges hunt Necro Adipocere without the item; QuestData: Elf Adipocere x1.
            && QuestFarm("DARK_ELF_PEARL", "trenchobserve", DarkPearlNeeded, "Dark Elf Pearl", 9339, () =>
            {
                SetClass(ClassType.Farm);
                core.HuntMonster("trenchobserve", "Sea Spirit", "Green Sea Jelly", 2, log: false);
                core.HuntMonster("trenchobserve", "Necro Adipocere", "Elf Adipocere", log: false);
                SetClass(ClassType.Boss);
                core.HuntMonster("trenchobserve", "Lady Noelle", "Noelle's Brooch", log: false);
            })
            // Bioluminessence (9349 Dry Spell: 10 Algal Bloom -> 1) and Glaucus Mystic, both from Voice in the Sea.
            && RunVoiceInTheSeaStep(core, "STEP3C_KA_BIOLUMINESSENCE", 9349, "Bioluminessence", BioNeeded(),
                () => BioNeeded() == 0 || Has("Bioluminessence", BioNeeded()), registerQuest: true)
            && RunVoiceInTheSeaStep(core, "STEP3C_KA_GLAUCUS_MYSTIC", 9349, "Glaucus Mystic", 1,
                () => SageMerges() < 3 || Has("Glaucus Mystic"), registerQuest: true)
            // Plain mob drops.
            && MobFarm("TREASURE_CHEST", ChestsNeeded, "Treasure Chest",
                q => core.KillMonster("finalbattle", "r2", "Left", "*", "Treasure Chest", q, false, false))
            && MobFarm("UNDINE_VISITOR_BADGE", BadgeNeeded, "Undine Visitor Badge",
                q => core.HuntMonster("sunlightzone", "Astravian Illusion", "Undine Visitor Badge", q, false, false))
            && MobFarm("UNDINE_BASE_SCRIP", ScripNeeded, "Undine Base Scrip",
                q => core.HuntMonster("sunlightzone", "Infernal Illusion", "Undine Base Scrip", q, false, false))
            // Kathool Acolyte: Kathool (/deepchaos, Lv41, 40k HP), fought together.
            && RunCoordinatedCombatStep("STEP3C_KA_KATHOOL_ACOLYTE",
                () => !Need(acolyte), () => !Need(acolyte), "Kathool", ClassType.Boss, () =>
                {
                    if (!Need(acolyte))
                        return;
                    core.AddDrop(acolyte);
                    core.HuntMonster("deepchaos", "Kathool", acolyte, isTemp: false, log: false);
                },
                targetMap: "deepchaos")
            && RunCoordinatedGoldStep("STEP3C_KA_GOLD", GoldNeeded(), () => GoldNeeded() == 0);
        if (!ok)
            return false;

        // Merges: everything is farmed above, so these are buys (vouchers bought from the gold above).
        // Order as the official: Drow before the kept Warden; Sea Voice prerequisites before the Sage.
        if (!Solo("MERGES", () => !NeedArmors() || new[] { villager, director, suit, guardian, drow, warden, mgSage }.All(a => Has(a)), () =>
            {
                if (Need(villager)) KASeaviewMerge.BuyAllMerge(villager);
                if (Need(director)) KAUndineMerge.BuyAllMerge(director);
                if (Need(suit)) KATwilightMerge.BuyAllMerge(suit);
                if (Need(guardian)) KAMidnightMerge.BuyAllMerge(guardian);
                if (Need(drow)) KATrenchMerge.BuyAllMerge(drow);
                if (Need(warden)) KAAbyssalMerge.BuyAllMerge(warden);
                if (Need(mgSage))
                {
                    if (!Has(mgMystic))
                    {
                        if (!Has(glaucusSage))
                            KASeaVoiceMerge.BuyAllMerge(glaucusSage);
                        KASeaVoiceMerge.BuyAllMerge(mgMystic);
                    }
                    KASeaVoiceMerge.BuyAllMerge(mgSage);
                }
            }))
            return false;

        if (!Solo("SOMNIA_REP", () => !NeedArmors() || Farm.FactionRank("Somnia") >= 10, () =>
            {
                SetClass(ClassType.Farm);
                Farm.SomniaREP();
            })
            || !Solo("FISHING_REP", () => !NeedArmors() || Farm.FactionRank("Fishing") >= 10, () =>
            {
                SetClass(ClassType.Farm);
                Farm.FishingREP();
            })
            || !Solo("JOHNNYFISH", () => !NeedArmors() || core.CheckInventory(johnnyfishId, toInv: false), () =>
                core.BuyItem("greenguardwest", 363, johnnyfishId, shopItemID: 15252)))
            return false;

        // Unlock Call of Kathool. Bottom Feeder: 75 Kultist's Morsel from Kathool Kultist (/callofkathool, room
        // limit 4). The wiki lists the morsels as TEMPORARY items (the official hunts them as inventory items), so
        // farming and turn-in happen in the same work: temp items are lost on a relog. With Adeptus Kathooli the
        // account takes Top of the Food Chain (10919) instead.
        if (!RunCoordinatedCombatStep("STEP3C_KA_UNLOCK",
                () => HasKA() || UnlockDone(), () => HasKA() || UnlockDone(),
                "Kathool Kultist", ClassType.Farm, () =>
                {
                    if (HasKA() || UnlockDone())
                        return;
                    if (Has(adeptus))
                    {
                        core.Unbank(adeptus);
                        core.EnsureAccept(10919);
                        core.EnsureComplete(10919);
                        return;
                    }
                    UnbankIfOwned(villager, director, suit, guardian, drow, warden, mgSage, acolyte);
                    core.Unbank(johnnyfishId);
                    core.EnsureAccept(10918);
                    core.HuntMonster("callofkathool", "Kathool Kultist", "Kultist's Morsel", 75, log: false);
                    core.EnsureComplete(10918);
                },
                targetMap: "callofkathool"))
            return false;

        // Call of Kathool (10920): Mad Morsel (Lv90, 188k HP), fought together.
        if (!RunCoordinatedCombatStep("STEP3C_KA_10920_MAD_MORSEL", HasKA, HasKA, "Mad Morsel", ClassType.Boss, () =>
            {
                if (HasKA())
                    return;
                core.AddDrop(kaId);
                core.EnsureAccept(10920);
                core.HuntMonster("callofkathool", "Mad Morsel", "Kathool's Morsel Consumed", log: false);
                core.EnsureComplete(10920, kaId);
                Bot.Wait.ForTrue(() => Bot.Inventory.Contains(kaId), 20);
            },
            targetMap: "callofkathool"))
            return false;

        if (HasKA())
            RankUpClassForArmy(ka);

        return !Bot.ShouldExit;
    }
    #endregion Step 3C: Level 90 Progression

    #region Step 4A: Level 100 Endgame Progression (VHL, AI, Valiance, Ravenous, Infernal ArchFiend, Hollowborn Reaper's Scythe & Awescended)
    /// <summary>
    /// Step 4A: Level 100 Endgame Progression (no weekly Ultra Bosses).
    /// - Level 100 + Enhance + Best Boost Gear
    /// - Dailies: LoO (7156-7165), Dage's Scroll Fragment (3596)
    /// - Endgame Classes: Void Highlord, Arcana Invoker (Non-Insignia) (ArchMage left out: needs Ultra bosses)
    /// - Forge Weapons: Hero's Valiance (8741) & Ravenous (9560)
    /// - Endgame Gear: Infernal ArchFiend (+40% All Races), Hollowborn Reaper's Scythe (+40% All Damage)
    /// - Final Questline: Awe-scention (Awescended)
    /// </summary>
    public bool RunStep4A()
    {
        CoreBots core = CoreBots.Instance;
        core.Logger(
            "Step 4A: Starting Level 100 Endgame Progression (VHL, AI, Valiance, Ravenous, Infernal ArchFiend, Hollowborn Reaper's Scythe & Awescended)..."
        );

        if (!Army.SyncArmy("STEP4A_100_START"))
            return false;

        if (!RunBracketLevelAndEnhance("STEP4A_LEVEL_100", 100))
            return false;

        EnsureBestStaticBoostGearEquipped();

        if (!RunLordOfOrderProgression("STEP4A"))
            return false;

        BankQuestExtras(7156, "Lord of Order");

        if (!RunDagesScrollFragmentDaily())
            return false;

        if (!RunStep4AVoidHighlord())
            return false;

        if (!RunStep4AArcanaInvoker())
            return false;

        if (!RunStep4AValiance())
            return false;

        if (!RunStep4ARavenousAndInfernalArchFiend())
            return false;

        if (!RunStep4AHollowbornReapersScythe())
            return false;

        if (!RunStep4AAwescended())
            return false;

        if (!RunStep4AElysium())
            return false;

        if (!RunStep4AKingsEcho())
            return false;

        EnsureBestStaticBoostGearEquipped();
        _lastSmartEnhancedClass = null;
        _syncedClassType = ClassType.None;
        SetClass(rankUpIfNeeded: false);

        if (!Army.SyncArmy("STEP4A_100_END"))
            return false;

        core.Logger("Step 4A: Level 100 Endgame Progression completed.");
        return !Bot.ShouldExit;
    }

    #region Step 4A: Void Highlord + Roentgenium of Nulgath (coordinated)
    // Void HighLord's Challenge (5660) gives 1 Roentgenium of Nulgath (max stack 25) and uses 1 Elders' Blood
    // (daily 802, max stack 20). Void Highlord = 15 Roentgenium + Void Crystal A + Void Crystal B (2 Elders' Blood);
    // Ravenous (9559 The Fiend Shard's Finale) needs 10 more, so this loop farms both (up to 25).
    // User rule (2026-12-03): farm while Elders' Blood is in the inventory; once it runs out, skip and go on
    // with the progression. A later run (next days) resumes here.
    private const string RoentgeniumName = "Roentgenium of Nulgath";
    private const string EldersBloodName = "Elders' Blood";
    private const string NulgathChocolate = "Nulgath Shaped Chocolate";
    private static readonly string[] VhlChallengeRewards = { "Void Highlord Armor", "Helm of the Highlord", "Highlord's Void Wrap" };

    private static int OwnedQuantity(string name) =>
        (Bot.Inventory?.Items ?? Enumerable.Empty<InventoryItem>())
            .Concat(Bot.Bank?.Items ?? Enumerable.Empty<InventoryItem>())
            .Where(i => string.Equals(i?.Name, name, StringComparison.OrdinalIgnoreCase))
            .Sum(i => i.Quantity);

    private static bool HasVoidHighlord() => CoreBots.Instance.CheckInventory("Void Highlord", 1, toInv: false);

    private static bool IsRavenousUnlocked() => CoreBots.Instance.isCompletedBefore(9560, log: false);

    private static int RoentgeniumTarget() => (HasVoidHighlord() ? 0 : 15) + (IsRavenousUnlocked() ? 0 : 10);

    // Void Crystal B takes 2 Elders' Blood: keep them while it is missing, so VHL can be bought the same day.
    private static int VhlBloodReserve() =>
        !HasVoidHighlord() && !CoreBots.Instance.CheckInventory("Void Crystal B", 1, toInv: false) ? 2 : 0;

    // 5660 turn-ins this account can still do today (limited by the target and by Elders' Blood).
    private static int RoentgeniumRoundsLeft() =>
        Math.Max(0, Math.Min(RoentgeniumTarget() - OwnedQuantity(RoentgeniumName),
            OwnedQuantity(EldersBloodName) - VhlBloodReserve()));

    private bool RunStep4AVoidHighlord()
    {
        CoreBots core = CoreBots.Instance;
        const string voucher = "Voucher of Nulgath (non-mem)";
        const string onyx = "Hadean Onyx of Nulgath";
        const string crystalA = "Void Crystal A";
        const string crystalB = "Void Crystal B";
        bool Has(string item, int quant = 1) => core.CheckInventory(item, quant, toInv: false);
        int Rounds() => RoentgeniumRoundsLeft();
        bool NeedCrystalA() => !HasVoidHighlord() && !Has(crystalA);
        bool NeedCrystalB() => !HasVoidHighlord() && !Has(crystalB);

        if (Army.AllPlayersSatisfy("STEP4A_VHL_ALL_DONE", () => HasVoidHighlord() && Rounds() == 0))
        {
            RankUpClassForArmy("Void Highlord");
            return !Bot.ShouldExit;
        }

        bool Solo(string step, Func<bool> done, Action work) => RunSoloOkStep($"STEP4A_VHL_{step}", done, work);
        bool GroupFarm(string step, ClassType role, Func<bool> done, Action farm, string? map = null) =>
            RunGroupFarmStep($"STEP4A_VHL_{step}", role, done, () =>
            {
                core.AddDrop(Nation.bagDrops);
                farm();
            }, map);
        // Materials for every 5660 round still possible today, capped by the item's max stack.
        bool RoundFarm(string step, ClassType role, string item, int perRound, int maxStack, Action<int> farm,
            string? map = null)
        {
            int Needed() => Math.Min(maxStack, perRound * Rounds());
            return GroupFarm(step, role, () => Rounds() == 0 || Has(item, Needed()), () => farm(Needed()), map);
        }
        int ApprovalFavorNeeded() => Math.Min(5000, 300 * Rounds());

        // ---- Accept requirements (kept) and the bulk of the 5660 materials ----
        if (!GroupFarm("VOUCHER_NONMEM", ClassType.Farm, () => Rounds() == 0 || Has(voucher),
                () => FarmNationViaHydraSupplies(voucher, 1, false, () => Nation.FarmVoucher(false)), HydraSuppliesMap)
            || !RunCoordinatedHuntStep("STEP4A_VHL_HADEAN_ONYX", 0, "tercessuinotlim", "Shadow of Nulgath", onyx, 1,
                isTemp: false, role: ClassType.Boss, cell: "m4", pad: "Right", acceptQuest: false,
                beforeHunt: c => c.AddDrop(onyx), isEnabled: () => Rounds() > 0 && !Has(onyx))
            || !RoundFarm("UNI13", ClassType.Farm, Nation.Uni(13), 1, 13,
                q => FarmNationViaHydraSupplies(Nation.Uni(13), q, false, () => Nation.FarmUni13(q)), HydraSuppliesMap)
            || !RoundFarm("GEM_OF_NULGATH", ClassType.Farm, "Gem of Nulgath", 20, 1000,
                q => FarmNationViaHydraSupplies("Gem of Nulgath", q, true, () => Nation.FarmGemofNulgath(q)), HydraSuppliesMap)
            || !RoundFarm("TAINTED_GEM", ClassType.Farm, "Tainted Gem", 100, 1000,
                q => FarmNationViaHydraSupplies("Tainted Gem", q, true, () => Nation.FarmTaintedGem(q)), HydraSuppliesMap)
            || !RoundFarm("EMBLEM", ClassType.Farm, "Emblem of Nulgath", 20, 500, q => Nation.EmblemofNulgath(q))
            || !GroupFarm("APPROVAL_FAVOR", ClassType.Farm,
                () => Rounds() == 0
                    || (Has("Nulgath's Approval", ApprovalFavorNeeded()) && Has("Archfiend's Favor", ApprovalFavorNeeded())),
                () => Nation.ApprovalAndFavor(ApprovalFavorNeeded(), ApprovalFavorNeeded()))
            // Nulgath Shaped Chocolate: 2M gold each (/citadel), one per round.
            || !RunCoordinatedGoldStep("STEP4A_VHL_GOLD",
                (int)Math.Min(int.MaxValue, 2_000_000L * Math.Max(0, Rounds() - OwnedQuantity(NulgathChocolate))),
                () => Rounds() == 0))
            return false;

        // ---- 5660 rounds, 2 per batch (Essence of Nulgath: 50 per round, max stack 100) ----
        void DoChallengeRound()
        {
            core.AddDrop(Nation.bagDrops);
            core.AddDrop(RoentgeniumName);
            foreach (string reward in VhlChallengeRewards.Where(r => !Has(r)))
                core.AddDrop(reward);
            UnbankIfOwned(EldersBloodName, voucher, onyx, Nation.Uni(13), "Gem of Nulgath", "Tainted Gem",
                "Emblem of Nulgath", "Essence of Nulgath", "Nulgath's Approval", "Archfiend's Favor", NulgathChocolate,
                "Black Knight Orb", "Aelita's Emerald");

            // Normally all present (group steps above); the official farms cover any shortfall.
            SetClass(ClassType.Farm);
            Nation.FarmUni13(1);
            Nation.FarmGemofNulgath(20);
            Nation.FarmTaintedGem(100);
            Nation.EmblemofNulgath(20);
            Nation.EssenceofNulgath(50);
            Nation.ApprovalAndFavor(300, 300);
            // Black Knight Orb (max stack 1): 4 old bosses, trivial at Lv100.
            Farm.BlackKnightOrb();
            if (!Has("Aelita's Emerald"))
                Adv.BuyItem("yulgar", 16, "Aelita's Emerald");
            if (!Has(NulgathChocolate))
                Adv.BuyItem("citadel", 44, 38316, shopItemID: 22367);

            core.EnsureAccept(5660);
            core.EnsureComplete(5660);
            Bot.Wait.ForPickup(RoentgeniumName);
            core.ToBank(VhlChallengeRewards);
        }

        for (int batch = 1; batch <= 13 && !Bot.ShouldExit; batch++)
        {
            if (Army.AllPlayersSatisfy($"STEP4A_VHL_ROENT_B{batch}_CHECK", () => Rounds() == 0))
                break;

            int batchTarget = OwnedQuantity(RoentgeniumName) + Math.Min(2, Rounds());
            int BatchRounds() => Math.Min(Rounds(), Math.Max(0, batchTarget - OwnedQuantity(RoentgeniumName)));
            bool BatchDone() => BatchRounds() == 0;

            if (!GroupFarm($"ROENT_B{batch}_ESSENCE", ClassType.Farm,
                    () => BatchDone() || Has("Essence of Nulgath", 50 * BatchRounds()),
                    () => Nation.EssenceofNulgath(50 * BatchRounds()), "tercessuinotlim")
                || !Solo($"ROENT_B{batch}_TURNIN", BatchDone, () =>
                {
                    while (!Bot.ShouldExit && !BatchDone())
                    {
                        int before = OwnedQuantity(RoentgeniumName);
                        DoChallengeRound();
                        if (OwnedQuantity(RoentgeniumName) <= before)
                            break; // turn-in failed: the step's retry handles it
                    }
                }))
                return false;
        }

        // ---- Void Crystal A (5660 gives 20 Unidentified 10 per round, so after the rounds) ----
        if (!GroupFarm("CRYSTAL_A_UNI10", ClassType.Farm, () => !NeedCrystalA() || Has(Nation.Uni(10), 200),
                () => Nation.FarmUni10(200))
            || !GroupFarm("CRYSTAL_A_TAINTED_GEM", ClassType.Farm, () => !NeedCrystalA() || Has("Tainted Gem", 200),
                () => FarmNationViaHydraSupplies("Tainted Gem", 200, true, () => Nation.FarmTaintedGem(200)), HydraSuppliesMap)
            || !GroupFarm("CRYSTAL_A_DARK_CRYSTAL_SHARD", ClassType.Boss, () => !NeedCrystalA() || Has("Dark Crystal Shard", 200),
                () => FarmNationViaHydraSupplies("Dark Crystal Shard", 200, true, () => Nation.FarmDarkCrystalShard(200)), HydraSuppliesMap)
            || !GroupFarm("CRYSTAL_A_GEM_OF_NULGATH", ClassType.Farm, () => !NeedCrystalA() || Has("Gem of Nulgath", 150),
                () => FarmNationViaHydraSupplies("Gem of Nulgath", 150, true, () => Nation.FarmGemofNulgath(150)), HydraSuppliesMap)
            || !Solo("CRYSTAL_A_BUY", () => !NeedCrystalA(), () =>
            {
                UnbankIfOwned(Nation.Uni(10), "Tainted Gem", "Dark Crystal Shard", "Gem of Nulgath");
                Adv.BuyItem("tercessuinotlim", 1355, crystalA);
            }))
            return false;

        // ---- Void Crystal B (2 Elders' Blood: bought only when they are there, else skipped for today) ----
        if (!GroupFarm("CRYSTAL_B_DIAMOND", ClassType.Farm, () => !NeedCrystalB() || Has("Diamond of Nulgath", 200),
                () => FarmNationViaHydraSupplies("Diamond of Nulgath", 200, true, () => Nation.FarmDiamondofNulgath(200)), HydraSuppliesMap)
            || !GroupFarm("CRYSTAL_B_BLOOD_GEM", ClassType.Boss, () => !NeedCrystalB() || Has("Blood Gem of the Archfiend", 30),
                () => Nation.FarmBloodGem(30))
            || !GroupFarm("CRYSTAL_B_TOTEM", ClassType.Boss, () => !NeedCrystalB() || Has("Totem of Nulgath", 15),
                () => Nation.FarmTotemofNulgath(15))
            || !Solo("CRYSTAL_B_BUY", () => !NeedCrystalB() || OwnedQuantity(EldersBloodName) < 2, () =>
            {
                UnbankIfOwned(EldersBloodName, "Diamond of Nulgath", "Blood Gem of the Archfiend", "Totem of Nulgath");
                Adv.BuyItem("tercessuinotlim", 1355, crystalB);
            }))
            return false;

        // ---- Void Highlord ----
        if (!Solo("BUY", () => HasVoidHighlord() || OwnedQuantity(RoentgeniumName) < 15 || !Has(crystalA) || !Has(crystalB),
                () =>
                {
                    UnbankIfOwned(RoentgeniumName, crystalA, crystalB);
                    Adv.BuyItem("tercessuinotlim", 1355, "Void Highlord");
                }))
            return false;

        if (!HasVoidHighlord())
            core.Logger($"Void Highlord: not enough Elders' Blood yet ({OwnedQuantity(RoentgeniumName)}/15 Roentgenium, "
                + $"Void Crystal B: {(Has(crystalB) ? "ok" : "missing")}). Skipping for today; a later run continues it.");

        RankUpClassForArmy("Void Highlord");
        return !Bot.ShouldExit;
    }
    #endregion Step 4A: Void Highlord + Roentgenium of Nulgath (coordinated)

    #region Step 4A: Arcana Invoker (coordinated)
    // Arcana Invoker (official ArcanaInvoker[Non-Insignia].cs + ArcanaInvokerResourceMerge, 9693-9697) split per
    // ingredient (.agents/plans/ai-split.md): 21 tarot cards merged in /arcana (shop 2434), recipes from the wiki
    // (Arcana Invoker Resource Shop; the Arcana's Debris route needs weekly Ultra insignias, left out like the
    // official). Each ingredient is one objective: boss drops in a shared room with the Boss composition, mob farms
    // with Farm, merge-shop items through the official merge (solo with helpers). Stories run the official method.
    private static readonly GooseMerge AIGooseMerge = new();
    private static readonly BrightForestMerge AIBrightForestMerge = new();
    private static readonly DoomLegacyMerge AIDoomLegacyMerge = new();
    private static readonly CelestialChallengerMerge AICelestialChallengerMerge = new();
    private static readonly SpoilsofLightMerge AISpoilsofLightMerge = new();
    private static readonly CrocriverMerge AICrocriverMerge = new();
    private static readonly SuperSlayinMerge AISuperSlayinMerge = new();
    private static readonly DreampalaceMerge AIDreampalaceMerge = new();
    private static readonly BonecastleMerge AIBonecastleMerge = new();
    private static readonly CelestialRealmMerge AICelestialRealmMerge = new();
    private static readonly ThreeLittleWolvesHousesMerge AIThreeLittleWolvesMerge = new();
    private static readonly MoonlightKhopeshMerge AIMoonlightKhopeshMerge = new();
    private static readonly ShadowMerge AIShadowMerge = new();
    private static readonly ThirdspellMerge AIThirdspellMerge = new();
    private static readonly PotionBuyer AIPotionBuyer = new();
    private static readonly CoreAstravia AIAstravia = new();
    private static readonly CoreShadowofDoom AIShadowofDoom = new();
    private static readonly FableForest AIFableForest = new();
    private static readonly VoidRefuge AIVoidRefuge = new();
    private static readonly CoreSepulchure AISepulchureSaga = new();

    private static readonly string[] ArcanaCards =
    {
        "0 - The Fool's Humble Beginnings", "1 - The Magician's Desire", "2 - The High Priestess' Intuition",
        "3 - The Empress' Initiative", "4 - The Emperor's Authority", "5 - The Hierophant's Servitude",
        "6 - The Lovers' Embrace", "7 - The Chariot's Triumph", "8 - Justice's Righteousness", "9 - The Hermit's Solitude",
        "10 - Wheel of Fortune's Destiny", "11 - Strength's Fortitude", "12 - The Hanged Man's Discernment",
        "13 - Death's Mortality", "14 - Temperance's Frugality", "15 - Devilish Temptation", "16 - The Tower's Upheaval",
        "17 - The Star's Hope", "18 - The Moon's Illusion", "19 - The Sun's Optimism", "20 - Judgement's Absolution",
        "21 - The World's Voyage",
    };

    // QuestData: 9693 = cards 0-4, 9694 = 5-9, 9695 = 10-14, 9696 = 15-20, 9697 = 21.
    private static int ArcanaCardQuest(int card) => card <= 4 ? 9693 : card <= 9 ? 9694 : card <= 14 ? 9695 : card <= 20 ? 9696 : 9697;

    private bool RunStep4AArcanaInvoker()
    {
        CoreBots core = CoreBots.Instance;
        const string ai = "Arcana Invoker";
        bool HasAI() => core.CheckInventory(ai, 1, toInv: false);
        bool Has(string item, int quant = 1) => core.CheckInventory(item, quant, toInv: false);
        bool QDone(int questId) => core.isCompletedBefore(questId, log: false);
        bool NeedCard(int card) => !HasAI() && !QDone(ArcanaCardQuest(card)) && !Has(ArcanaCards[card]);
        bool NeedAny() => !HasAI() && !QDone(9697);

        if (Army.AllPlayersSatisfy("STEP4A_AI_ALL_HAVE", HasAI))
        {
            RankUpClassForArmy(ai);
            return !Bot.ShouldExit;
        }

        bool Solo(string step, Func<bool> done, Action work, ClassType loadout = ClassType.Solo) =>
            RunSoloOkStep($"STEP4A_AI_{step}", done, () =>
            {
                PrepareCombatLoadoutForArmy(loadout);
                work();
            });
        // Stories: official method once per run (their own done checks make a rerun cheap).
        HashSet<string> storiesRun = new();
        bool StoryStep(string step, int lastQuest, Func<bool> needed, Action story) =>
            Solo(step, () => !needed() || (lastQuest > 0 && QDone(lastQuest)) || storiesRun.Contains(step), () =>
            {
                storiesRun.Add(step);
                story();
            }, ClassType.Farm);
        // One ingredient of one card: farmed in the shared room until this account has the quantity.
        bool Ing(int card, string key, string item, int quant, ClassType role, string? map, Action farm) =>
            RunGroupFarmStep($"STEP4A_AI_C{card}_{key}", role, () => !NeedCard(card) || Has(item, quant), () =>
            {
                core.AddDrop(item);
                UnbankIfOwned(item);
                farm();
            }, map);
        bool Drop(int card, string key, string map, string monster, string item, int quant,
            ClassType role = ClassType.Boss, string? cell = null, string? pad = null, Action? before = null) =>
            Ing(card, key, item, quant, role, map, () =>
            {
                before?.Invoke();
                if (cell != null && pad != null)
                    core.KillMonster(map, cell, pad, monster, item, quant, isTemp: false);
                else
                    core.HuntMonster(map, monster, item, quant, isTemp: false);
            });
        bool DropById(int card, string key, string map, int monsterMapId, string item, int quant) =>
            Ing(card, key, item, quant, ClassType.Boss, map, () => core.HuntMonsterMapID(map, monsterMapId, item, quant, isTemp: false));
        bool Merge(int card, string key, string item, Action buy) =>
            Solo($"C{card}_{key}", () => !NeedCard(card) || Has(item), () =>
            {
                UnbankIfOwned(item);
                buy();
            });
        bool QuestLoop(int card, string key, string item, int quant, int questId, string? map, Action round) =>
            Ing(card, key, item, quant, ClassType.Farm, map, () =>
            {
                core.RegisterQuests(questId);
                try
                {
                    while (!Bot.ShouldExit && !core.CheckInventory(item, quant))
                    {
                        round();
                        Bot.Wait.ForPickup(item);
                    }
                }
                finally
                {
                    core.CancelRegisteredQuests();
                }
            });
        bool Potion(int card, string key, string potion, int quant) =>
            Solo($"C{card}_{key}", () => !NeedCard(card) || Has(potion, quant),
                () => AIPotionBuyer.INeedYourStrongestPotions(new[] { potion }, new[] { true }, quant, true, true), ClassType.Farm);

        const ClassType F = ClassType.Farm;

        // ---- Prerequisite stories (official methods, helpers follow) ----
        if (!StoryStep("STORY_DARKON_THE_WORLD", 8733, NeedAny, () => AIAstravia.TheWorld())
            || !StoryStep("STORY_SHADOW_OF_DOOM", 0, NeedAny, () => AIShadowofDoom.DoAll())
            || !StoryStep("STORY_FABLE_FOREST", 3313, NeedAny, () => AIFableForest.StoryLine())
            || !StoryStep("STORY_SUNLIGHT_ZONE", 0, NeedAny, () => AOR.SunlightZone())
            || !StoryStep("STORY_SEPULCHURE_SAGA", 0, NeedAny, () => AISepulchureSaga.CompleteSS()))
            return false;

        // ---- 0: dropped in /oaklore during 9693 ----
        if (!Ing(0, "FOOL", ArcanaCards[0], 1, F, "oaklore", () =>
                {
                    core.EnsureAccept(9693);
                    core.KillMonster("oaklore", "r1", "Spawn", "Undead Infantry", ArcanaCards[0], 1, isTemp: false);
                }))
            return false;

        bool ok =
            // 1 - The Magician's Desire
            Ing(1, "STAFF_OF_INVERSION", "Staff of Inversion", 1, ClassType.Boss, "escherion",
                () => core.KillEscherion("Staff of Inversion", isTemp: false))
            && Merge(1, "BATTLEMAGE_ARMOR", "BattleMage Armor", () => Adv.BuyItem("castleroof", 749, "BattleMage Armor", 1, shopItemID: 12773))
            && Drop(1, "NIGHTLOCKE_STAFF", "aqw3d", "Nightlocke Staff", "Nightlocke War Staff", 1, cell: "r13", pad: "Left")
            && Drop(1, "CALAMITOUS_WARLIC", "ruinedcrown", "Calamitous Warlic", "Calamitous Warlic's Tome", 1, cell: "r10", pad: "Left")
            // 2 - The High Priestess' Intuition
            && Drop(2, "DISHPAN_CLERIC", "cleric", "Chaos Dragon", "Dishpan Cleric Costume", 1, cell: "Frame3", pad: "Left")
            && Merge(2, "CHAOTIC_HEALER", "Chaotic Healer", () => Adv.BuyItem("newfinale", 891, "Chaotic Healer"))
            && Merge(2, "BATTLE_CLERIC", "Battle Cleric of the Dragon", () => TTMerge.BuyAllMerge("Battle Cleric of the Dragon"))
            && Drop(2, "AMIA", "fotia", "Amia the Cult Leader", "Amia's Cult Secret", 2, cell: "r6", pad: "Left")
            // 3 - The Empress' Initiative
            && Merge(3, "QUEENS_SAGE_SCYTHE", "Queen's Sage Scythe", () => AIGooseMerge.BuyAllMerge("Queen's Sage Scythe"))
            && Merge(3, "SHADOWFLAME_EMPRESS", "ShadowFlame Empress", () => AIBrightForestMerge.BuyAllMerge("ShadowFlame Empress"))
            && Drop(3, "QUEEN_OF_MONSTERS", "transformation", "Queen of Monsters", "Fragment of the Queen", 10,
                before: () => Bot.Quests.UpdateQuest(8094))
            && DropById(3, "EMPRESS_FINGER", "firstobservatory", 13, "Empress' Finger's Ring", 3)
            // 4 - The Emperor's Authority
            && Drop(4, "LAKEN", "evilwarnul", "Laken", "King Klunk's Crown", 1)
            // Na'al: /infernalarena is a 1-player map, so story and buy stay per account, with InfernalArenaLW's fights.
            && Merge(4, "CROWNED_SKULL", "Crowned Skull of Na'al", () =>
                {
                    if (RunInfernalArenaStoryLW())
                        Adv.BuyItem("infernalarena", 2336, "Crowned Skull of Na'al");
                })
            && Merge(4, "ZEALOUS_CROWN", "Zealous Crown", () => AIDoomLegacyMerge.BuyAllMerge("Zealous Crown"))
            && Drop(4, "LICH_EMPEROR", "warundead", "Lich Emperor", "Lich Emperor's Catalyst", 4)
            // 5 - The Hierophant's Servitude
            && Drop(5, "XAVIER_LIONFANG", "poisonforest", "Xavier Lionfang", "Divine Elixir", 55)
            && Merge(5, "BLESSED_ABEZETH", "Blessed Abezeth", () => AICelestialChallengerMerge.BuyAllMerge("Blessed Abezeth"))
            && Merge(5, "INQUISITOR_OF_LIGHT", "Inquisitor of the Light", () => AISpoilsofLightMerge.BuyAllMerge("Inquisitor of the Light"))
            && Drop(5, "CHAOSWEAVER_CLERIC", "chaosweb", "ChaosWeaver Cleric", "Chaos Weaver Cleric's Doctrine", 5)
            // 6 - The Lovers' Embrace
            && Drop(6, "PLATINUM_MECH_DRAGON", "battlewedding", "Platinum Mech Dragon", "Love Token", 666, F)
            && Drop(6, "VOREFAX", "portalmazec", "Vorefax ", "Time Heart", 166)
            && Drop(6, "VALSARIAN", "pride", "Valsarian", "Storm Heart", 6)
            && Drop(6, "MERCUTIO", "mercutio", "Mercutio", "Mercutio's Heart", 66)
            // 7 - The Chariot's Triumph
            && Ing(7, "RACING_TROPHY", "Racing Trophy", 300, F, null, () =>
                {
                    while (!Bot.ShouldExit && !core.CheckInventory("Racing Trophy", 300))
                    {
                        core.ChainComplete(746);
                        Bot.Wait.ForPickup("Racing Trophy");
                    }
                })
            && Merge(7, "SPHINX_SENTINEL", "Sphinx Sentinel", () => AICrocriverMerge.BuyAllMerge("Sphinx Sentinel"))
            && Drop(7, "LUCID_NIGHTMARE", "deadmoor", "Lucid Nightmare", "Dread Deadmoor BattleAxe", 1)
            && Drop(7, "SMU_BRUTALCORN", "ultrabrutalcorn", "SMU BrutalCorn", "SMU Brutalcorn's Horn", 77)
            // 8 - Justice's Righteousness
            && Ing(8, "OUROBOROS_SCALE", "Ouroboros Scale", 88, ClassType.Boss, "camlan", () => FarmOuroborosScale(88))
            && Drop(8, "IMBALANCED_MAGE", "lightoviacave", "Imbalanced Mage", "Libran Scales", 1, F)
            && Drop(8, "SEPULCHUROTH", "shadowstrike", "Sepulchuroth", "Akriloth's Scale", 888)
            && Drop(8, "ARCHFIEND_DRAGONKNIGHT", "underlair", "ArchFiend DragonKnight", "ArchFiend DragonKnight's Scale", 8)
            // 9 - The Hermit's Solitude
            && Drop(9, "FA", "garden", "Fa", "Fa's Gamer Fuel", 99)
            && Drop(9, "MAJOR_MUSHROOM", "mverse", "Major Mushroom", "ARTX 3090 Controller", 1)
            && Drop(9, "SOULSEEKER", "marsh2", "Soulseeker", "Soulseeker's Grim Hood", 1, F)
            && Drop(9, "NOTHING", "pocketdimension", "Nothing", "Nothing's Solus", 999, F)
            // 10 - Wheel of Fortune's Destiny
            && Drop(10, "LUCKY", "pilgrimage", "Lucky", "Lucky Pet", 1)
            && QuestLoop(10, "SECOND_CHANCE_COIN", "Second Chance Coin", 10, 7781, "yokaigrave", () =>
                {
                    Adv.BuyItem("onsen", 1926, "Gachapon Coin", Log: false);
                    core.HuntMonster("yokaigrave", "Skello Kitty", "Skello Kitty Bone", log: false);
                })
            && Drop(10, "TREASURE_CHEST", "finalbattle", "*", "Treasure Chest", 250, F, "r2", "Left")
            && Drop(10, "ULTRA_LOBTHULHU", "ultralob", "Ultra Lobthulhu", "Ultra Lobthulu's Fortune", 100)
            // 11 - Strength's Fortitude
            && Merge(11, "MARTIAL_ARTIST_GI", "Enchanted Martial Artist's Gi", () => AISuperSlayinMerge.BuyAllMerge("Enchanted Martial Artist's Gi"))
            && Merge(11, "STRONG_AXE_OF_GOLMOTH", "Strong Axe of Golmoth", () => AIDreampalaceMerge.BuyAllMerge("Strong Axe of Golmoth"))
            && Potion(11, "FORTITUDE_TONIC", "Fortitude Tonic", 11)
            && Drop(11, "STRONG_DRAG", "dracocon", "Strong Drag", "Strong Drag's Intact Wing", 11)
            // 12 - The Hanged Man's Discernment
            && Drop(12, "HIGH_LEGION_INQUISITOR", "archportal", "High Legion Inquisitor", "Chained Rune Bonebreakers", 1)
            && DropById(12, "NOBLE_SACRIFICE", "necrodungeon", 48, "Noble Sacrifice", 1)
            && Drop(12, "ZEUSTER", "battlefowl", "Zeuster Projection", "The Answer", 1)
            && Drop(12, "ASTERO", "fortressdelve", "Astero", "Astero's Insight", 12)
            // 13 - Death's Mortality
            && Drop(13, "DEATH", "shadowattack", "Death", "Death's Oversight", 10, cell: "Boss", pad: "Left")
            && Drop(13, "DEATH_PIT_MEDAL", "deathpit", "Training Dummy", "Death Pit Arena Medal", 250, F)
            && Merge(13, "ENCHANTED_DEATHKNIGHT", "Enchanted DeathKnight", () => AIBonecastleMerge.BuyAllMerge("Enchanted DeathKnight"))
            && Drop(13, "SUPER_DEATH", "superdeath", "Super Death", "Super Death's Scythe Fragment", 13)
            // 14 - Temperance's Frugality
            && Merge(14, "CELESTIAL_WINGS", "Celestial Wings of Guiding", () => AICelestialRealmMerge.BuyAllMerge("Celestial Wings of Guiding"))
            && QuestLoop(14, "BLESSED_COFFEE_CUP", "Blessed Coffee Cup", 1, 5405, "sandsea",
                () => core.HuntMonster("sandsea", "Oasis Monkey", "Pally Luwak Beans", log: false))
            && Drop(14, "JON_SNOW", "snowmore", "Jon S'NOOOOOOO", "Northern Crown", 10)
            && Drop(14, "AZKORATH", "infernalspire", "Azkorath", "Azkorath's Wing", 14)
            // 15 - Devilish Temptation
            && Drop(15, "DAGE_THE_LICH", "fiendpast", "Dage the Lich", "Fiendish Outlaw", 1)
            && StoryStep("STORY_VOID_REFUGE", 9531, () => NeedCard(15), () => AIVoidRefuge.Storyline())
            && QuestLoop(15, "FIENDISH_REMAINS", "Fiendish Remains", 50, 9532, "voidrefuge", () =>
                {
                    core.HuntMonster("voidrefuge", "Paladin Ascendant", "Sussurating Helm", 3, log: false);
                    core.HuntMonster("voidrefuge", "Nation Outrider", "Scarred Coin", 8, log: false);
                    core.HuntMonster("voidrefuge", "Carnage", "Carnage's Ichor", log: false);
                })
            && Drop(15, "BLACKRAWK", "ashfallcamp", "Blackrawk", "Glass Horns", 1)
            && Drop(15, "FIEND_CHAMPION", "originul", "Fiend Champion", "Fiend Champion's Spike", 15)
            // 16 - The Tower's Upheaval
            && QuestLoop(16, "EARTH_STONE", "Earth Stone", 500, 3317, "fableforest", () =>
                {
                    core.HuntMonster("fableforest", "Earth Elemental", "Earth Aura", 5, log: false);
                    core.HuntMonster("fableforest", "Undead Satyr", "Satyr Hoof", 5, log: false);
                })
            && Solo("C16_DRAGON_RUNESTONE", () => !NeedCard(16) || Has("Dragon Runestone", 20), () => Farm.DragonRunestone(20), F)
            && Merge(16, "ARCANGROVE_TOWER_HOUSE", "Arcangrove Tower House", () => AIThreeLittleWolvesMerge.BuyAllMerge("Arcangrove Tower House"))
            && Drop(16, "NEVANNA", "gaiazor", "Nevanna", "Nevanna's Revelation", 16)
            // 17 - The Star's Hope
            && Drop(17, "STAR_SPRITES", "starsinc", "Star Sprites", "Star Scrap", 500, F)
            && Drop(17, "TRAINING_PARTNER", "herolobby", "Training Partner", "Rising Star Token", 116)
            && Drop(17, "ETERNAL_DRAGON", "deadlines", "Eternal Dragon", "Dark Stars", 1)
            && Drop(17, "STAR_SAPPHIRE", "skytower", "Star Sapphire", "Star Sapphire Fragment", 17)
            // 18 - The Moon's Illusion
            && Drop(18, "MOON_ROCK", "lunacove", "*", "Moon Rock Fragments", 300, F, "r2", "Right")
            && Drop(18, "MARCHOSIAS", "marchosiasfight", "Marchosias", "Blood Moon Warrior", 1)
            && Merge(18, "CELESTIAL_KHOPESH", "Celestial Khopesh", () => AIMoonlightKhopeshMerge.BuyAllMerge("Celestial Khopesh"))
            && Drop(18, "THE_MOON", "astravia", "The Moon", "The Moon's Reflection", 18, before: () => Bot.Quests.UpdateQuest(8000))
            // 19 - The Sun's Optimism
            && Drop(19, "TITANIC_PALADIN", "titanattack", "Titanic Paladin", "Golden Sun Seal", 190)
            && Ing(19, "SUN_ZONE_CHIT", "Sun Zone Chit", 190, F, "sunlightzone", () => FarmSunZoneChits(190))
            && Merge(19, "ARMOR_OF_THE_SUN", "Armor of the Sun", () => AIThirdspellMerge.BuyAllMerge("Armor of the Sun"))
            && Drop(19, "THE_SUN", "astraviacastle", "The Sun", "The Sun's Enlightenment", 19, before: () => Bot.Quests.UpdateQuest(8256))
            // 20 - Judgement's Absolution
            && Drop(20, "TRUMPETER", "astraviajudge", "Trumpeter", "Trumpet", 1)
            && Potion(20, "JUDGMENT_TONIC", "Judgment Tonic", 20)
            && Merge(20, "LANCE_OF_DOOM_REBORN", "Enchanted Lance of Doom Reborn", () => AIShadowMerge.BuyAllMerge("Enchanted Lance of Doom Reborn"))
            && Drop(20, "MINOS", "judgement", "Minos", "Minos' Sentence", 20)
            // 21 - The World's Voyage: 22 of each Darkon currency
            && Ing(21, "DARKONS_RECEIPT", "Darkon's Receipt", 22, F, null, () => Darkon.FarmReceipt(22))
            && Ing(21, "TEETH", "Teeth", 22, F, null, () => Darkon.Teeth(22))
            && Ing(21, "LAS_GRATITUDE", "La's Gratitude", 22, F, null, () => Darkon.LasGratitude(22))
            && Ing(21, "ASTRAVIAN_MEDAL", "Astravian Medal", 22, F, null, () => Darkon.AstravianMedal(22))
            && Ing(21, "A_MELODY", "A Melody", 22, F, null, () => Darkon.AMelody(22))
            && Ing(21, "BANDITS_CORRESPONDENCE", "Bandit's Correspondence", 22, F, null, () => Darkon.BanditsCorrespondence(22))
            && Ing(21, "SUKIS_PRESTIGE", "Suki's Prestige", 22, F, null, () => Darkon.SukisPrestiege(22))
            && Ing(21, "ANCIENT_REMNANT", "Ancient Remnant", 22, F, null, () => Darkon.AncientRemnant(22))
            && Ing(21, "MOURNING_FLOWER", "Mourning Flower", 22, F, null, () => Darkon.WheelofFortune(22, 0))
            && Ing(21, "UNFINISHED_MUSICAL_SCORE", "Unfinished Musical Score", 22, F, null, () => Darkon.UnfinishedMusicalScore(22));
        if (!ok)
            return false;

        // ---- Card merges (shop 2434) and the five quests ----
        for (int card = 1; card < ArcanaCards.Length && !Bot.ShouldExit; card++)
        {
            int c = card;
            if (!Solo($"C{c}_MERGE", () => !NeedCard(c), () => Adv.BuyItem("arcana", 2434, ArcanaCards[c]), ClassType.Farm))
                return false;
        }

        foreach ((int questId, int first, int last) in new[] { (9693, 0, 4), (9694, 5, 9), (9695, 10, 14), (9696, 15, 20), (9697, 21, 21) })
        {
            if (!RunCoordinatedTurnInStep($"STEP4A_AI_{questId}_TURNIN", () => HasAI() || QDone(questId),
                    () => HasAI() || QDone(questId), () =>
                    {
                        UnbankIfOwned(ArcanaCards[first..(last + 1)]);
                        core.EnsureAccept(questId);
                        core.EnsureComplete(questId);
                    }))
                return false;
        }

        if (!Solo("CLASS_BUY", HasAI, () => Adv.BuyItem("arcana", 2436, ai), ClassType.Farm))
            return false;

        RankUpClassForArmy(ai);
        return !Bot.ShouldExit;
    }

    // Infernal Arena story (9356-9377) with InfernalArenaLW (user 2026-12-03: use it wherever /infernalarena is
    // needed). Its story runner is private, so this mirrors it: Celestial Arena + the standard fights, then the five
    // custom boss fights through LW's public farms (ArchPaladin; Shaman for Azalith's Scythe; standard fallback).
    private bool RunInfernalArenaStoryLW()
    {
        CoreBots core = CoreBots.Instance;
        if (core.isCompletedBefore(9377, log: false))
            return true;

        if (!core.isCompletedBefore(9372, log: false))
        {
            CelestialArenaStory.DoAll();
            string[] standard =
            {
                "Infernal Mage", "Infernal Revenger", "Infernal Harbinger", "First Fallen", "Fallen Warlord",
                "Malicious Maw", "Wicked Rotfinger", "Dark Devourax", "Corrupt Terror", "Infernal Abominator",
                "Twisted Harpy", "Infernal Izotz", "Infernal Krampus", "Destructive Defiler", "Infernal Naga",
                "Accursed Agape", "Accursed Apephyrx",
            };
            for (int i = 0; i < standard.Length && !Bot.ShouldExit; i++)
                Story.KillQuest(9356 + i, "infernalarena", standard[i]);
        }

        (int Quest, string Item, Action<string, int, bool> Fight)[] bosses =
        {
            (9373, "Duo Construct Defeated", InfernalLW.FarmDeadlyDuo),
            (9374, "Cervus Construct Defeated", InfernalLW.FarmCervusMalus),
            (9375, "Key Construct Defeated", InfernalLW.FarmKeyOfSholemoh),
            (9376, "Scythe Construct Defeated", InfernalLW.FarmAzalithsScythe),
            (9377, "Na'al Defeated", InfernalLW.FarmNaal),
        };
        foreach ((int quest, string item, Action<string, int, bool> fight) in bosses)
        {
            if (Bot.ShouldExit)
                return false;
            if (core.isCompletedBefore(quest, log: false))
                continue;
            core.EnsureAccept(quest);
            fight(item, 1, true);
            core.EnsureComplete(quest);
            if (!core.isCompletedBefore(quest, log: false))
                return false;
        }
        return true;
    }

    // ArcanaInvokerResourceMerge "Ouroboros Scale": quest 9443 in /camlan r9; Bellona (MapID 22) and Sleih (23)
    // drop the temp items, Metamorphosis Maw the last one. Same priority order as the official.
    private void FarmOuroborosScale(int quant)
    {
        CoreBots core = CoreBots.Instance;
        core.RegisterQuests(9443);
        try
        {
            while (!Bot.ShouldExit && !core.CheckInventory("Ouroboros Scale", quant))
            {
                if (Bot.Map.Name != "camlan")
                    core.Join("camlan");
                if (Bot.Player.Cell != "r9")
                    core.Jump("r9", "Left");
                bool bellona = Bot.Monsters.CurrentAvailableMonsters?.Any(m => m?.Alive == true && m.MapID == 22) == true;
                bool sleih = Bot.Monsters.CurrentAvailableMonsters?.Any(m => m?.Alive == true && m.MapID == 23) == true;
                if (Bot.TempInv.Contains("Bellona's Edict of War") && bellona)
                    Bot.Combat.Attack(22);
                else if (Bot.TempInv.Contains("Sleih's Changeling Records") && sleih)
                    Bot.Combat.Attack(23);
                else if (bellona)
                    Bot.Combat.Attack(22);
                else if (sleih)
                    Bot.Combat.Attack(23);
                Bot.Sleep(200);
                if (Bot.TempInv.Contains("Bellona's Edict of War") && Bot.TempInv.Contains("Sleih's Changeling Records"))
                    core.HuntMonster("camlan", "Metamorphosis Maw", "Alchemic Snake Scale", log: false);
            }
        }
        finally
        {
            core.CancelRegisteredQuests();
        }
    }

    // ArcanaInvokerResourceMerge "Sun Zone Chit": quest 9252, bigger samples while far from the target.
    private void FarmSunZoneChits(int quant)
    {
        CoreBots core = CoreBots.Instance;
        while (!Bot.ShouldExit && !core.CheckInventory("Sun Zone Chit", quant))
        {
            bool far = quant - Bot.Inventory.GetQuantity("Sun Zone Chit") >= 35;
            core.EnsureAccept(9252);
            core.HuntMonster("sunlightzone", "Marine Snow", "Marine Sample", far ? 5 : 1);
            core.KillMonster("sunlightzone", "r9", "left", "*", "seraphic sample", far ? 50 : 10);
            core.KillMonster("sunlightzone", "r8", "left", "*", "infernal sample", far ? 50 : 10);
            core.EnsureCompleteMulti(9252);
            Bot.Wait.ForPickup("Sun Zone Chit");
        }
    }
    #endregion Step 4A: Arcana Invoker (coordinated)

    private bool RunStep4AValiance()
    {
        CoreBots core = CoreBots.Instance;
        bool IsValianceDone() => core.isCompletedBefore(8741, log: false);

        if (
            !RunCoordinatedBlacksmithingRankStep(
                "STEP4A_VALIANCE_BS_RANK10",
                10,
                55,
                IsValianceDone
            )
        )
            return false;

        if (!Army.AllPlayersSatisfy("STEP4A_VALIANCE_ALL_DONE", IsValianceDone))
        {
            ApplySubgroupRoomSettings(4);
            try
            {
                if (
                    !RunCooperativeObjective(
                        "STEP4A_VALIANCE_UNLOCK",
                        IsValianceDone,
                        () =>
                        {
                            if (IsValianceDone())
                                return;

                            PrepareCombatLoadoutForArmy(ClassType.Solo);
                            ForgeUnlock.HerosValiance();
                        },
                        (targetPlayerNumber, targetPlayerName) =>
                        {
                            ApplyCurrentArmyRoomSettings();
                            Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Solo);
                        },
                        prepareForCombat: () =>
                        {
                            ApplyCurrentArmyRoomSettings();
                            PrepareCombatLoadoutForArmy(ClassType.Solo);
                        }
                    )
                )
                    return false;
            }
            finally
            {
                ApplyArmyRoomSettings();
            }
        }
        else if (!Army.SyncArmy("STEP4A_VALIANCE_SKIP"))
            return false;

        _lastSmartEnhancedClass = null;
        return !Bot.ShouldExit;
    }

    private bool RunStep4ARavenousAndInfernalArchFiend()
    {
        CoreBots core = CoreBots.Instance;
        bool IsRavenousDone() => core.isCompletedBefore(9560, log: false);
        bool HasInfernalArchFiend() => core.CheckInventory("Infernal ArchFiend", 1, toInv: false);
        // Skip for today (user rule 2026-12-03): the Prime Fiend Shard story needs Void Highlord, and 9559 needs
        // 10 Roentgenium (farmed in STEP4A_VHL while Elders' Blood lasts). 9555-9558 still run without them.
        bool IsRavenousDoneOrWaiting() =>
            IsRavenousDone()
            || !HasVoidHighlord()
            || (core.isCompletedBefore(9558, log: false)
                && OwnedQuantity(RoentgeniumName) < 10
                && RoentgeniumRoundsLeft() == 0);

        // Ensure 50 Bone Dust in case Prime Fiend Shard / Nulgath steps enter /tercessuinotlim.
        if (
            !RunCoordinatedCombatStep(
                "STEP4A_RAVENOUS_BONE_DUST",
                () => IsRavenousDoneOrWaiting() || core.CheckInventory("Bone Dust", 50, toInv: false),
                () => IsRavenousDoneOrWaiting() || core.CheckInventory("Bone Dust", 50, toInv: false),
                "*",
                ClassType.Farm,
                () =>
                {
                    if (IsRavenousDoneOrWaiting() || core.CheckInventory("Bone Dust", 50))
                        return;
                    core.HuntMonster("battleunderb", "Skeleton Warrior", "Bone Dust", 50, isTemp: false);
                },
                targetMap: "battleunderb"
            )
        )
            return false;

        if (!Army.AllPlayersSatisfy("STEP4A_RAVENOUS_ALL_DONE", IsRavenousDoneOrWaiting))
        {
            ApplySubgroupRoomSettings(4);
            try
            {
                if (
                    !RunCooperativeObjective(
                        "STEP4A_RAVENOUS_UNLOCK",
                        IsRavenousDoneOrWaiting,
                        () =>
                        {
                            if (IsRavenousDoneOrWaiting())
                                return;

                            PrepareCombatLoadoutForArmy(ClassType.Solo);
                            ForgeUnlock.Ravenous();
                        },
                        (targetPlayerNumber, targetPlayerName) =>
                        {
                            ApplyCurrentArmyRoomSettings();
                            Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Solo);
                        },
                        prepareForCombat: () =>
                        {
                            ApplyCurrentArmyRoomSettings();
                            PrepareCombatLoadoutForArmy(ClassType.Solo);
                        }
                    )
                )
                    return false;
            }
            finally
            {
                ApplyArmyRoomSettings();
            }
        }
        else if (!Army.SyncArmy("STEP4A_RAVENOUS_SKIP"))
            return false;

        if (
            !RunCoordinatedTurnInStep(
                "STEP4A_BUY_INFERNAL_ARCHFIEND",
                () => !IsRavenousDone() || HasInfernalArchFiend(),
                () => !IsRavenousDone() || HasInfernalArchFiend(),
                () =>
                {
                    if (!IsRavenousDone() || HasInfernalArchFiend())
                        return;

                    core.AddDrop("Infernal ArchFiend");
                    Adv.BuyItem("fiendshard", 2411, "Infernal ArchFiend");
                    Bot.Wait.ForPickup("Infernal ArchFiend");
                }
            )
        )
            return false;

        _lastSmartEnhancedClass = null;
        return !Bot.ShouldExit;
    }

    private bool RunStep4AHollowbornReapersScythe()
    {
        CoreBots core = CoreBots.Instance;
        bool HasScythe() => core.CheckInventory("Hollowborn Reaper's Scythe", 1, toInv: false);

        return RunCooperativeObjective(
            "STEP4A_HOLLOWBORN_SCYTHE",
            HasScythe,
            () =>
            {
                if (HasScythe())
                    return;

                PrepareCombatLoadoutForArmy(ClassType.Solo);
                SRM.BuyAllMerge("Hollowborn Reaper's Scythe");
            },
            (targetPlayerNumber, targetPlayerName) =>
            {
                Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Solo);
            },
            prepareForCombat: () => PrepareCombatLoadoutForArmy(ClassType.Solo)
        );
    }

    #region Step 4A: Awescended (coordinated)
    // Awe-scention (official Awescended.cs, 8035-8042 + /museum shop) split per component
    // (.agents/plans/awescended-split.md). Old stories that are trivial at Lv100 (J6, Bamboozle, Djinn Gate,
    // Silver Exalted Paladin, Hatch the Egg, BLoD) run the official method with helpers; real bosses are
    // synced Army fights. Seppy Helm, SRoD and the ADK 6798 rewards come from VDK (fallbacks only).
    // User rule (2026-12-03, as VHL): Original Drakath Armor needs 13 Dage's Scroll Fragment (daily) and
    // BLoD (Mine Crafting dailies); when they are missing, farm the rest and skip 8042 until a later run.
    private static readonly SEP AweSEP = new();
    private static readonly J6Saga AweJ6 = new();
    private static readonly Bamboozle AweBamboozle = new();
    private static readonly HatchTheEgg AweHatch = new();
    private static readonly SepulchuresOriginalHelm AweSeppy = new();
    private static readonly DrakathArmorBot AweDrakathArmor = new();

    private bool RunStep4AAwescended()
    {
        CoreBots core = CoreBots.Instance;
        string[] museumSet = { "Awescended", "Awescended Omni Armblades", "Awescended Omni Cowl", "Awescended Omni Wings" };
        bool Has(string item, int quant = 1) => core.CheckInventory(item, quant, toInv: false);
        bool QDone(int questId) => core.isCompletedBefore(questId, log: false);
        bool AweDone() => QDone(8042) && museumSet.All(i => Has(i));

        if (Army.AllPlayersSatisfy("STEP4A_AWE_ALL_DONE", AweDone))
            return !Bot.ShouldExit;

        bool Need8040() => !QDone(8040);
        bool Need8041() => !QDone(8041);
        bool Need8042() => !QDone(8042);
        bool Need8041Item(string item) => Need8041() && !Has(item);
        bool Need8042Item(string item) => Need8042() && !Has(item);

        bool Solo(string step, Func<bool> done, Action work, ClassType loadout = ClassType.Solo) =>
            RunSoloOkStep($"STEP4A_AWE_{step}", done, () =>
            {
                PrepareCombatLoadoutForArmy(loadout);
                work();
            });
        bool Hunt(string step, Func<bool> enabled, int questId, string map, string monster, string item, int quant,
            ClassType role = ClassType.Boss, string? cell = null, string? pad = null, Action<CoreBots>? before = null) =>
            RunCoordinatedHuntStep($"STEP4A_AWE_{step}", questId, map, monster, item, quant, isTemp: false, role: role,
                cell: cell, pad: pad, beforeHunt: before, isEnabled: enabled);
        bool TurnIn(string step, Func<bool> done, Action work) =>
            RunCoordinatedTurnInStep($"STEP4A_AWE_{step}", done, done, work);
        bool Fight(string step, Func<bool> done, string map, string monster, Action work) =>
            RunCoordinatedCombatStep($"STEP4A_AWE_{step}", done, done, monster, ClassType.Boss, () =>
            {
                if (!done())
                    work();
            }, targetMap: map);

        const ClassType F = ClassType.Farm;
        const ClassType S = ClassType.Solo;

        // ---- 8035-8039: old bosses and mobs ----
        if (!RunCoordinatedStoryChain("STEP4A_AWE_LORE", new CoordinatedStoryStep[]
            {
                new(8035, "uppercity", "*", c =>
                {
                    c.EnsureAccept(8035);
                    c.KillMonster("uppercity", "r3", "Left", "Chaos Egg", "Fossilized Egg Yolk", 12);
                    Bot.Quests.UpdateQuest(567);
                    c.KillMonster("lycanwar", "Boss", "Left", "Edvard", "Stone Mask");
                    c.HuntMonster("odokuro", "O-dokuro", "Ancient Bone", 6);
                    c.HuntMonster("cornelis", "Stone Golem", "Block Head", isTemp: false);
                    c.EnsureComplete(8035);
                }, S),
                new(8036, "deathsrealm", "*", c =>
                {
                    c.EnsureAccept(8036);
                    c.KillMonster("deathsrealm", "Frame3", "Down", "Undead Mage", "Enchanted Manuscript", 8);
                    c.KillMonster("citadel", "m14", "Left", "Grand Inquisitor", "Rite of Renewal");
                    c.KillMonster("marsh", "Forest3", "Left", "Dark Witch", "Coven's Sigil");
                    c.KillMonster("gilead", "r4", "Left", "*", "Spell Stone", 10);
                    c.EnsureComplete(8036);
                }, F),
                new(8037, "thunderfang", "*", c =>
                {
                    c.EnsureAccept(8037);
                    c.KillMonster("thunderfang", "r2", "Left", "Energy Elemental", "Supercharged Gem", 8);
                    c.HuntMonster("lab", "Frank", "Lightning Capacitor", 5);
                    c.KillMonster("boxes", "Boss", "Center", "Sneeviltron", "Wooden Control Panel");
                    c.KillMonster("mqlesson", "Boss", "Left", "Dragonoid", "Dragonoid Core");
                    c.EnsureComplete(8037);
                }, S),
                new(8038, "yokaiwar", "*", c =>
                {
                    c.EnsureAccept(8038);
                    c.KillMonster("yokaiwar", "Boss", "Left", "O-dokuro's Head", "O-dokuro's Tooth", isTemp: false);
                    c.KillMonster("wardwarf", "r4", "Left", "D'wain Jonsen", "D'wain Jonsen's Stinger");
                    c.KillMonster("mythsongwar", "War2", "Left", "*", "Music Pirate's Instrument of War", 6);
                    Bot.Quests.UpdateQuest(1170);
                    c.KillMonster("shadowfallwar", "Inside", "Right", "Noxus", "Noxus' Necromancy Robe");
                    c.EnsureComplete(8038);
                }, S),
                new(8039, "crashsite", "*", c =>
                {
                    c.EnsureAccept(8039);
                    c.HuntMonster("crashsite", "Barrier Bot", "Dwakel Shield Generator", 2);
                    c.HuntMonster("crashsite", "Dwakel Warrior", "Dwakel Weapon", 10);
                    c.HuntMonster("crashsite", "Mithril Man", "Mithril Man's Power Armor", 1);
                    c.HuntMonster("crashsite", "ProtoSartorium", "Protosartorium's Power Armor", 1);
                    c.EnsureComplete(8039);
                }, S),
            }))
            return false;

        // ---- 8040 Artifact Hunting ----
        const string staff = "The Supreme Arcane Staff";
        if (!Fight("8040_LEDGERMAYNE", () => !Need8040() || Has(staff), "ledgermayne", "Ledgermayne", () =>
                {
                    core.AddDrop(staff);
                    core.EnsureAccept(8040);
                    Bot.Events.ExtensionPacketReceived -= LedgermayneZoneListener;
                    Bot.Events.ExtensionPacketReceived += LedgermayneZoneListener;
                    try
                    {
                        core.HuntMonster("ledgermayne", "Ledgermayne", staff, isTemp: false);
                    }
                    finally
                    {
                        Bot.Events.ExtensionPacketReceived -= LedgermayneZoneListener;
                    }
                })
            || !Solo("8040_BLOD_HANDLE", () => !Need8040() || Has("Blinding Light of Destiny Handle"),
                () => Adv.BuyItem("doomwood", 276, "Blinding Light of Destiny Handle"))
            || !Solo("8040_SROD", () => !Need8040() || Has("ShadowReaper Of Doom"), () => SRoDCore.ShadowReaperOfDoom())
            || !Solo("8040_BLADE_OF_AWE",
                () => !Need8040() || (Has("Blade of Awe") && Farm.FactionRank("Blade of Awe") >= 10),
                () => Farm.BladeofAweREP(10, true), F)
            || !Hunt("8040_MIRROR_SHIELD", Need8040, 8040, "cornelis", "Gargoyle", "Mirror Shield Fragment", 50, F,
                "Side1", "Left")
            || !TurnIn("8040_TURNIN", () => !Need8040(), () =>
                {
                    UnbankIfOwned(staff, "ShadowReaper Of Doom", "Blade of Awe", "Mirror Shield Fragment",
                        "Blinding Light of Destiny Handle");
                    core.EnsureAccept(8040);
                    core.EnsureComplete(8040);
                }))
            return false;

        // ---- 8041 What Does Lore Have in Store? ----
        bool NeedFandH() => Need8041Item("Fortitude + Hubris");
        bool NeedHubris() => NeedFandH() && !Has("Hubris");
        bool NeedFortitude() => NeedFandH() && !Has("Fortitude");
        bool NeedSDD() => Need8041Item("Shadow Dragon Defender");
        bool NeedEgg() => NeedSDD() && !QDone(6914) && !Has("Mysterious Egg");
        string[] fhDrops = { "Hubris's Final Blade Shard", "Hubris' Magic Essence", "Hubris", "Fortitude's Blade Shards",
            "Fortitude's Magic Essence", "Fortitude", "Fortitude + Hubris" };

        if (!Hunt("8041_VADEN_TOKENS", () => Need8041Item("Vaden's Helm"), 8041, "bonecastlec", "Vaden",
                "Vaden Helm Token", 333, cell: "r25", pad: "Bottom")
            || !Solo("8041_VADEN_HELM", () => !Need8041Item("Vaden's Helm"),
                () => core.BuyItem("bonecastlec", 1242, "Vaden's Helm", shopItemID: 3740))
            || !Solo("8041_ARMOR_OF_ZULAR", () => !Need8041Item("Armor of Zular"), () => AwescendedCore.ArmorOfZular(), F)
            // Fortitude + Hubris: story 6593-6603, then the boss parts together.
            || !RunCoordinatedStoryChain("STEP4A_AWE_FH", new CoordinatedStoryStep[]
                {
                    StoryKill(6593, "stalagbite", "Balboa", S),
                    new(6594, "pines", "*", c =>
                    {
                        c.EnsureAccept(6594);
                        c.HuntMonster("pines", "Red Shell Turtle", "Turtle Shell");
                        c.HuntMonster("pines", "Pine Grizzly", "Coffee Beans of Awakeness");
                        c.HuntMonster("pines", "Pine Troll", "String Fibers", 5);
                        Story.MapItemQuest(6594, "tavern", 6114);
                    }, F),
                    StoryKill(6595, "river", "Kuro", S),
                    new(6596, "maul", "*", c =>
                    {
                        c.EnsureAccept(6596);
                        c.GetMapItem(6116, 1, "maul");
                        c.HuntMonster("maul", "Creature Creation", "Ebil Limbs", 5);
                        c.EnsureComplete(6596);
                        c.SellItem("Zorbak's Secret G-Rave Key");
                    }, F),
                    StoryKill(6598, "shadowrealm", "Shadow Lord", S),
                    StoryKill(6599, "dragontown", "Chaos Fluffy", S),
                    new(6600, "mountfrost", "Snow Golem", c =>
                    {
                        c.EnsureAccept(6600);
                        c.GetMapItem(6115, 1, "david");
                        c.HuntMonster("mountfrost", "Snow Golem", "Golems Defeated", 20);
                        c.EnsureComplete(6600);
                    }, F),
                    StoryKill(6601, "northpointe", "Wyvern"),
                    new(6602, "museum", "*", () => Story.BuyQuest(6602, "museum", 1653, "Sword's Cost"), isCombat: false),
                    StoryKill(6603, "razorclaw", "Enraged Razorclaw", S),
                }, isEnabled: NeedFandH, "Zorbak's Secret G-Rave Key", "Sword's Cost", "Shards of the Sword")
            || !Hunt("FH_HUBRIS_BLADE_SHARD", NeedHubris, 6604, "doomwood", "Doomwood Ectomancer",
                "Hubris's Final Blade Shard", 1, F, "r6a", "Right", c => c.AddDrop(fhDrops))
            || !Hunt("FH_STYX_HYDRA", NeedHubris, 6604, "styx", "Styx Hydra", "Hubris' Magic Essence", 50,
                before: c => c.AddDrop(fhDrops))
            // Hubris' Handle is temp: Trigoras and the turn-in in the same work.
            || !Fight("FH_HUBRIS_TRIGORAS", () => !NeedHubris(), "trigoras", "Trigoras", () =>
                {
                    core.AddDrop(fhDrops);
                    UnbankIfOwned("Hubris's Final Blade Shard", "Hubris' Magic Essence");
                    core.EnsureAccept(6604);
                    core.KillTrigoras("Hubris' Handle", isTemp: true);
                    core.EnsureComplete(6604);
                    Bot.Wait.ForPickup("Hubris");
                })
            || !Hunt("FH_MUMMY_SHARDS", NeedFortitude, 6605, "mummies", "Mummy", "Fortitude's Blade Shards", 100, F,
                before: c => { c.AddDrop(fhDrops); Bot.Quests.UpdateQuest(4616); })
            || !Hunt("FH_DESTERRAT_MOYA", NeedFortitude, 6605, "banished", "Desterrat Moya", "Fortitude's Magic Essence", 50,
                before: c => c.AddDrop(fhDrops))
            // Fortitude's Handle is temp: Enfield and the turn-in in the same work.
            || !Fight("FH_FORTITUDE_ENFIELD", () => !NeedFortitude(), "iceplane", "Enfield", () =>
                {
                    core.AddDrop(fhDrops);
                    UnbankIfOwned("Fortitude's Blade Shards", "Fortitude's Magic Essence");
                    core.EnsureAccept(6605);
                    core.HuntMonster("iceplane", "Enfield", "Fortitude's Handle");
                    core.EnsureComplete(6605);
                    Bot.Wait.ForPickup("Fortitude");
                })
            || !Fight("FH_ASPECTS", () => !NeedFandH(), "skytower", "*", () =>
                {
                    core.AddDrop(fhDrops);
                    UnbankIfOwned("Hubris", "Fortitude");
                    // As the official: KillQuest hunts the quest's requirements from both Aspects.
                    Story.KillQuest(6606, "skytower", new[] { "Aspect of Good", "Aspect of Evil" });
                    Bot.Wait.ForPickup("Fortitude + Hubris");
                })
            // Shadow Dragon Defender: DoT 7724 used the first Mysterious Egg up; Hatch the Egg needs another.
            || !RunDoTMysteriousEgg("STEP4A_AWE_EGG", NeedEgg)
            || !Solo("8041_HATCH_THE_EGG", () => !NeedSDD() || (QDone(6914) && Has("Manticore Cub Pet")),
                () => AweHatch.Hatch(), F)
            || !Solo("8041_SHADOW_DRAGON_DEFENDER", () => !NeedSDD(), () =>
                {
                    core.BuyItem("mysteriousegg", 1728, "Shadow Dragon Defender");
                    core.ToBank("Manticore Cub Pet");
                })
            || !Solo("8041_SILVER_EXALTED_PALADIN", () => !Need8041Item("Silver Exalted Paladin"),
                () => AweSEP.SilverExaltedPaladin())
            || !Solo("8041_BAMBOOZLE", () => !Need8041() || QDone(7292), () => AweBamboozle.BamboozleQuest())
            || !Solo("8041_J6", () => !Need8041() || QDone(2858), () => AweJ6.J6())
            || !Solo("8041_VALOTHS_CANNON", () => !Need8041() || core.CheckInventory(60685, toInv: false), DoValothsCannon, F)
            || !TurnIn("8041_TURNIN", () => !Need8041(), () =>
                {
                    UnbankIfOwned("Armor of Zular", "Fortitude + Hubris", "Silver Exalted Paladin", "Shadow Dragon Defender",
                        "Valoth's Cannon of Doom", "Vaden's Helm");
                    core.EnsureAccept(8041);
                    core.EnsureComplete(8041);
                }))
            return false;

        void DoValothsCannon()
        {
            core.AddDrop(60685);
            core.AddDrop("Floozer", "Rainbow Moonstone");
            core.EnsureAccept(8043);
            Adv.BuyItem("crashruins", 1212, "Valoth's Broken Cannon");
            Adv.BuyItem("hyperspace", 603, "Peanut");
            if (!Has("Floozer"))
            {
                core.EnsureAccept(7290);
                if (!Has("Rainbow Moonstone"))
                {
                    core.EnsureAccept(7291);
                    core.HuntMonster("earthstorm", "Sapphire Golem", "Chip of Sapphire");
                    core.HuntMonster("earthstorm", "Ruby Golem", "Chip of Ruby");
                    core.HuntMonster("earthstorm", "Emerald Golem", "Chip of Emerald");
                    core.HuntMonster("earthstorm", "Diamond Golem", "Chip of Diamond");
                    core.EnsureComplete(7291);
                    Bot.Wait.ForPickup("Rainbow Moonstone");
                }
                core.EnsureComplete(7290);
                Bot.Wait.ForPickup("Floozer");
            }
            core.EnsureComplete(8043);
            Bot.Wait.ForPickup("Valoth's Cannon of Doom");
        }

        // ---- 8042 Awe-scention: Armor of Awe + Helm of Awe (relics from Ultra bosses, CoreAwe.GetAweRelic) ----
        bool guardian = IsAweGuardian();
        const string legendPass = "Legendary Awe Pass", guardianPass = "Guardian Awe Pass", armorPass = "Armor of Awe Pass";
        string RelicPass(bool pauldron) => guardian ? guardianPass : (core.IsMember && !pauldron) ? legendPass : armorPass;
        bool NeedArmorOfAwe() => Need8042Item("Armor of Awe");
        bool NeedHelmOfAwe() => Need8042Item("Helm of Awe");

        bool Relic(string part, int legendQuest, int fragments, int shards, string map, string monster, Func<bool> needGear)
        {
            bool pauldron = part == "Pauldron";
            string relic = $"{part} Relic", fragment = $"{part} Fragment", shard = $"{part} Shard";
            string pass = RelicPass(pauldron);
            // Official: Pauldron uses 4162 (Armor of Awe Pass) for members too; the others Legend/Guardian/base.
            int questId = pauldron ? (guardian ? 4161 : 4162) : guardian ? legendQuest + 1 : core.IsMember ? legendQuest : legendQuest + 2;
            bool NeedRelic() => needGear() && !Has(relic);
            return Solo($"{part.ToUpperInvariant()}_PASS", () => !NeedRelic() || Has(fragment, fragments) || Has(pass), () =>
                    {
                        if (pass == guardianPass)
                            core.BuyItem("tower", 53, 29403, shopItemID: 18569);
                        else if (pass == legendPass)
                            core.BuyItem("museum", 1130, 29402, shopItemID: 18580);
                        else
                            core.BuyItem("museum", 1130, 29404, shopItemID: 18579);
                    })
                && RunArmyQuestFarm($"STEP4A_AWE_{part.ToUpperInvariant()}_FRAGMENT", map, NeedRelic, fragment, fragments,
                    questId, 0, () =>
                    {
                        core.AddDrop(shard);
                        UnbankIfOwned(pass);
                        if (map == "doomvaultb")
                            core.KillMonster(map, "r26", "Left", monster, shard, shards, false);
                        else
                            core.HuntMonster(map, monster, shard, shards, false);
                    })
                && Solo($"{part.ToUpperInvariant()}_RELIC", () => !NeedRelic(), () =>
                    {
                        UnbankIfOwned(fragment);
                        core.BuyItem("museum", 1129, relic);
                    });
        }

        if (!Relic("Pauldron", 4160, 15, 15, "gravestrike", "Ultra Akriloth", NeedArmorOfAwe)
            || !Relic("Breastplate", 4163, 10, 10, "aqlesson", "Carnax", NeedArmorOfAwe)
            || !Relic("Vambrace", 4166, 15, 15, "bloodtitan", "Ultra Blood Titan", NeedArmorOfAwe)
            || !Relic("Gauntlet", 4169, 25, 5, "alteonbattle", "ULTRA Alteon", NeedArmorOfAwe)
            || !Relic("Greaves", 4172, 10, 15, "bosschallenge", "Mutated Void Dragon", NeedArmorOfAwe)
            || !Solo("ARMOR_OF_AWE", () => !NeedArmorOfAwe(), () =>
                {
                    UnbankIfOwned("Pauldron Relic", "Breastplate Relic", "Vambrace Relic", "Gauntlet Relic", "Greaves Relic");
                    core.BuyItem("museum", 1129, "Armor of Awe");
                    BankIfPresent(legendPass, guardianPass, armorPass);
                })
            || !Relic("Helm", 4175, 10, 5, "doomvaultb", "Undead Raxgore", NeedHelmOfAwe)
            || !Solo("HELM_OF_AWE", () => !NeedHelmOfAwe(), () =>
                {
                    UnbankIfOwned("Helm Relic");
                    core.BuyItem("museum", 1129, "Helm of Awe");
                    BankIfPresent(legendPass, guardianPass, armorPass);
                }))
            return false;

        // ---- 8042: Seppy Helm / Arch DoomKnight (done by VDK; official fallbacks) ----
        if (!Solo("SEPPY_HELM", () => !Need8042Item("Sepulchure's Original Helm"), () => AweSeppy.DoAll())
            || !Solo("ARCH_DOOMKNIGHT", () => !Need8042Item("Arch DoomKnight"), () => ADKCore.DoAll(true)))
            return false;

        // ---- 8042: Original Drakath Armor (3882 Build Drakath's Armor, then /confrontation shop) ----
        const string blod = "Blinding Light of Destiny";
        const int drakathToken = 60796; // Get Your Original Drakath's Armor
        bool NeedDrakath() => Need8042Item("Original Drakath Armor") && !core.CheckInventory(drakathToken, toInv: false);
        bool blodTried = false;
        bool NeedDrakathMats() => NeedDrakath() && Has(blod);

        if (!Solo("DRAKATH_BLOD", () => !NeedDrakath() || Has(blod) || blodTried, () =>
                {
                    // Weapon metals come from the Mine Crafting daily: when one is missing the official logs and
                    // stops, so one try per run; a later run continues.
                    blodTried = true;
                    BLoD.BlindingLightOfDestiny(BLODMethod.Fewest_Hours);
                }, F)
            || !Solo("DRAKATH_CHAOS_REP", () => !NeedDrakathMats() || Farm.FactionRank("Chaos") >= 10,
                () => Farm.ChaosREP(), F)
            || !RunGroupFarmStep("STEP4A_AWE_DRAKATH_UNI13", F, () => !NeedDrakathMats() || Has(Nation.Uni(13), 3),
                () =>
                {
                    core.AddDrop(Nation.bagDrops);
                    FarmNationViaHydraSupplies(Nation.Uni(13), 3, false, () => Nation.FarmUni13(3));
                }, HydraSuppliesMap)
            || !Solo("DRAKATH_LE_CHOCOLAT", () => !NeedDrakathMats() || Has("Le Chocolat"),
                () => Adv.BuyItem("hyperspace", 194, "Le Chocolat"))
            || !Hunt("DRAKATH_TREASURE_CHEST", NeedDrakathMats, 3882, "swordhavenundead", "*", "Treasure Chest", 100, F,
                "Left", "Right")
            || !Hunt("DRAKATH_FACE_OF_CHAOS", NeedDrakathMats, 3882, "ultradrakath", "Champion of Chaos", "Face of Chaos", 1,
                cell: "r1", pad: "Left")
            || !TurnIn("DRAKATH_3882", () => !NeedDrakathMats() || !Has("Dage's Scroll Fragment", 13), () =>
                {
                    UnbankIfOwned(blod, "Blade of Awe", "Face of Chaos", "Dage's Scroll Fragment", Nation.Uni(13),
                        "Le Chocolat", "Treasure Chest");
                    core.AddDrop(drakathToken);
                    core.EnsureAccept(3882);
                    core.EnsureComplete(3882);
                    Bot.Wait.ForPickup(drakathToken);
                })
            || !Solo("DRAKATH_ARMOR_BUY",
                () => !Need8042Item("Original Drakath Armor") || !core.CheckInventory(drakathToken, toInv: false),
                () =>
                {
                    UnbankIfOwned("Get Your Original Drakath's Armor");
                    AweDrakathArmor.DrakathOriginalArmor();
                }))
            return false;

        // ---- 8042: Ektorax parts, turn-in (skipped while a daily-bound item is missing), museum set ----
        string[] awe8042 = { "Helm of Awe", "Original Drakath Armor", "Sepulchure's Original Helm", "Arch DoomKnight",
            "Armor of Awe" };
        if (!Hunt("8042_EKTORAX", Need8042, 8042, "ectocave", "Ektorax", "Bin Jett's Salvaged Armor Part", 50)
            || !TurnIn("8042_TURNIN",
                () => !Need8042() || !awe8042.All(i => Has(i)) || !Has("Bin Jett's Salvaged Armor Part", 50), () =>
                {
                    UnbankIfOwned(awe8042);
                    UnbankIfOwned("Bin Jett's Salvaged Armor Part");
                    core.EnsureAccept(8042);
                    core.EnsureComplete(8042);
                })
            || !Solo("MUSEUM_SET", () => !QDone(8042) || museumSet.All(i => Has(i)), () =>
                {
                    foreach (string item in museumSet.Where(i => !Has(i)))
                        core.BuyItem("museum", 1994, item);
                }))
            return false;

        if (!AweDone())
            core.Logger("Awescended: waiting for daily-bound items (Dage's Scroll Fragment x13 / BLoD metals). "
                + "Skipping for today; a later run continues it.");
        return !Bot.ShouldExit;
    }
    #endregion Step 4A: Awescended (coordinated)

    // Celestial Past (official CelestialPast.cs, 7674-7681) split into synced Army steps.
    // Well Guardian (Lv 50, 171k HP) is fought together. 7681 "Azalith Faced" is a confront quest:
    // the temp item drops when the player DIES to Azalith, so the accounts go in together with skills
    // off and just let her kill them. (Killing Azalith for The Divine Will is the Elysium Boss step.)
    private bool RunStep4ACelestialPastStory(Func<bool> isEnabled)
    {
        const string map = "celestialpast";
        const ClassType F = ClassType.Farm;

        return RunCoordinatedStoryChain(
            "STEP4A_CELESTIAL_PAST",
            new[]
            {
                StoryHunt(7674, map, F, null,
                    ("Blessed Deer", "Leaf of Visibility", 1),
                    ("Blessed Bear", "Root of Clarity", 1),
                    ("Blessed Centaur", "Spice of Direction", 1),
                    ("Blessed Hydra", "Broth", 1)),
                StoryHunt(7675, map, F, new[] { (7592, 1) }, ("Blessed Deer", "Beasts Cleared", 5)),
                StoryHunt(7676, map, F, new[] { (7593, 1) }, ("Blessed Deer", "Beasts Defeated", 7)),
                StoryHunt(7677, map, F, new[] { (7594, 1) },
                    ("Blessed Deer", "Horn of Blessed Gold", 1),
                    ("Blessed Centaur", "Tail of Blessed Centaur", 1),
                    ("Blessed Hydra", "Blessed Green Water", 1),
                    ("Blessed Bear", "Blessed Bear Claw", 1)),
                StoryHunt(7678, map, ClassType.Boss, new[] { (7595, 1) }, ("Well Guardian", "Well Guardian Defeated", 1)),
                StoryKill(7679, map, "Infernal Soldier"),
                StoryKill(7680, map, "Infernal Soldier"),
                // Boss composition: the next step (The Divine Will) fights Azalith with it, no class swap.
                new CoordinatedStoryStep(7681, map, "Azalith", DoAzalithFaced, ClassType.Boss),
            },
            isEnabled
        );
    }

    // Same loop as the official 7681 (stand in r11a and attack until Azalith kills you), but with the
    // skill timer stopped: only auto-attacks, so nobody heals/taunts the others and everyone dies.
    // The next step's SetClass restarts the skills. Bounded so a stuck attempt fails the objective
    // (retried by the chain) instead of looping forever.
    private void DoAzalithFaced(CoreBots core)
    {
        const int azalithFacedId = 56077;
        core.EnsureAccept(7681);

        DateTime deadline = DateTime.UtcNow.AddMinutes(3);
        while (!Bot.ShouldExit && !Bot.TempInv.Contains(azalithFacedId) && DateTime.UtcNow < deadline)
        {
            if (!Bot.Map.Name.Equals("celestialpast", StringComparison.OrdinalIgnoreCase))
                core.Join("celestialpast");
            if (Bot.Player.Alive && Bot.Player.Cell != "r11a")
                core.Jump("r11a", "Left");

            if (Bot.Skills.TimerRunning)
                Bot.Skills.Stop();
            if (Bot.Player.Alive && !Bot.Player.InCombat)
                Bot.Combat.Attack("Azalith");

            Bot.Sleep(500);
        }

        if (!Bot.TempInv.Contains(azalithFacedId))
        {
            core.Logger("Azalith Faced: no temp item after 3 min, retrying the step.");
            return;
        }

        core.JumpWait();
        core.EnsureComplete(7681);
    }

    private bool RunStep4AElysium()
    {
        CoreBots core = CoreBots.Instance;
        bool IsElysiumDone() => core.isCompletedBefore(8821, log: false);

        if (
            !RunCoordinatedBlacksmithingRankStep(
                "STEP4A_ELYSIUM_BS_RANK10",
                10,
                55,
                IsElysiumDone
            )
        )
            return false;

        if (!Army.AllPlayersSatisfy("STEP4A_ELYSIUM_ALL_DONE", IsElysiumDone))
        {
            if (!RunStep4ACelestialPastStory(() => !IsElysiumDone()))
                return false;

            ApplySubgroupRoomSettings(4);
            try
            {
                if (
                    !RunSubgroupCooperativeObjective(
                        0,
                        "STEP4A_ELYSIUM_AZALITH",
                        () => IsElysiumDone() || core.CheckInventory("The Divine Will", toInv: false),
                        () =>
                        {
                            if (IsElysiumDone() || core.CheckInventory("The Divine Will"))
                                return;

                            ApplyCurrentArmyRoomSettings();
                            PrepareCombatLoadoutForArmy(ClassType.Boss);
                            core.HuntMonster("celestialpast", "Azalith", "The Divine Will", 1, isTemp: false);
                        },
                        (targetPlayerNumber, targetPlayerName) =>
                        {
                            ApplyCurrentArmyRoomSettings();
                            Army.CoordinateFollowAndCombat(
                                targetPlayerName,
                                "Azalith",
                                targetMap: "celestialpast",
                                compositionType: ClassType.Boss
                            );
                        },
                        prepareForCombat: () =>
                        {
                            ApplyCurrentArmyRoomSettings();
                            PrepareCombatLoadoutForArmy(ClassType.Boss);
                        },
                targetMap: "celestialpast"
                    )
                )
                    return false;

                if (
                    !RunCooperativeObjective(
                        "STEP4A_ELYSIUM_UNLOCK",
                        IsElysiumDone,
                        () =>
                        {
                            if (IsElysiumDone())
                                return;

                            PrepareCombatLoadoutForArmy(ClassType.Solo);
                            ForgeUnlock.Elysium();
                        },
                        (targetPlayerNumber, targetPlayerName) =>
                        {
                            ApplyCurrentArmyRoomSettings();
                            Army.CoordinateFollowAndCombat(targetPlayerName, "*", compositionType: ClassType.Solo);
                        },
                        prepareForCombat: () =>
                        {
                            ApplyCurrentArmyRoomSettings();
                            PrepareCombatLoadoutForArmy(ClassType.Solo);
                        }
                    )
                )
                    return false;
            }
            finally
            {
                ApplyArmyRoomSettings();
            }
        }
        else if (!Army.SyncArmy("STEP4A_ELYSIUM_SKIP"))
            return false;

        return !Bot.ShouldExit;
    }

    // King's Echo (official KingsEcho.cs: 10440 crown, 10442 sword, 10441 armor, Alden's Mace -> 10438 ->
    // 10439 -> buy the class) split into synced Army steps (.agents/plans/ke-split.md). Mandatory (user,
    // 2026-12-03). 13 LoC (Step 3A), ShadowfallRise (Smite forge) and the TerminaTemple/Cold Thunder story
    // (AOR story, Step 3C) are done earlier. Bosses with the Boss composition, mobs with Farm; quest loops
    // in a shared room (RunArmyQuestFarm), like SoF/KA.
    private bool RunStep4AKingsEcho()
    {
        CoreBots core = CoreBots.Instance;
        const string ke = "King's Echo";
        const string crown = "King Alteon's Crown";
        const string sword = "Royal Dragon Sword";
        const string reforged = "Alteon's Reforged Armor";
        const string mace = "Alden's Mace";
        const string liberation = "Alden's Liberation Armor";
        const string lynariaArmor = "Champion Lynaria Armor";
        const string valenArmor = "Valen's Knightly Armor";

        bool HasKE() => core.CheckInventory(ke, 1, toInv: false);
        bool Has(string item, int quant = 1) => core.CheckInventory(item, quant, toInv: false);
        bool KEDone() => HasKE() || core.isCompletedBefore(10439, log: false);
        bool Need(string item) => !KEDone() && !Has(item);
        bool NeedLiberation() => Need(reforged) && !Has(liberation);
        bool NeedLynariaArmor() => NeedLiberation() && !Has(lynariaArmor);
        bool NeedValenArmor() => NeedLiberation() && !Has(valenArmor);
        int N(bool need, int quant) => need ? quant : 0;

        int GemShardsNeeded() => N(NeedLiberation(), 80) + N(NeedLynariaArmor(), 80);
        int OrnamentsNeeded() => N(NeedLiberation(), 60) + N(NeedValenArmor(), 60);
        long GoldNeeded() =>
            Math.Max(0, N(NeedLiberation(), 20) + N(NeedLynariaArmor(), 8) + N(NeedValenArmor(), 8)
                    - OwnedQuantity("Gold Voucher 100k")) * 100_000L
            + Math.Max(0, N(Need(reforged), 100) - OwnedQuantity("Gold Voucher 500k")) * 500_000L;

        if (Army.AllPlayersSatisfy("STEP4A_KE_ALL_HAVE", HasKE))
        {
            RankUpClassForArmy(ke);
            return !Bot.ShouldExit;
        }

        bool Solo(string step, Func<bool> done, Action work) => RunSoloOkStep($"STEP4A_KE_{step}", done, work);
        bool QuestFarm(string key, string map, Func<int> needed, string material, int questId, int legendId, Action round) =>
            RunArmyQuestFarm($"STEP4A_KE_{key}", map, () => needed() > 0, material, needed(), questId, legendId, round);
        // Quest item hunt (non-temp, like the official). Boss by default; cell/pad for KillMonster rooms.
        bool Hunt(string key, Func<bool> enabled, int questId, string map, string monster, string item, int quant,
            ClassType role = ClassType.Boss, string? cell = null, string? pad = null, Action<CoreBots>? before = null) =>
            RunCoordinatedHuntStep($"STEP4A_KE_{key}", questId, map, monster, item, quant, isTemp: false, role: role,
                cell: cell, pad: pad, beforeHunt: before, isEnabled: enabled);
        bool TurnIn(string key, Func<bool> done, Action work) =>
            RunCoordinatedTurnInStep($"STEP4A_KE_{key}", done, done, work);

        const ClassType F = ClassType.Farm;
        const ClassType S = ClassType.Solo;
        const ClassType B = ClassType.Boss;
        (int, int)[] Items(params int[] ids) => ids.Select(id => (id, 1)).ToArray();

        // ---- Level, reputations ----
        if (!Solo("LEVEL_80", () => KEDone() || Bot.Player.Level >= 80, () =>
            {
                EnsureBestStaticBoostGearEquipped(BoostObjective.Exp);
                SetClass(ClassType.Farm);
                Farm.Experience(80);
                EnsureBestStaticBoostGearEquipped(BoostObjective.Balanced);
            })
            || !Solo("GOOD_REP", () => KEDone() || Farm.FactionRank("Good") >= 10, () =>
            {
                SetClass(ClassType.Farm);
                Farm.GoodREP(10);
            })
            || !Solo("SWORDHAVEN_REP", () => KEDone() || Farm.FactionRank("Swordhaven") >= 10, () =>
            {
                SetClass(ClassType.Farm);
                Farm.SwordhavenREP();
            }))
            return false;

        // ---- Lynaria story (CoreLynaria.DoAll; its last quest makes King Alteon's Armor Fragment drop) ----
        bool Lynaria(string zone, params CoordinatedStoryStep[] steps) =>
            RunCoordinatedStoryChain($"STEP4A_KE_LYNARIA_{zone}", steps, isEnabled: NeedLiberation);
        const string grove = "bocklingrove", castle = "bocklincastle", sanctum = "bocklinsanctum";
        if (!(Lynaria("GROVE",
                StoryHunt(10230, grove, F, Items(14429), ("Wolf", "Playfight with Wolves", 12)),
                StoryQuestHunt(10231, grove, "Spider"),
                StoryQuestHunt(10232, grove, "Sp-Eye"),
                StoryMapItems(10233, grove, 14430, 14431),
                StoryQuestHunt(10234, grove, "Garde Grif"),
                StoryQuestHunt(10235, grove, "Undead Garde"),
                StoryQuestHunt(10236, grove, "Garde Wraith"),
                StoryMapItemSet(10237, grove, (14432, 1), (14433, 5)),
                StoryHunt(10238, grove, F, null, ("Garde Wraith", "Wraith's Loyalty", 9), ("Undead Garde", "Undead Vaughn", 6)),
                StoryQuestHunt(10239, grove, "Elder Necromancer", B))
            && Lynaria("CASTLE",
                StoryHunt(10243, castle, F, Items(14446), ("Undead Garde", "Undead Sigils", 9)),
                StoryQuestHunt(10244, castle, "Garde Wraith"),
                StoryMapItems(10245, castle, 14451, 14447),
                StoryHunt(10246, castle, F, null, ("Undead Garde", "Undead Marrow", 6), ("Garde Wraith", "Wraith Cleared", 9)),
                StoryQuestHunt(10247, castle, "Warped Revenant"),
                StoryHunt(10248, castle, F, Items(14448), ("Forsaken Necromancer", "Necromancer's Broken Soul", 1)),
                StoryMapItem(10249, castle, 14449, 6),
                StoryHunt(10250, castle, F, Items(14450), ("Faceless Ritualist", "White Hood", 12)),
                StoryHunt(10251, castle, F, null, ("Warped Revenant", "Warped Condensation", 9), ("Faceless Ritualist", "Duke's Crest", 6)),
                StoryQuestHunt(10252, castle, "Headless Knight", B))
            && Lynaria("SANCTUM",
                StoryQuestHunt(10256, sanctum, "Warped Revenant"),
                StoryQuestHunt(10257, sanctum, "Faceless Ritualist"),
                StoryMapItem(10258, sanctum, 14478, 6),
                StoryHunt(10259, sanctum, F, null, ("Faceless Ritualist", "Ritualist's Gold Rose", 6), ("Warped Revenant", "Revenant Appeased", 9)),
                StoryHunt(10260, sanctum, S, Items(14479), ("Tarnished Scion", "Scion's Crest", 1)),
                StoryHunt(10261, sanctum, F, Items(14480), ("Ghostly Servant", "Ghost Appeased", 15)),
                StoryQuestHunt(10262, sanctum, "Headless Rider"),
                StoryMapItems(10263, sanctum, 14481, 14482),
                StoryHunt(10264, sanctum, S, null, ("Ghostly Servant", "Servant's Herb", 12), ("Headless Rider", "Rider's Fleur", 6)),
                StoryQuestHunt(10265, sanctum, "Thronekeeper", B))))
            return false;

        // ---- Alden's Liberation Armor materials ----
        bool ok =
            // Enthralling Gem Shard (10240/10242, 1-3 / 2-6): Liberation 80 + Champion Lynaria Armor 80.
            QuestFarm("ENTHRALLING_GEM_SHARD", grove, GemShardsNeeded, "Enthralling Gem Shard", 10240, 10242, () =>
            {
                SetClass(ClassType.Farm);
                core.HuntMonster(grove, "Undead Garde", "Undead's Flag", 9, log: false);
                core.HuntMonster(grove, "Garde Wraith", "Wraith's Scream", 6, log: false);
                SetClass(ClassType.Boss);
                core.HuntMonster(grove, "Elder Necromancer", "Necromancer's Coin", log: false);
            })
            // Bocklin Ornament (10253/10255, 1-4 / 2-8): Liberation 60 + Valen's Knightly Armor 60.
            && QuestFarm("BOCKLIN_ORNAMENT", castle, OrnamentsNeeded, "Bocklin Ornament", 10253, 10255, () =>
            {
                SetClass(ClassType.Farm);
                core.HuntMonster(castle, "Warped Revenant", "Twisted Arms", 50, log: false);
                core.HuntMonster(castle, "Faceless Ritualist", "Wreath of Aster", 25, log: false);
                SetClass(ClassType.Boss);
                core.HuntMonster(castle, "Headless Knight", "Golden Anjou", log: false);
            })
            // Thronekeeper's Rune (10266/10267, 1 / 2).
            && QuestFarm("THRONEKEEPERS_RUNE", sanctum, () => N(NeedLiberation(), 100), "Thronekeeper's Rune", 10266, 10267, () =>
            {
                SetClass(ClassType.Boss);
                core.HuntMonster(sanctum, "Thronekeeper", "Black Armorial Fleur", log: false);
            })
            && Hunt("KING_ALTEON_FRAGMENT", NeedLiberation, 0, "alteonfight", "King Alteon", "King Alteon's Armor Fragment", 20)
            && Hunt("VICTORIOUS_GOLDEN_SCALE", NeedLynariaArmor, 0, "darkplane", "Victorious", "Victorious' Golden Scale", 1)
            && Hunt("DETHRIX_MONSTER_BLOOD", NeedValenArmor, 0, "ebondungeon", "Dethrix", "Monster Blood", 1);
        if (!ok)
            return false;

        // ---- 10440 Purify The Crown (Queen of Monsters needs 8361 updated, as the official) ----
        Func<bool> needCrown = () => Need(crown);
        ok = Hunt("CALCIFIED_TEAR", needCrown, 10440, "transformation", "Queen of Monsters", "Calcified Tear", 60,
                before: c => { if (!c.isCompletedBefore(8361, log: false)) Bot.Quests.UpdateQuest(8361); })
            && Hunt("WHISPERS_OF_CHAOS", needCrown, 10440, "dreadhaven", "Slugwrath", "Whispers of Chaos", 40)
            && Hunt("TRACE_OF_CHAOS", needCrown, 10440, "ultradrakath", "Champion of Chaos", "Trace of Chaos", 13)
            && TurnIn("10440_TURNIN", () => !Need(crown), () =>
            {
                UnbankIfOwned("Calcified Tear", "Whispers of Chaos", "Trace of Chaos");
                core.AddDrop(crown);
                core.EnsureAccept(10440);
                core.EnsureComplete(10440);
                Bot.Wait.ForPickup(crown);
            });
        if (!ok)
            return false;

        // ---- 10442 The Path of the King (accepted from /portal, as the official) ----
        Func<bool> needSword = () => Need(sword);
        Action<CoreBots> acceptSword = c =>
        {
            if (Bot.Quests.IsInProgress(10442))
                return;
            c.Join("portal");
            c.EnsureAccept(10442);
        };
        ok = Hunt("ENDURED_AGAINST_CHAOS", needSword, 0, "chaoswar", "*", "Endured Against Chaos", 113, F, "r9", "Left", acceptSword)
            && Hunt("ENDURED_FALLEN_FRIEND", needSword, 0, "falcontower", "Sepulchure", "Endured Against a Fallen Friend", 100, before: acceptSword)
            && Hunt("ENDURED_GREAT_DRAGON", needSword, 0, "naoisegrave", "Volgritian", "Endured Against the Great Dragon", 70, before: acceptSword)
            // Members fight Graveclaw in /shattersword, others Destructive Defiler in /infernalarena (1-player):
            // one step per map so every account takes the same map-cap barrier.
            && Hunt("ENDURED_DEFILER_MEMBER", () => needSword() && core.IsMember, 0, "shattersword", "Graveclaw the Defiler",
                "Endured Against the Defiler", 100, before: acceptSword)
            && Hunt("ENDURED_DEFILER_FREE", () => needSword() && !core.IsMember, 0, "infernalarena", "Destructive Defiler",
                "Endured Against the Defiler", 100, before: acceptSword)
            && Hunt("ENDURED_MONSTER_KING", needSword, 0, "ebondungeon", "Dethrix", "Endured Against the Monster King", 90, before: acceptSword)
            && TurnIn("10442_TURNIN", () => !Need(sword), () =>
            {
                UnbankIfOwned("Endured Against Chaos", "Endured Against a Fallen Friend", "Endured Against the Great Dragon",
                    "Endured Against the Defiler", "Endured Against the Monster King");
                core.AddDrop(sword);
                acceptSword(core);
                core.EnsureComplete(10442);
                Bot.Wait.ForPickup(sword);
            });
        if (!ok)
            return false;

        // ---- Gold (Farm.Gold, user 2026-12-01): 100 GV500k for 10441 + GV100k for the Bocklin merges ----
        if (!RunCoordinatedGoldStep("STEP4A_KE_GOLD", (int)Math.Min(int.MaxValue, GoldNeeded()), () => GoldNeeded() == 0))
            return false;

        // ---- Merges: Champion Lynaria Armor, Valen's Knightly Armor -> Alden's Liberation Armor ----
        if (!Solo("MERGES", () => !NeedLiberation(), () =>
            {
                if (NeedLynariaArmor())
                    KEBocklinGroveMerge.BuyAllMerge(lynariaArmor);
                if (NeedValenArmor())
                    KEBocklinArmoryMerge.BuyAllMerge(valenArmor);
                KEBocklinTreasuryMerge.BuyAllMerge(liberation);
            }))
            return false;

        // ---- 10441 The King's Armor (accept needs Alden's Liberation Armor) ----
        Func<bool> needArmor = () => Need(reforged);
        Action<CoreBots> acceptArmor = c =>
        {
            c.Unbank(liberation);
            c.EnsureAccept(10441);
        };
        ok = Hunt("DWARVEN_GOLD", needArmor, 0, "thelimacity", "*", "Dwarven Gold", 30, F, "r5", "Center", acceptArmor)
            && Hunt("SKYE_GOLD", needArmor, 0, "liatarahill", "*", "Skye Gold", 50, F, "r9", "Left", acceptArmor)
            && Hunt("ATLAS_GOLD", needArmor, 0, "atlaskingdom", "*", "Atlas Gold", 75, F, "r2", "Left", acceptArmor)
            && Hunt("CAMLAN_GOLD", needArmor, 0, "camlan", "*", "Camlan Gold", 120, S, "r9", "Left", acceptArmor)
            && TurnIn("10441_TURNIN", () => !Need(reforged), () =>
            {
                UnbankIfOwned(liberation, "Dwarven Gold", "Skye Gold", "Atlas Gold", "Camlan Gold");
                Farm.Voucher("Gold Voucher 500k", 100);
                core.AddDrop(reforged);
                core.EnsureAccept(10441);
                core.EnsureComplete(10441);
                Bot.Wait.ForPickup(reforged);
            })
            && Solo("ALDENS_MACE", () => !Need(mace), () => core.BuyItem("castle", 2631, 96387));
        if (!ok)
            return false;

        // ---- 10438 Familial Blessing, 10439 Echo of the King, buy the class ----
        if (!TurnIn("FINAL", HasKE, () =>
            {
                if (!core.isCompletedBefore(10439, log: false))
                {
                    UnbankIfOwned(crown, sword, reforged, mace);
                    core.EnsureAccept(10438);
                    core.GetMapItem(15048, 1, "terminatemple");
                    core.EnsureComplete(10438);
                    core.ChainComplete(10439);
                }
                core.BuyItem("TerminaTemple", 2630, 95742);
            }))
            return false;

        if (HasKE())
            RankUpClassForArmy(ke);

        return !Bot.ShouldExit;
    }
    #endregion Step 4A: Level 100 Endgame Progression

    #region SetClass (Party Role Composition & CBO Resolution)
    // Roles follow the account's POSITION INSIDE ITS ROOM, not its player number, so every room
    // keeps a working composition when a map cap splits the Army (7 -> 4+3, 3+2+2, ...).
    //   Room seat 1: DPS | 2: StoneCrusher | 3: ArchPaladin | 4: Lord of Order
    //   Seats 5-7 (all 7 together): VDK, Bard, Shaman (same layout as the LoneWolf 7-player armies).
    //   Two-player room: DPS + ArchPaladin (heals so the pair survives).
    // Every account obtains every Army class, so any account can fill any seat.
    // Pools are "best class the account owns": popular/paid classes are used only if already owned.
    // Same-skill variants (LoneWolf AlternateClassNames) sit next to their main class.

    private static readonly string[] DpsClasses =
    {
        "Legion Revenant",
        "Chaos Avenger",
        "Arcana Invoker",
        "King's Echo",
        "Verus DoomKnight",
        "Guardian",
        "Chrono ShadowHunter",
        "Chrono ShadowSlayer",
        "Void Highlord",
        "Void Highlord (IoDA)",
        "Debris Highlord",
        "Kathool Adept",
        "Dragon of Time",
        "Martial Artist",
        "Master Martial Artist",
        "Chaos Slayer Berserker",
        "Chaos Slayer Mystic",
        "Chaos Slayer Cleric",
        "Chaos Slayer Thief",
        "Scion of Flames",
        "Frost SpiritReaver",
        "Cryomancer",
        "Dragonslayer General",
        "Glacial Berserker",
        "Dragonslayer",
        "Ninja",
        "Rogue",
    };

    // Room Limit 1 maps (/celestialarena*, /vordredboss, ...): no support can join, so every account
    // solos with the safest DPS (ArchPaladin: sustain + enough damage), falling back to the DPS pool.
    private static readonly string[] SinglePlayerMapClasses = new[] { "ArchPaladin" }
        .Concat(DpsClasses)
        .ToArray();

    private static readonly string[] StoneCrusherSeatClasses =
    {
        "StoneCrusher",
        "Infinity Titan",
        "Bard",
        "Troubador of Love",
        "Oracle",
        "Healer (Rare)",
        "Healer",
    };

    private static readonly string[] ArchPaladinSeatClasses =
    {
        "ArchPaladin",
        "Paladin Chronomancer",
        "Healer (Rare)",
        "Oracle",
        "Healer",
    };

    private static readonly string[] LordOfOrderSeatClasses =
    {
        "Lord of Order",
        "Archfiend",
        "Arachnomancer",
        "Shaman",
        "Mage (Rare)",
        "Mage",
        "Oracle",
    };

    private static readonly string[] VerusSeatClasses =
    {
        "Verus DoomKnight",
        "Kathool Adept",
        "Glacial Berserker",
        "ShadowScythe General",
        "Evolved Shaman",
        "Master Ranger",
        "Oracle",
        "Healer (Rare)",
        "Healer",
    };

    private static readonly string[] BardSeatClasses =
    {
        "Bard",
        "Troubador of Love",
        "Oracle",
        "Healer (Rare)",
        "Healer",
    };

    private static readonly string[] ShamanSeatClasses =
    {
        "Shaman",
        "Evolved Shaman",
        "Healer (Rare)",
        "Healer",
    };

    // Second farm support when all 7 share one room (seat 5).
    private static readonly string[] FarmSecondSupportClasses =
    {
        "Lord of Order",
        "StoneCrusher",
        "Infinity Titan",
        "ArchPaladin",
        "Bard",
        "Oracle",
        "Evolved Shaman",
        "Healer (Rare)",
        "Healer",
    };

    private static readonly string[] FarmClasses =
    {
        "Legion Revenant",
        "ArchMage",
        "King's Echo",
        "Arcana Invoker",
        "Dragon of Time",
        "Kathool Adept",
        "Archfiend",
        "Necrotic Chronomancer",
        "Abyssal Angel",
        "Daimon",
        "Blaze Binder",
        "Eternal Inversionist",
        "Firelord Summoner",
        "Scarlet Sorceress",
        "ShadowScythe General",
        "Darkblood StormKing",
        "Chaos Slayer Berserker",
        "Chaos Slayer Mystic",
        "Chaos Slayer Cleric",
        "Chaos Slayer Thief",
        "Pyromancer",
        "Shaman",
        "Evolved Shaman",
        "Imperial Chunin",
        "Master Ranger",
        "Royal BattleMage",
        "Mage",
    };

    // Seat (0-based) and size of the room this account is in, using the same balanced split as rooms/helpers.
    private (int seat, int roomSize) GetRoomSeat()
    {
        int playerCount = Math.Max(1, Army.ArmyPlayerCount);
        int playerNumber = GetLocalPlayerNumber();

        // Dynamic layout of the running objective: seat = position inside the current room.
        if (Army.HasActiveRoomLayout)
        {
            int room = Army.GetLayoutRoom(playerNumber);
            List<int> members = room >= 0 ? Army.GetLayoutRoomMembers(room) : new List<int>();
            int index = members.IndexOf(playerNumber);
            if (index >= 0)
                return (index, members.Count);
        }

        int cap = _activeSubgroupMaxPlayers > 0 && _activeSubgroupMaxPlayers < playerCount ? _activeSubgroupMaxPlayers : 0;
        if (cap <= 0)
            return (Math.Max(0, playerNumber - 1), playerCount);

        int subgroup = CoreArmyFJ.GetSubgroupIndex(playerNumber, playerCount, cap);
        int first = CoreArmyFJ.GetSubgroupFirstPlayer(subgroup, playerCount, cap);
        int groups = (playerCount + cap - 1) / cap;
        int next = subgroup + 1 < groups ? CoreArmyFJ.GetSubgroupFirstPlayer(subgroup + 1, playerCount, cap) : playerCount + 1;
        return (Math.Max(0, playerNumber - first), Math.Max(1, next - first));
    }

    private string[] GetRoleBossPool()
    {
        if (_singlePlayerMapLoadout)
            return SinglePlayerMapClasses;

        (int seat, int roomSize) = GetRoomSeat();
        return seat switch
        {
            0 => DpsClasses,
            1 => roomSize == 2 ? ArchPaladinSeatClasses : StoneCrusherSeatClasses,
            2 => ArchPaladinSeatClasses,
            3 => LordOfOrderSeatClasses,
            4 => VerusSeatClasses,
            5 => BardSeatClasses,
            _ => ShamanSeatClasses,
        };
    }

    private string[] GetRoleFarmPool()
    {
        // Farm: seat 2 of every room keeps a support class; seat 5 adds a second one when all 7 share a room.
        (int seat, int roomSize) = GetRoomSeat();
        if (seat == 1)
            return StoneCrusherSeatClasses;
        if (seat == 4 && roomSize >= 7)
            return FarmSecondSupportClasses;

        return FarmClasses;
    }

    // Set by PrepareCombatLoadoutForArmy for a Room Limit 1 target; cleared when the objective ends.
    private bool _singlePlayerMapLoadout;
    private string? _lastSolo;
    private string? _lastFarm;
    private int _setClassBusy;
    private bool _cboInitialized;
    private ClassType _syncedClassType = ClassType.None;

    public void SetClass(bool rankUpIfNeeded = false) =>
        SetClass(ClassType.Solo, rankUpIfNeeded);

    public void SetClass(ClassType targetType, bool rankUpIfNeeded = false)
    {
        if (System.Threading.Interlocked.Exchange(ref _setClassBusy, 1) == 1)
        {
            CoreBots.Instance.Logger("SetClass is already running, skipping the overlapping call.");
            return;
        }

        try
        {
            SetClassInner(targetType, rankUpIfNeeded);
        }
        finally
        {
            System.Threading.Volatile.Write(ref _setClassBusy, 0);
        }
    }

    private string ResolveDesiredClass(CoreBots core, ClassType targetType, out ClassType effectiveType)
    {
        if (
            targetType == ClassType.Farm
            && !CoreBots.IsGenericClass(core.FarmClass)
            && !string.IsNullOrWhiteSpace(core.FarmClass)
            && HasClassInInventory(core.FarmClass)
        )
        {
            effectiveType = ClassType.Farm;
            return core.FarmClass;
        }

        effectiveType = targetType == ClassType.Farm
            && !string.Equals(core.FarmClass, core.SoloClass, StringComparison.OrdinalIgnoreCase)
            ? ClassType.Solo
            : targetType;
        return core.SoloClass;
    }

    private void SetClassInner(ClassType targetType, bool rankUpIfNeeded)
    {
        CoreBots core = CoreBots.Instance;
        if (!_cboInitialized || rankUpIfNeeded)
        {
            core.ReadCBO();
            _cboInitialized = true;
        }
        ApplyCurrentArmyRoomSettings();

        // Always use the standard Base mode from Skua's Advanced Skills Set
        core.SoloUseMode = ClassUseMode.Base;
        core.FarmUseMode = ClassUseMode.Base;
        core.DodgeUseMode = ClassUseMode.Base;
        core.BossUseMode = ClassUseMode.Base;

        string[] bossPool = GetRoleBossPool();
        string[] farmPool = GetRoleFarmPool();

        // Two unified compositions:
        // 1. Boss Composition (used for SoloClass, DodgeClass, and BossClass)
        // 2. Farm Composition (AoE farmers + a support on room seat 2, and seat 5 when all 7 share a room)
        string resolvedSolo = ResolveClass(bossPool);
        string resolvedFarm = ResolveClass(farmPool);

        core.SoloClass = resolvedSolo;
        core.DodgeClass = resolvedSolo;
        core.BossClass = resolvedSolo;
        core.FarmClass = resolvedFarm;

        if (
            !string.Equals(_lastSolo, resolvedSolo, StringComparison.OrdinalIgnoreCase)
            || !string.Equals(_lastFarm, resolvedFarm, StringComparison.OrdinalIgnoreCase)
        )
        {
            _syncedClassType = ClassType.None;
        }

        bool Settled(string? className) =>
            CoreBots.IsGenericClass(className)
            || (!string.IsNullOrWhiteSpace(className) && HasRank10Class(className));

        if (
            rankUpIfNeeded
            && (
                !string.Equals(_lastSolo, resolvedSolo, StringComparison.OrdinalIgnoreCase)
                || !string.Equals(_lastFarm, resolvedFarm, StringComparison.OrdinalIgnoreCase)
                || !Settled(resolvedSolo)
                || !Settled(resolvedFarm)
            )
        )
        {
            RankIfNeeded(resolvedSolo, "BossComposition");
            RankIfNeeded(resolvedFarm, "FarmComposition");
            Bot.Sleep(500);
            _lastSolo = resolvedSolo;
            _lastFarm = resolvedFarm;
        }
        else if (string.IsNullOrEmpty(_lastSolo) && string.IsNullOrEmpty(_lastFarm))
        {
            _lastSolo = resolvedSolo;
            _lastFarm = resolvedFarm;
        }

        string desiredClass = ResolveDesiredClass(core, targetType, out ClassType effectiveType);
        string currentClass = Bot.Player.CurrentClass?.Name ?? string.Empty;
        bool alreadyWearingDesired =
            !CoreBots.IsGenericClass(desiredClass)
            && string.Equals(currentClass, desiredClass, StringComparison.OrdinalIgnoreCase);

        if (alreadyWearingDesired)
        {
            Army.EnsureSkillRotationActive();
            _syncedClassType = effectiveType;
            return;
        }

        if (CoreBots.IsGenericClass(desiredClass))
        {
            if (_syncedClassType != effectiveType)
            {
                LeaveCombatRoomForEquipmentChange();
                if (!Army.EnsureOutOfCombatForEquip($"{effectiveType} class"))
                {
                    Army.EnsureSkillRotationActive();
                    return;
                }
                core.EquipClass(effectiveType);
                Army.StartClassSkills(Bot.Player.CurrentClass?.Name);
                _syncedClassType = effectiveType;
            }
            else
            {
                Army.EnsureSkillRotationActive();
            }
            return;
        }

        if (HasClassInInventory(desiredClass))
        {
            LeaveCombatRoomForEquipmentChange();
            // _syncedClassType stays unchanged on a skip, so the next SetClass retries the equip.
            if (!Army.EnsureOutOfCombatForEquip($"class '{desiredClass}'"))
            {
                if (!Bot.Skills.TimerRunning && !string.IsNullOrWhiteSpace(currentClass))
                    Army.StartClassSkills(currentClass);
                return;
            }
            EnsureCombatEnhancementReady(desiredClass, allowFullGearEnhance: false);
            // By ID first: core.EquipClass alone loops forever on a class whose name is shared
            // with another item (see EquipClassById). Once the class is worn, EquipClass is a no-op
            // equip that only starts the skills.
            if (!EquipClassById(desiredClass))
            {
                if (!Bot.Skills.TimerRunning && !string.IsNullOrWhiteSpace(currentClass))
                    Army.StartClassSkills(currentClass);
                return;
            }
            core.EquipClass(effectiveType);
            Army.StartClassSkills(Bot.Player.CurrentClass?.Name ?? desiredClass);
            _syncedClassType = effectiveType;
        }
        else if (!Bot.Skills.TimerRunning && !string.IsNullOrWhiteSpace(currentClass))
        {
            Army.StartClassSkills(currentClass);
        }
    }
    #endregion SetClass

    #region Enhance & Rank-up
    private bool IsDisableAutoEnhanceEnabled() =>
        CoreBots.Instance.CBOBool("DisableAutoEnhance", out bool disabled) && disabled;

    private readonly HashSet<string> _enhancedAtCapCache = new(StringComparer.OrdinalIgnoreCase);
    private string? _lastSmartEnhancedClass;
    private string? _lastSmartEnhancedGearSignature;

    private string GetEquippedCombatGearSignature()
    {
        if (Bot.Inventory?.Items == null)
            return string.Empty;

        string weapon =
            Bot.Inventory.Items.FirstOrDefault(x =>
                x != null && x.Equipped && string.Equals(x.ItemGroup, "Weapon", StringComparison.OrdinalIgnoreCase)
            )?.Name
            ?? string.Empty;
        string helm =
            Bot.Inventory.Items.FirstOrDefault(x => x != null && x.Equipped && x.Category == ItemCategory.Helm)?.Name
            ?? string.Empty;
        string cape =
            Bot.Inventory.Items.FirstOrDefault(x => x != null && x.Equipped && x.Category == ItemCategory.Cape)?.Name
            ?? string.Empty;

        return $"{weapon}|{helm}|{cape}";
    }

    private bool NeedsOnDemandEnhancement(string className, int minLevelGap = 10)
    {
        if (Bot.Inventory?.Items == null)
            return false;

        string normalizedClass = className.Trim();
        int cap = Math.Min(Bot.Player.Level, 100);

        InventoryItem? classItem = Bot.Inventory.Items.FirstOrDefault(i =>
            i != null
            && i.Category == ItemCategory.Class
            && i.Name?.Trim().Equals(normalizedClass, StringComparison.OrdinalIgnoreCase) == true
        );
        if (classItem != null && classItem.EnhancementLevel <= 0)
            return true;

        bool hasUnenhancedEquipped = Bot.Inventory.Items.Any(x =>
            x != null
            && x.Equipped
            && (
                string.Equals(x.ItemGroup, "Weapon", StringComparison.OrdinalIgnoreCase)
                || x.Category == ItemCategory.Helm
                || x.Category == ItemCategory.Cape
            )
            && x.EnhancementLevel <= 0
        );
        if (hasUnenhancedEquipped)
            return true;

        // Every class has its own predetermined enhancement kit (Lucky/Wizard/Healer/Forge/Awe).
        // Whenever the combat class or equipped gear changes, re-apply SmartEnhance for that class.
        if (!string.Equals(_lastSmartEnhancedClass, normalizedClass, StringComparison.OrdinalIgnoreCase))
            return true;

        string currentGearSignature = GetEquippedCombatGearSignature();
        if (!string.Equals(_lastSmartEnhancedGearSignature, currentGearSignature, StringComparison.OrdinalIgnoreCase))
            return true;

        if (_enhancedAtCapCache.Contains($"{normalizedClass}:{cap}"))
            return false;

        if (classItem != null && cap - classItem.EnhancementLevel >= minLevelGap)
            return true;

        return Bot.Inventory.Items.Any(x =>
            x != null
            && x.Equipped
            && (
                string.Equals(x.ItemGroup, "Weapon", StringComparison.OrdinalIgnoreCase)
                || x.Category == ItemCategory.Helm
                || x.Category == ItemCategory.Cape
            )
            && cap - x.EnhancementLevel >= minLevelGap
        );
    }

    private void EnhanceClassForArmyRespectingGearPolicy(string className, bool allowFullGearEnhance) =>
        EnsureCombatEnhancementReady(className, allowFullGearEnhance);

    private void ApplyAndRecordSmartEnhance(string className)
    {
        if (string.IsNullOrWhiteSpace(className))
            return;

        string normalizedClass = className.Trim();
        int cap = Math.Min(Bot.Player.Level, 100);
        Adv.SmartEnhance(normalizedClass);
        _lastSmartEnhancedClass = normalizedClass;
        _lastSmartEnhancedGearSignature = GetEquippedCombatGearSignature();
        _enhancedAtCapCache.Add($"{normalizedClass}:{cap}");
    }

    private void EnsureCombatEnhancementReady(string className, bool allowFullGearEnhance, int minLevelGap = 10)
    {
        if (string.IsNullOrWhiteSpace(className))
            return;

        InventoryItem? classItem = Bot.Inventory?.Items.FirstOrDefault(i =>
            i != null
            && i.Category == ItemCategory.Class
            && i.Name?.Trim().Equals(className.Trim(), StringComparison.OrdinalIgnoreCase) == true
        );

        // Unenhanced Lv 0 classes (e.g. freshly dropped Blood Sorceress / Scarlet Sorceress) cannot be equipped in AQW
        // until enhanced at least once. Enhance only the class item when DisableAutoEnhance or PreserveEquippedGear is active.
        if (classItem != null && classItem.EnhancementLevel <= 0)
        {
            LeaveCombatRoomForEquipmentChange();
            Adv.EnhanceItem(
                classItem.Name ?? className,
                EnhancementType.Lucky,
                CapeSpecial.None,
                HelmSpecial.None,
                WeaponSpecial.None,
                logging: false,
                bypassDisableAutoEnhance: true
            );
            if (!allowFullGearEnhance || ShouldPreserveEquippedGear() || IsDisableAutoEnhanceEnabled())
                return;
        }

        if (!allowFullGearEnhance || ShouldPreserveEquippedGear() || IsDisableAutoEnhanceEnabled())
            return;

        if (!NeedsOnDemandEnhancement(className, minLevelGap))
            return;

        LeaveCombatRoomForEquipmentChange();
        ApplyAndRecordSmartEnhance(className);
    }

    private void PrepareCombatLoadoutForArmy(ClassType role, string? targetMap = null, bool singlePlayerMap = false)
    {
        _singlePlayerMapLoadout =
            role != ClassType.Farm && (singlePlayerMap || Army.IsSinglePlayerMap(targetMap));
        string? targetRace = role == ClassType.Boss ? DetectCurrentCellMonsterRace() : null;
        if (Bot.Player.InCombat || Bot.Monsters.CurrentMonsters.Count > 0)
            LeaveCombatRoomForEquipmentChange();
        EnsureBestStaticBoostGearEquipped(role == ClassType.Boss ? BoostObjective.Combat : BoostObjective.Balanced, targetRace);
        SetClass(role);
        string? activeClass = Bot.Player.CurrentClass?.Name;
        if (!string.IsNullOrWhiteSpace(activeClass))
            EnsureCombatEnhancementReady(activeClass, allowFullGearEnhance: true);

        if (!string.IsNullOrWhiteSpace(targetMap))
        {
            Army.EnsureMapAccessBypass(targetMap);
            if (
                !ShouldSkipMapVerification(targetMap)
                && !string.Equals(Bot.Map?.Name, targetMap, StringComparison.OrdinalIgnoreCase)
            )
            {
                if (!JoinMapVerified(targetMap))
                    CoreBots.Instance.Logger($"Pre-join to '/{targetMap}' skipped or unavailable; continuing ready check.");
            }
        }

        if (!string.IsNullOrWhiteSpace(Bot.Player.CurrentClass?.Name))
            Army.EnsureSkillRotationActive();
    }

    private bool RunBracketLevelAndEnhance(string objectiveName, int targetLevel)
    {
        string targetExpMap = targetLevel switch
        {
            <= 10 => "oaklore",
            <= 20 => "swordhavenundead",
            <= 60 => "icestormarena",
            < 75 => "battlegrounde",
            _ => "icestormunder",
        };
        // On-demand enhancement policy: only level up here; enhancements are applied lazily
        // when the next rank-up or combat Ready Check actually requires the equipped gear.
        return RunSubgroupCooperativeObjective(
            0,
            objectiveName,
            () => Bot.Player.Level >= targetLevel,
            () =>
            {
                if (Bot.Player.Level < targetLevel)
                {
                    EnsureBestStaticBoostGearEquipped(BoostObjective.Exp);
                    SetClass(ClassType.Farm);
                    Farm.Experience(targetLevel);
                    EnsureBestStaticBoostGearEquipped(BoostObjective.Balanced);
                }
            },
            (targetPlayerNumber, targetPlayerName) =>
            {
                Army.CoordinateFollowAndCombat(
                    targetPlayerName,
                    "*",
                    compositionType: ClassType.Farm,
                    targetMap: targetExpMap
                );
            },
            prepareForCombat: () =>
            {
                PrepareCombatLoadoutForArmy(ClassType.Farm, targetExpMap);
                EnsureBestStaticBoostGearEquipped(BoostObjective.Exp);
            },
            targetMap: targetExpMap
        );
    }

    // Helper side of every class rank-up objective. Adv.RankUpClass grinds CP in /icestormarena
    // (/icestormunder at Lv 75+), always in the Army private room. Without targetMap the helper only
    // tried /goto, which failed 12x and left it idle in sleep mode (BRACKET55_CRYO_RANK_10, 2026-11-28);
    // with it the helper joins the same map/room (falling back between the two maps by level) and
    // fights there with its Farm composition class.
    private void HelpRankUpClass(string targetPlayerName) =>
        Army.CoordinateFollowAndCombat(
            targetPlayerName,
            "*",
            compositionType: ClassType.Farm,
            targetMap: Bot.Player.Level >= 75 ? "icestormunder" : "icestormarena"
        );

    private void RankUpClassForArmy(string className)
    {
        if (string.IsNullOrWhiteSpace(className) || Bot.ShouldExit)
            return;

        if (!HasClassInInventory(className))
        {
            CoreBots.Instance.Logger($"WARNING: Cannot rank up class '{className}' because it is not in inventory.");
            return;
        }

        bool preserveGear = ShouldPreserveEquippedGear();
        if (!preserveGear && !HasRank10Class(className))
            EnsureBestStaticBoostGearEquipped(BoostObjective.ClassPoints);

        // If the class is not yet equipped, step out to /whitemap first so SmartEnhance and Equip
        // cannot be blocked by monster aggro, kill-credit, or party buffs in the room.
        if (!string.Equals(Bot.Player.CurrentClass?.Name, className, StringComparison.OrdinalIgnoreCase))
        {
            LeaveCombatRoomForEquipmentChange();
            EnhanceClassForArmyRespectingGearPolicy(className, allowFullGearEnhance: !preserveGear);
            EquipClassById(className);
        }

        _syncedClassType = ClassType.None;

        // Start Skua's Advanced Skills Set rotation for the class being ranked up!
        // (Adv.RankUpClass only calls Core.Equip, which does not start Bot.Skills.StartAdvanced!)
        Army.StartClassSkills(className);

        // Official Farm.IcestormArena sends Lv 50-60 to cell r16, whose Lv 50 screen moved to
        // /icestormunder (Lv 75): the jump lands in moveFrame ("level up before facing...") forever.
        // Rank those levels in r14 (Lv 35 screen) instead; at Lv 61+ the official farm takes over.
        RankUpClassInIcestormR14(className);
        if (HasRank10Class(className))
            return;

        if (preserveGear)
        {
            // Adv.RankUpClass calls SmartEnhance(className) internally without ForceEnh, which would overwrite
            // equipped endgame Forge enhancements on Weapon/Helm/Cape. Farm /icestormarena CP directly instead.
            if (!HasRank10Class(className))
            {
                Farm.ToggleBoost(BoostType.Class);
                Farm.IcestormArena(Bot.Player.Level, true);
                CoreBots.Instance.Jump("Enter");
                Bot.Options.AggroMonsters = false;
                Farm.ToggleBoost(BoostType.Class, false);
            }
            return;
        }

        // Pass gearRestore: false so that when this account hits Rank 10 in /icestormarena while other
        // accounts are still fighting, it doesn't try to restore/re-enhance old gear inside the active combat room!
        Adv.RankUpClass(className, gearRestore: false);
    }

    private void RankUpClassInIcestormR14(string className)
    {
        bool InBrokenBracket() => Bot.Player.Level >= 50 && Bot.Player.Level < 61;
        if (!InBrokenBracket() || HasRank10Class(className))
            return;

        CoreBots core = CoreBots.Instance;
        core.Logger($"Ranking '{className}' in /icestormarena r14 (Lv {Bot.Player.Level}; official r16 is unreachable).");
        Farm.ToggleBoost(BoostType.Class);
        try
        {
            while (!Bot.ShouldExit && InBrokenBracket() && Bot.Player.CurrentClassRank < 10)
            {
                if (!Bot.Player.Alive)
                {
                    Bot.Wait.ForTrue(() => Bot.Player.Alive, 20);
                    continue;
                }

                if (!string.Equals(Bot.Map?.Name, "icestormarena", StringComparison.OrdinalIgnoreCase))
                {
                    core.Join("icestormarena");
                    Bot.Wait.ForMapLoad("icestormarena");
                }

                if (Bot.Player.Cell != "r14")
                {
                    core.Jump("r14", "Left");
                    Bot.Wait.ForCellChange("r14");
                }

                Bot.Options.AggroMonsters = true;
                Bot.Combat.Attack("*");
                core.Sleep(200);
            }
        }
        finally
        {
            Bot.Options.AggroMonsters = false;
            core.Jump("Enter");
            Farm.ToggleBoost(BoostType.Class, false);
        }
    }

    private bool RunBlacksmithingRank4Step(string objectiveName, Func<bool> alreadySatisfied)
    {
        bool IsDone() => alreadySatisfied() || Farm.FactionRank("Blacksmithing") >= 4;

        return RunCooperativeObjective(
            objectiveName,
            IsDone,
            () =>
            {
                if (IsDone())
                    return;

                SetClass(ClassType.Farm);
                FarmBlacksmithingRank4();
            },
            (targetPlayerNumber, targetPlayerName) =>
            {
                Army.CoordinateFollowAndCombat(targetPlayerName, compositionType: ClassType.Farm);
            }
        );
    }

    private void FarmBlacksmithingRank4()
    {
        if (Bot.ShouldExit || Farm.FactionRank("Blacksmithing") >= 4)
            return;

        CoreBots core = CoreBots.Instance;
        core.Logger("Farming Blacksmithing Rank 4 via Quest 2777 in /greenguardwest...");
        int turnIns = 0;
        try
        {
            while (!Bot.ShouldExit && Farm.FactionRank("Blacksmithing") < 4)
            {
                if (!Bot.Quests.IsInProgress(2777))
                    core.EnsureAccept(2777);

                // Quest 2777 needs both socks (CoreFarms.BlacksmithingREP / CyseroMerge farm both).
                core.HuntMonster("greenguardeast", "Wolf", "Furry Lost Sock", 2, isTemp: true, log: false);
                if (Bot.ShouldExit)
                    break;
                core.KillMonster("greenguardwest", "West4", "Right", "Slime", "Slimy Lost Sock", 5, isTemp: true, log: false);

                if (Bot.ShouldExit)
                    break;

                bool completed = core.EnsureComplete(2777);
                if (!completed)
                {
                    core.JumpWait();
                    Bot.Sleep(500);
                    completed = core.EnsureComplete(2777);
                }

                if (completed)
                {
                    Bot.Wait.ForTrue(
                        () => !Bot.Quests.IsInProgress(2777)
                            && !Bot.TempInv.Contains("Slimy Lost Sock", 5)
                            && !Bot.TempInv.Contains("Furry Lost Sock", 2),
                        15
                    );
                    turnIns++;
                    if (turnIns == 1 || turnIns % 5 == 0 || Farm.FactionRank("Blacksmithing") >= 4)
                    {
                        core.Logger(
                            $"Blacksmithing Rep 4 progress: {Farm.TotalFactionRep("Blacksmithing")}/10000 "
                                + $"(Rank {Farm.FactionRank("Blacksmithing")}, turn-in #{turnIns})."
                        );
                    }
                }
            }
        }
        finally
        {
            Farm.ToggleBoost(BoostType.Reputation, false);
            if (Bot.Quests.IsInProgress(2777))
                core.AbandonQuest(2777);
            LeaveCombatRoomForEquipmentChange();
        }
    }

    private void LeaveCombatRoomForEquipmentChange()
    {
        try
        {
            Bot.Skills.Stop();
        }
        catch
        {
            // Ignore if skill timer is not active
        }

        if (Bot.Player.HasTarget)
            Bot.Combat.CancelTarget();

        Bot.Options.AttackWithoutTarget = false;
        Bot.Options.AggroAllMonsters = false;
        Bot.Options.AggroMonsters = false;

        // 1. Leave combat on the current map first: JumpWait, then the map's known safe cell
        //    (xantown r12 - its Enter cell has monsters and JumpWait rejects every r* cell).
        if (Bot.Player.InCombat || Bot.Monsters.CurrentMonsters.Count > 0)
            Army.TryLeaveCombatInPlace(20);

        // 2. Only fall back to /whitemap if the current cell still has monsters or combat did not exit.
        //    Bounded join: Core.Join's 20 retries cost ~5 min per call when the server refuses it.
        string currentMap = Bot.Map?.Name ?? string.Empty;
        if (
            !string.Equals(currentMap, "whitemap", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(currentMap, "battleon", StringComparison.OrdinalIgnoreCase)
            && (Bot.Player.InCombat || Bot.Monsters.CurrentMonsters.Count > 0)
            && Army.TryJoinWhitemapQuick()
        )
        {
            CoreBots.Instance.JumpWait();
            Bot.Wait.ForCombatExit(20);
        }
    }
    #endregion Enhance & Rank-up

    #region Boost gear
    private readonly HashSet<int> _unequippableBoostItemIds = new();

    private readonly struct BoostProfile
    {
        public double DmgAll { get; init; }
        public double Chaos { get; init; }
        public double Dragonkin { get; init; }
        public double Elemental { get; init; }
        public double Human { get; init; }
        public double Undead { get; init; }
        public double Cp { get; init; }
        public double Exp { get; init; }
        public double Gold { get; init; }
        public double Rep { get; init; }

        public bool HasAnyBoost =>
            DmgAll > 0
            || Chaos > 0
            || Dragonkin > 0
            || Elemental > 0
            || Human > 0
            || Undead > 0
            || Cp > 0
            || Exp > 0
            || Gold > 0
            || Rep > 0;
    }

    private static double ParseBoostFraction(string rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
            return 0;

        string cleaned = rawValue.Trim();
        bool hasPercent = cleaned.EndsWith("%", StringComparison.Ordinal);
        if (hasPercent)
            cleaned = cleaned.Substring(0, cleaned.Length - 1).Trim();
        if (cleaned.StartsWith("+", StringComparison.Ordinal))
            cleaned = cleaned.Substring(1).Trim();

        if (!double.TryParse(cleaned, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            return 0;
        if (!double.IsFinite(value) || value <= 0)
            return 0;

        double bonus = hasPercent || value >= 5.0
            ? value / 100.0
            : value >= 1.0
                ? value - 1.0
                : value;

        return Math.Max(0, bonus);
    }

    private static BoostProfile ParseBoostProfile(ItemBase? item)
    {
        string? meta = item?.Meta;
        if (string.IsNullOrWhiteSpace(meta))
            return default;

        double dmgAll = 0;
        double chaos = 0;
        double dragonkin = 0;
        double elemental = 0;
        double human = 0;
        double undead = 0;
        double cp = 0;
        double exp = 0;
        double gold = 0;
        double rep = 0;

        string[] entries = meta.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string entry in entries)
        {
            int sepIndex = entry.IndexOf(':');
            if (sepIndex < 0)
                sepIndex = entry.IndexOf('=');
            if (sepIndex <= 0 || sepIndex >= entry.Length - 1)
                continue;

            string key = entry.Substring(0, sepIndex).Trim().ToLowerInvariant();
            double fraction = ParseBoostFraction(entry.Substring(sepIndex + 1));
            if (fraction <= 0)
                continue;

            switch (key)
            {
                case "dmgall":
                case "alldmg":
                case "all":
                    dmgAll = Math.Max(dmgAll, fraction);
                    break;
                case "chaos":
                    chaos = Math.Max(chaos, fraction);
                    break;
                case "dragonkin":
                case "dragon":
                    dragonkin = Math.Max(dragonkin, fraction);
                    break;
                case "elemental":
                    elemental = Math.Max(elemental, fraction);
                    break;
                case "human":
                    human = Math.Max(human, fraction);
                    break;
                case "undead":
                    undead = Math.Max(undead, fraction);
                    break;
                case "cp":
                case "classpoints":
                    cp = Math.Max(cp, fraction);
                    break;
                case "exp":
                case "xp":
                    exp = Math.Max(exp, fraction);
                    break;
                case "gold":
                    gold = Math.Max(gold, fraction);
                    break;
                case "rep":
                case "reputation":
                    rep = Math.Max(rep, fraction);
                    break;
            }
        }

        return new BoostProfile
        {
            DmgAll = dmgAll,
            Chaos = chaos,
            Dragonkin = dragonkin,
            Elemental = elemental,
            Human = human,
            Undead = undead,
            Cp = cp,
            Exp = exp,
            Gold = gold,
            Rep = rep,
        };
    }

    private static bool Dominates(in BoostProfile a, in BoostProfile b)
    {
        const double eps = 1e-6;
        return a.DmgAll >= b.DmgAll - eps
            && a.Chaos >= b.Chaos - eps
            && a.Dragonkin >= b.Dragonkin - eps
            && a.Elemental >= b.Elemental - eps
            && a.Human >= b.Human - eps
            && a.Undead >= b.Undead - eps
            && a.Cp >= b.Cp - eps
            && a.Exp >= b.Exp - eps
            && a.Gold >= b.Gold - eps
            && a.Rep >= b.Rep - eps;
    }

    private static double Max4(double v1, double v2, double v3, double v4) =>
        Math.Max(Math.Max(v1, v2), Math.Max(v3, v4));

    private enum BoostObjective
    {
        Balanced,
        Combat,
        Exp,
        Gold,
        Rep,
        ClassPoints,
    }

    private BoostObjective _activeBoostObjective = BoostObjective.Balanced;

    private static string? NormalizeMonsterRace(string? race)
    {
        if (string.IsNullOrWhiteSpace(race))
            return null;

        string trimmed = race.Trim();
        if (trimmed.Equals("None", StringComparison.OrdinalIgnoreCase))
            return null;
        if (trimmed.Contains("Chaos", StringComparison.OrdinalIgnoreCase))
            return "Chaos";
        if (trimmed.Contains("Dragon", StringComparison.OrdinalIgnoreCase))
            return "Dragonkin";
        if (trimmed.Contains("Elemental", StringComparison.OrdinalIgnoreCase))
            return "Elemental";
        if (trimmed.Contains("Human", StringComparison.OrdinalIgnoreCase))
            return "Human";
        if (trimmed.Contains("Undead", StringComparison.OrdinalIgnoreCase))
            return "Undead";

        return null;
    }

    private string? DetectCurrentCellMonsterRace()
    {
        try
        {
            string? targetRace = NormalizeMonsterRace(
                Bot.Flash.GetGameObject("world.myAvatar.target.objData.sRace")
            );
            if (!string.IsNullOrEmpty(targetRace))
                return targetRace;

            if (Bot.Monsters?.CurrentMonsters != null)
            {
                foreach (var monster in Bot.Monsters.CurrentMonsters)
                {
                    if (monster == null || !monster.Alive || monster.MapID <= 0)
                        continue;

                    string? race = NormalizeMonsterRace(
                        Bot.Flash.GetGameObject($"world.monsters.{monster.MapID}.objData.sRace")
                    );
                    if (!string.IsNullOrEmpty(race))
                        return race;
                }
            }
        }
        catch
        {
            // Ignore transient Flash lookup errors when not in combat or map is transitioning.
        }

        return null;
    }

    private static double ScoreStaticLoadout(
        in BoostProfile w,
        in BoostProfile a,
        in BoostProfile c,
        in BoostProfile h,
        int playerLevel,
        BoostObjective objective = BoostObjective.Balanced,
        string? targetRace = null
    )
    {
        double dmgAll = Max4(w.DmgAll, a.DmgAll, c.DmgAll, h.DmgAll);
        double chaos = Max4(w.Chaos, a.Chaos, c.Chaos, h.Chaos);
        double dragonkin = Max4(w.Dragonkin, a.Dragonkin, c.Dragonkin, h.Dragonkin);
        double elemental = Max4(w.Elemental, a.Elemental, c.Elemental, h.Elemental);
        double human = Max4(w.Human, a.Human, c.Human, h.Human);
        double undead = Max4(w.Undead, a.Undead, c.Undead, h.Undead);
        double cp = Max4(w.Cp, a.Cp, c.Cp, h.Cp);
        double exp = Max4(w.Exp, a.Exp, c.Exp, h.Exp);
        double gold = Max4(w.Gold, a.Gold, c.Gold, h.Gold);
        double rep = Max4(w.Rep, a.Rep, c.Rep, h.Rep);

        double combatFactor;
        if (!string.IsNullOrEmpty(targetRace))
        {
            double targetedRaceBoost = targetRace switch
            {
                "Chaos" => chaos,
                "Dragonkin" => dragonkin,
                "Elemental" => elemental,
                "Human" => human,
                "Undead" => undead,
                _ => 0.0,
            };
            combatFactor = (1.0 + dmgAll) * (1.0 + targetedRaceBoost) - 1.0;
        }
        else
        {
            double dmgFactorChaos = (1.0 + dmgAll) * (1.0 + chaos) - 1.0;
            double dmgFactorDragon = (1.0 + dmgAll) * (1.0 + dragonkin) - 1.0;
            double dmgFactorElem = (1.0 + dmgAll) * (1.0 + elemental) - 1.0;
            double dmgFactorHuman = (1.0 + dmgAll) * (1.0 + human) - 1.0;
            double dmgFactorUndead = (1.0 + dmgAll) * (1.0 + undead) - 1.0;

            combatFactor =
                0.25 * dmgAll
                + 0.15 * (dmgFactorChaos + dmgFactorDragon + dmgFactorElem + dmgFactorHuman + dmgFactorUndead);
        }

        double effectiveExp = playerLevel >= 100 ? 0.0 : exp;

        return objective switch
        {
            BoostObjective.Combat =>
                combatFactor * 1500.0 + cp * 60.0 + effectiveExp * 60.0 + rep * 50.0 + gold * 40.0,
            BoostObjective.ClassPoints =>
                cp * 1500.0 + combatFactor * 450.0 + effectiveExp * 80.0 + rep * 60.0 + gold * 50.0,
            BoostObjective.Exp =>
                effectiveExp * 1500.0 + combatFactor * 450.0 + cp * 80.0 + rep * 60.0 + gold * 50.0,
            BoostObjective.Rep =>
                rep * 1500.0 + combatFactor * 450.0 + cp * 60.0 + effectiveExp * 60.0 + gold * 50.0,
            BoostObjective.Gold =>
                gold * 1500.0 + combatFactor * 450.0 + cp * 60.0 + effectiveExp * 60.0 + rep * 50.0,
            _ =>
                combatFactor * 1000.0 + cp * 120.0 + effectiveExp * 120.0 + rep * 100.0 + gold * 80.0,
        };
    }

    private sealed class BoostCandidate
    {
        public BoostCandidate(InventoryItem? item, BoostProfile profile, bool isBankItem)
        {
            Item = item;
            Profile = profile;
            IsBankItem = isBankItem;
        }

        public InventoryItem? Item { get; }
        public BoostProfile Profile { get; }
        public bool IsBankItem { get; }
        public bool IsEquipped => Item?.Equipped == true;
    }

    private bool ShouldPreserveEquippedGear()
    {
        CoreBots core = CoreBots.Instance;
        if (core.CBOBool("DisableBestGear", out bool disableBestGear) && disableBestGear)
            return true;

        if (Bot.Config == null)
            return false;

        BoostGearPolicy policy = Bot.Config.Get<BoostGearPolicy>("BoostGearPolicy");
        if (policy == BoostGearPolicy.KeepEquippedGear)
            return true;

        string? keepPlayers = Bot.Config.Get<string>("KeepEquippedGearPlayers");
        if (string.IsNullOrWhiteSpace(keepPlayers))
            return false;

        int localPlayerNumber = GetLocalPlayerNumber();
        string localUsername = Bot.Player?.Username?.Trim() ?? string.Empty;
        string[] tokens = keepPlayers.Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string rawToken in tokens)
        {
            string token = rawToken.Trim();
            if (string.IsNullOrEmpty(token))
                continue;

            if (int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out int playerNumber) && playerNumber == localPlayerNumber)
                return true;

            if (!string.IsNullOrEmpty(localUsername) && string.Equals(token, localUsername, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private List<InventoryItem> EnumerateOwnedInventoryAndBankItems()
    {
        var byId = new Dictionary<int, InventoryItem>();

        if (Bot.Inventory?.Items != null)
        {
            foreach (InventoryItem item in Bot.Inventory.Items)
            {
                if (item != null && item.ID > 0 && !byId.ContainsKey(item.ID))
                    byId[item.ID] = item;
            }
        }

        if (Bot.Bank?.Items != null)
        {
            foreach (InventoryItem item in Bot.Bank.Items)
            {
                if (item != null && item.ID > 0 && !byId.ContainsKey(item.ID))
                    byId[item.ID] = item;
            }
        }

        return byId.Values.ToList();
    }

    private static bool MatchesBoostSlot(InventoryItem item, string slotKey) =>
        slotKey switch
        {
            "Weapon" => string.Equals(item.ItemGroup, "Weapon", StringComparison.OrdinalIgnoreCase),
            "Armor" => item.Category == ItemCategory.Armor,
            "Cape" => item.Category == ItemCategory.Cape,
            "Helm" => item.Category == ItemCategory.Helm,
            _ => false,
        };

    private List<BoostCandidate> GetPrunedSlotCandidates(
        List<InventoryItem> ownedItems,
        string slotKey,
        int playerLevel,
        bool isMember,
        string? targetRace,
        out BoostCandidate currentCandidate
    )
    {
        InventoryItem? equippedItem = null;
        var rawBoostCandidates = new List<BoostCandidate>();

        foreach (InventoryItem item in ownedItems)
        {
            if (item == null || item.Temp || !MatchesBoostSlot(item, slotKey))
                continue;

            if (item.Equipped)
                equippedItem = item;

            if (!item.Equipped)
            {
                if (_unequippableBoostItemIds.Contains(item.ID))
                    continue;
                if (item.Upgrade && !isMember)
                    continue;
            }

            BoostProfile profile = ParseBoostProfile(item);
            if (!item.Equipped && !profile.HasAnyBoost)
                continue;

            bool isBankOnly = !Bot.Inventory!.Contains(item.ID);
            rawBoostCandidates.Add(new BoostCandidate(item, profile, isBankOnly));
        }

        currentCandidate =
            rawBoostCandidates.FirstOrDefault(c => c.IsEquipped)
            ?? new BoostCandidate(equippedItem, ParseBoostProfile(equippedItem), false);

        var pruned = new List<BoostCandidate> { currentCandidate };
        BoostProfile zero = default;

        // Sort higher-value single-slot items first so dominance filtering converges immediately.
        foreach (
            BoostCandidate candidate in rawBoostCandidates
                .Where(c => !c.IsEquipped)
                .OrderByDescending(c => ScoreStaticLoadout(c.Profile, zero, zero, zero, playerLevel, _activeBoostObjective, targetRace))
                .ThenBy(c => c.IsBankItem ? 1 : 0)
                .ThenBy(c => c.Item?.ID ?? 0)
        )
        {
            bool dominated = pruned.Any(existing =>
                Dominates(existing.Profile, candidate.Profile)
                && (
                    !Dominates(candidate.Profile, existing.Profile)
                    || existing.IsEquipped
                    || !existing.IsBankItem && candidate.IsBankItem
                )
            );

            if (!dominated)
            {
                pruned.Add(candidate);
                if (pruned.Count >= 9)
                    break;
            }
        }

        return pruned;
    }

    private List<InventoryItem> ResolveBestStaticBoostSwaps(string? targetRace = null)
    {
        var swaps = new List<InventoryItem>();
        if (ShouldPreserveEquippedGear() || Bot.Inventory == null)
            return swaps;

        int playerLevel = Bot.Player.Level;
        bool isMember = CoreBots.Instance.IsMember;
        List<InventoryItem> owned = EnumerateOwnedInventoryAndBankItems();

        List<BoostCandidate> weapons = GetPrunedSlotCandidates(owned, "Weapon", playerLevel, isMember, targetRace, out BoostCandidate curW);
        List<BoostCandidate> armors = GetPrunedSlotCandidates(owned, "Armor", playerLevel, isMember, targetRace, out BoostCandidate curA);
        List<BoostCandidate> capes = GetPrunedSlotCandidates(owned, "Cape", playerLevel, isMember, targetRace, out BoostCandidate curC);
        List<BoostCandidate> helms = GetPrunedSlotCandidates(owned, "Helm", playerLevel, isMember, targetRace, out BoostCandidate curH);

        double currentScore = ScoreStaticLoadout(curW.Profile, curA.Profile, curC.Profile, curH.Profile, playerLevel, _activeBoostObjective, targetRace);
        double bestScore = currentScore;
        int bestEquippedCount =
            (curW.IsEquipped ? 1 : 0)
            + (curA.IsEquipped ? 1 : 0)
            + (curC.IsEquipped ? 1 : 0)
            + (curH.IsEquipped ? 1 : 0);

        BoostCandidate bestW = curW;
        BoostCandidate bestA = curA;
        BoostCandidate bestC = curC;
        BoostCandidate bestH = curH;

        foreach (BoostCandidate w in weapons)
        foreach (BoostCandidate a in armors)
        foreach (BoostCandidate c in capes)
        foreach (BoostCandidate h in helms)
        {
            double score = ScoreStaticLoadout(w.Profile, a.Profile, c.Profile, h.Profile, playerLevel, _activeBoostObjective, targetRace);
            int equippedCount =
                (w.IsEquipped ? 1 : 0)
                + (a.IsEquipped ? 1 : 0)
                + (c.IsEquipped ? 1 : 0)
                + (h.IsEquipped ? 1 : 0);

            if (
                score > bestScore + 1e-4
                || (Math.Abs(score - bestScore) <= 1e-4 && equippedCount > bestEquippedCount)
            )
            {
                bestScore = score;
                bestEquippedCount = equippedCount;
                bestW = w;
                bestA = a;
                bestC = c;
                bestH = h;
            }
        }

        double minImprovement = string.IsNullOrEmpty(targetRace) ? 1e-4 : 15.0;
        if (bestScore <= currentScore + minImprovement)
            return swaps;

        if (bestW.Item != null && !bestW.IsEquipped)
            swaps.Add(bestW.Item);
        if (bestA.Item != null && !bestA.IsEquipped)
            swaps.Add(bestA.Item);
        if (bestC.Item != null && !bestC.IsEquipped)
            swaps.Add(bestC.Item);
        if (bestH.Item != null && !bestH.IsEquipped)
            swaps.Add(bestH.Item);

        return swaps;
    }

    private bool HasPendingBoostGearUpgrade() => ResolveBestStaticBoostSwaps().Count > 0;

    private bool HasOwnedBoostWeaponAtLeast(double minDmgAll)
    {
        bool isMember = CoreBots.Instance.IsMember;
        foreach (InventoryItem item in EnumerateOwnedInventoryAndBankItems())
        {
            if (item == null || item.Temp || !MatchesBoostSlot(item, "Weapon"))
                continue;
            if ((item.Upgrade && !isMember) || _unequippableBoostItemIds.Contains(item.ID))
                continue;

            BoostProfile profile = ParseBoostProfile(item);
            if (profile.DmgAll >= minDmgAll - 1e-6)
                return true;

            string trimmedName = item.Name?.Trim() ?? string.Empty;
            if (
                minDmgAll <= 0.15 + 1e-6
                && (
                    string.Equals(trimmedName, "Burning Blade", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(trimmedName, "Burning Blade of Abezeth", StringComparison.OrdinalIgnoreCase)
                )
            )
                return true;
            if (
                minDmgAll <= 0.30 + 1e-6
                && string.Equals(trimmedName, "Burning Blade of Abezeth", StringComparison.OrdinalIgnoreCase)
            )
                return true;
        }

        return false;
    }

    private bool HasOwnedCapeOfAweOrBetter()
    {
        CoreBots core = CoreBots.Instance;
        if (core.CheckInventory("Cape of Awe", toInv: false))
            return true;

        bool isMember = core.IsMember;
        int playerLevel = Bot.Player.Level;
        bool isMaxLevel = playerLevel >= 100;

        foreach (InventoryItem item in EnumerateOwnedInventoryAndBankItems())
        {
            if (item == null || item.Temp || !MatchesBoostSlot(item, "Cape"))
                continue;
            if ((item.Upgrade && !isMember) || _unequippableBoostItemIds.Contains(item.ID))
                continue;

            BoostProfile profile = ParseBoostProfile(item);
            bool coversResources =
                profile.Cp >= 0.25 - 1e-6
                && profile.Gold >= 0.25 - 1e-6
                && profile.Rep >= 0.25 - 1e-6
                && (isMaxLevel || profile.Exp >= 0.25 - 1e-6);

            if (coversResources)
                return true;
        }

        return false;
    }

    private void EnsureBestStaticBoostGearEquipped(BoostObjective? objective = null, string? targetRace = null)
    {
        if (objective.HasValue)
            _activeBoostObjective = objective.Value;

        if (Bot.ShouldExit || ShouldPreserveEquippedGear())
            return;

        if (string.IsNullOrEmpty(targetRace) && _activeBoostObjective == BoostObjective.Combat)
            targetRace = DetectCurrentCellMonsterRace();

        List<InventoryItem> swaps = ResolveBestStaticBoostSwaps(targetRace);
        if (swaps.Count == 0)
            return;

        CoreBots core = CoreBots.Instance;
        LeaveCombatRoomForEquipmentChange();
        if (!Army.EnsureOutOfCombatForEquip("boost gear"))
            return;

        int[] bankIds = swaps
            .Where(item => !Bot.Inventory!.Contains(item.ID))
            .Select(item => item.ID)
            .Distinct()
            .ToArray();
        if (bankIds.Length > 0)
            core.Unbank(bankIds);

        bool needEnhance = false;
        foreach (InventoryItem target in swaps)
        {
            if (Bot.ShouldExit)
                break;

            if (!Bot.Inventory!.Contains(target.ID))
            {
                core.Logger($"BoostGear: could not unbank '{target.Name}' ({target.ID}); skipping.");
                _unequippableBoostItemIds.Add(target.ID);
                continue;
            }

            if (!Bot.Inventory.IsEquipped(target.ID))
            {
                core.Logger($"BoostGear: equipping '{target.Name}' ({target.Category}, Meta='{target.Meta}').");
                core.Equip(target.ID);
                Bot.Wait.ForTrue(() => Bot.Inventory.IsEquipped(target.ID), 20);
            }

            if (!Bot.Inventory.IsEquipped(target.ID))
            {
                core.Logger($"BoostGear: '{target.Name}' ({target.ID}) failed to equip; marking skipped.");
                _unequippableBoostItemIds.Add(target.ID);
                continue;
            }

            if (target.Category != ItemCategory.Armor)
            {
                InventoryItem? equippedNow = Bot.Inventory.Items.FirstOrDefault(x => x != null && x.ID == target.ID);
                int cap = Math.Min(Bot.Player.Level, 100);
                if (
                    equippedNow != null
                    && (equippedNow.EnhancementLevel <= 0 || cap - equippedNow.EnhancementLevel >= 10)
                )
                    needEnhance = true;
            }
        }

        if (needEnhance && !Bot.ShouldExit)
        {
            string? currentClass = Bot.Player.CurrentClass?.Name;
            if (!string.IsNullOrWhiteSpace(currentClass))
                EnsureCombatEnhancementReady(currentClass, allowFullGearEnhance: true);
            if (!string.IsNullOrWhiteSpace(currentClass))
                Army.EnsureSkillRotationActive();
        }
    }

    private bool SyncBoostGearForArmy(string objectiveName)
    {
        return RunCooperativeObjective(
            objectiveName,
            () => ShouldPreserveEquippedGear() || !HasPendingBoostGearUpgrade(),
            () =>
            {
                if (ShouldPreserveEquippedGear())
                    return;

                EnsureBestStaticBoostGearEquipped();
            },
            (targetPlayerNumber, targetPlayerName) =>
            {
                Bot.Sleep(1000);
            },
            maxWorkAttempts: 2
        );
    }

    private bool IsAweGuardian()
    {
        try
        {
            return Bot.Flash.GetGameObject<int>("world.myAvatar.objData.intAQ") > 0;
        }
        catch
        {
            return false;
        }
    }
    #endregion Boost gear

    #region Class & inventory helpers
    private string ResolveClass(string[] pool)
    {
        // Prefer the highest-priority class in the pool that is already Rank 10 in Inventory,
        // falling back to the highest-priority owned class in Inventory.
        string? bestRank10 = pool.FirstOrDefault(className =>
            HasClassInInventory(className) && HasRank10Class(className)
        );
        if (!string.IsNullOrEmpty(bestRank10))
            return bestRank10;

        return pool.FirstOrDefault(HasClassInInventory) ?? "Generic";
    }

    private void RankIfNeeded(string? className, string label)
    {
        CoreBots core = CoreBots.Instance;
        if (string.IsNullOrEmpty(className) || CoreBots.IsGenericClass(className))
            return;

        if (!HasClassInInventory(className))
        {
            core.Logger($"WARNING: {label} class '{className}' not in inventory!");
            return;
        }

        if (HasRank10Class(className))
            return;

        core.Logger($"{label} resolved -> {className}");
        RankUpClassForArmy(className);
    }

    // SetClass(rankUpIfNeeded: true) ranks this account's Boss/Farm composition classes. Run as a
    // cooperative objective so finished accounts follow and help (Farm class) the ones still ranking;
    // called bare, they went straight to the next barrier and idled while the rest ranked alone.
    private bool RankCompositionForArmy(string objectiveName)
    {
        bool attempted = false;
        bool Settled(string className) =>
            CoreBots.IsGenericClass(className) || !HasClassInInventory(className) || HasRank10Class(className);
        bool CompositionRanked() =>
            Settled(ResolveClass(GetRoleBossPool())) && Settled(ResolveClass(GetRoleFarmPool()));

        if (
            !RunCooperativeObjective(
                objectiveName,
                // attempted: a class that cannot reach Rank 10 (e.g. member-only) must not loop forever.
                () => attempted || CompositionRanked(),
                () =>
                {
                    SetClass(rankUpIfNeeded: true);
                    attempted = !Bot.ShouldExit;
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    HelpRankUpClass(targetPlayerName);
                }
            )
        )
            return false;

        // Helpers end on their Farm class: put the Solo composition class back on.
        _syncedClassType = ClassType.None;
        SetClass();
        return !Bot.ShouldExit;
    }

    private bool HasClassInInventory(string? className) =>
        !string.IsNullOrWhiteSpace(className)
        && Bot.Inventory?.Items.Any(item =>
            item.Category == ItemCategory.Class
            && item.Name?.Trim().Equals(className.Trim(), StringComparison.OrdinalIgnoreCase) == true
        ) == true;

    // Classes are equipped by item ID. "Frost SpiritReaver" (and "Yami no Ronin") is also the name
    // of a cosmetic armor: CoreBots.Equip(name) picks the armor, IsEquipped(name) then answers true,
    // and EquipClass's `while (class != wanted) { JumpWait(); Equip(name); }` spun forever with no
    // log. P5 (room seat 0, DPS pool -> FSR) froze in STEP3A_PRAXIS_DS_TOKENS prep: no equip, no
    // join, a manual /join changed nothing, and the whole Army waited at READY (2026-11-29/30).
    private bool EquipClassById(string className)
    {
        InventoryItem? classItem = Bot.Inventory?.Items.FirstOrDefault(i =>
            i != null
            && i.Category == ItemCategory.Class
            && i.Name?.Trim().Equals(className.Trim(), StringComparison.OrdinalIgnoreCase) == true
        );
        if (classItem == null)
            return false;

        if (!Bot.Inventory!.IsEquipped(classItem.ID))
        {
            CoreBots.Instance.Equip(classItem.ID);
            Bot.Wait.ForTrue(() => Bot.Inventory.IsEquipped(classItem.ID), 20);
        }

        if (Bot.Inventory.IsEquipped(classItem.ID))
            return true;

        CoreBots.Instance.Logger($"Could not equip class '{className}' (ID {classItem.ID}); keeping '{Bot.Player.CurrentClass?.Name}'.");
        return false;
    }

    private bool HasClassInInventory(int itemId) =>
        itemId > 0
        && Bot.Inventory?.Items.Any(item =>
            item.Category == ItemCategory.Class && item.ID == itemId
        ) == true;

    private bool HasAnyClassInInventory(params string[] classNames) =>
        classNames.Any(HasClassInInventory);

    private bool HasAnyClassInInventory(params int[] itemIds) =>
        itemIds.Any(HasClassInInventory);

    private bool HasRank10Class(string className)
    {
        if (string.IsNullOrWhiteSpace(className))
            return false;

        InventoryItem? item = Bot.Inventory?.Items.FirstOrDefault(item =>
            item.Category == ItemCategory.Class
            && item.Name?.Trim().Equals(className.Trim(), StringComparison.OrdinalIgnoreCase) == true
        );

        return item != null && item.Quantity >= Rank10ClassPoints;
    }
    #endregion Class & inventory helpers

    #region Coordinated step engine
    private sealed class CoordinatedStoryStep
    {
        public CoordinatedStoryStep(
            int questId,
            string map,
            string helpMonster,
            Action<CoreBots> work,
            ClassType role = ClassType.Farm,
            bool isCombat = true,
            bool skipMapVerify = false,
            int unlockQuestId = 0
        )
        {
            QuestId = questId;
            Map = map;
            HelpMonster = helpMonster;
            Work = work;
            Role = role;
            IsCombat = isCombat;
            SkipMapVerify = skipMapVerify;
            UnlockQuestId = unlockQuestId > 0 ? unlockQuestId : questId;
        }

        public CoordinatedStoryStep(
            int questId,
            string map,
            string helpMonster,
            Action work,
            ClassType role = ClassType.Farm,
            bool isCombat = true,
            bool skipMapVerify = false,
            int unlockQuestId = 0
        )
            : this(questId, map, helpMonster, _ => work(), role, isCombat, skipMapVerify, unlockQuestId) { }

        public int QuestId { get; }
        // Quest whose unlock gates this step's work. Differs from QuestId when Work first
        // completes a prerequisite quest in the same slot (e.g. 327 before 323).
        public int UnlockQuestId { get; }
        public string Map { get; }
        public string HelpMonster { get; }
        public Action<CoreBots> Work { get; }
        public ClassType Role { get; }
        public bool IsCombat { get; }
        public bool SkipMapVerify { get; }
    }

    // Builders for official story chains rewritten as coordinated steps (same calls as the
    // official script, one quest per step). Hunts default to temp items, like CoreBots.HuntMonster.
    private static CoordinatedStoryStep StoryKill(int questId, string map, string monster, ClassType role = ClassType.Farm) =>
        new(questId, map, monster, () => Story.KillQuest(questId, map, monster), role);

    private static CoordinatedStoryStep StoryMapItem(int questId, string map, int mapItemId, int amount = 1) =>
        new(questId, map, "*", () => Story.MapItemQuest(questId, map, mapItemId, amount), isCombat: false);

    private static CoordinatedStoryStep StoryMapItems(int questId, string map, params int[] mapItemIds) =>
        new(questId, map, "*", () => Story.MapItemQuest(questId, map, mapItemIds), isCombat: false);

    // Map items with different quantities in one quest (the official calls MapItemQuest twice on the same quest).
    private static CoordinatedStoryStep StoryMapItemSet(int questId, string map, params (int Id, int Quant)[] mapItems) =>
        new(
            questId,
            map,
            "*",
            core =>
            {
                core.EnsureAccept(questId);
                foreach ((int id, int quant) in mapItems)
                    core.GetMapItem(id, quant, map);
                core.EnsureComplete(questId);
            },
            isCombat: false
        );

    // CoreBots.HuntMonsterQuest (every requirement from one monster), after optional map items. Uses the
    // map/monster overload on purpose: the tuple overload equips its own ClassType over the Army loadout.
    private static CoordinatedStoryStep StoryQuestHunt(
        int questId,
        string map,
        string monster,
        ClassType role = ClassType.Farm,
        params (int Id, int Quant)[] mapItems
    ) =>
        new(
            questId,
            map,
            monster,
            core =>
            {
                core.EnsureAccept(questId);
                foreach ((int id, int quant) in mapItems)
                    core.GetMapItem(id, quant, map);
                core.HuntMonsterQuest(questId, map, monster);
            },
            role
        );

    // Accept, optional map items, hunts in order, turn in.
    private static CoordinatedStoryStep StoryHunt(
        int questId,
        string map,
        ClassType role,
        (int Id, int Quant)[]? mapItems,
        params (string Monster, string Item, int Quant)[] hunts
    ) =>
        new(
            questId,
            map,
            hunts.Select(h => h.Monster).Distinct().Count() == 1 ? hunts[0].Monster : "*",
            core =>
            {
                core.EnsureAccept(questId);
                foreach ((int id, int quant) in mapItems ?? Array.Empty<(int, int)>())
                    core.GetMapItem(id, quant, map);
                foreach ((string monster, string item, int quant) in hunts)
                    core.HuntMonster(map, monster, item, quant);
                core.EnsureComplete(questId);
            },
            role
        );

    // Same as StoryHunt, but each hunt is a KillMonster in a fixed cell (all accounts jump there together).
    private static CoordinatedStoryStep StoryCellHunt(
        int questId,
        string map,
        ClassType role,
        params (string Cell, string Pad, string Monster, string Item, int Quant)[] hunts
    ) =>
        new(
            questId,
            map,
            hunts.Select(h => h.Monster).Distinct().Count() == 1 ? hunts[0].Monster : "*",
            core =>
            {
                core.EnsureAccept(questId);
                foreach ((string cell, string pad, string monster, string item, int quant) in hunts)
                    core.KillMonster(map, cell, pad, monster, item, quant);
                core.EnsureComplete(questId);
            },
            role
        );

    private Quest? TryLoadQuest(int questId)
    {
        CoreBots core = CoreBots.Instance;
        return core.InitializeWithRetries(() => core.EnsureLoad(questId));
    }

    private bool CanRunPeriodicQuest(int questId, bool requireAvailable = false)
    {
        if (TryLoadQuest(questId) == null)
            return false;

        if (Bot.Quests.IsDailyComplete(questId))
            return false;

        return !requireAvailable || Bot.Quests.IsAvailable(questId);
    }

    private int GetInventoryAndBankQuantity(int itemId) =>
        (Bot.Inventory?.Items ?? Enumerable.Empty<InventoryItem>())
            .Concat(Bot.Bank?.Items ?? Enumerable.Empty<InventoryItem>())
            .Where(item => item != null && item.ID == itemId)
            .Sum(item => item.Quantity);

    private void BankIfPresent(params string[] itemNames)
    {
        if (itemNames == null || itemNames.Length == 0 || Bot.Inventory?.Items == null)
            return;

        string[] owned = itemNames
            .Where(name =>
                !string.IsNullOrWhiteSpace(name)
                && Bot.Inventory.Items.Any(item =>
                    item?.Name != null
                    && string.Equals(item.Name.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase)
                )
            )
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (owned.Length == 0)
            return;

        LeaveCombatRoomForEquipmentChange();
        CoreBots.Instance.ToBank(owned);
    }

    private void BankQuestExtras(int questId, params string[] excludeNames)
    {
        string[] rewards = CoreBots.Instance.QuestRewards(questId);
        if (rewards == null || rewards.Length == 0)
            return;

        if (excludeNames != null && excludeNames.Length > 0)
        {
            rewards = rewards
                .Where(r => !excludeNames.Any(ex => string.Equals(r, ex, StringComparison.OrdinalIgnoreCase)))
                .ToArray();
        }

        BankIfPresent(rewards);
    }

    private void UnbankIfOwned(params string[] itemNames)
    {
        if (itemNames == null || itemNames.Length == 0 || Bot.Bank?.Items == null)
            return;

        string[] inBank = itemNames
            .Where(name =>
                !string.IsNullOrWhiteSpace(name)
                && Bot.Bank.Items.Any(item =>
                    item?.Name != null
                    && string.Equals(item.Name.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase)
                )
            )
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (inBank.Length > 0)
            CoreBots.Instance.Unbank(inBank);
    }

    private void WaitForDailyRewardPickup(int questId, string rewardName)
    {
        if (Bot.Quests.IsDailyComplete(questId))
            Bot.Wait.ForPickup(rewardName);
    }

    private bool JoinMapVerified(string map, string? cell = null, string? pad = null)
    {
        CoreBots core = CoreBots.Instance;
        if (string.IsNullOrEmpty(cell) && string.Equals(map, "xantown", StringComparison.OrdinalIgnoreCase))
        {
            cell = "r12";
            pad = "Left";
        }
        Army.EnsureMapAccessBypass(map);
        if (!string.IsNullOrEmpty(cell) && !string.IsNullOrEmpty(pad))
            core.Join(map, cell, pad);
        else
            core.Join(map);

        if (!string.Equals(Bot.Map?.Name, map, StringComparison.OrdinalIgnoreCase))
            return false;

        Army.EnsureMapAccessBypass(map);
        Army.RecordCurrentMapCap();
        return true;
    }

    // Only marks the step done when liveDoneCheck confirms it. A failed turn-in is retried
    // (optionally re-farming lost temp items first) and then fails loudly instead of
    // letting the next quest in the chain spin forever on a locked prerequisite.
    private bool RunCoordinatedTurnInStep(
        string objectiveName,
        Func<bool> initialSkipCheck,
        Func<bool> liveDoneCheck,
        Action work,
        Action? refarmBeforeRetry = null
    )
    {
        bool done = initialSkipCheck();
        bool softFail = IsOptionalObjective(objectiveName);
        int attempts = 0;
        return RunCooperativeObjective(
            objectiveName,
            () => done || liveDoneCheck(),
            () =>
            {
                if (done || liveDoneCheck())
                {
                    done = true;
                    return;
                }

                attempts++;
                LeaveCombatRoomForEquipmentChange();
                if (attempts > 1 && refarmBeforeRetry != null)
                {
                    CoreBots.Instance.Logger(
                        $"Turn-in '{objectiveName}': previous attempt failed (temp items lost?). Re-farming before retry {attempts}."
                    );
                    refarmBeforeRetry();
                    LeaveCombatRoomForEquipmentChange();
                }

                work();
                if (softFail || liveDoneCheck())
                {
                    done = true;
                    return;
                }

                CoreBots.Instance.Logger(
                    $"Turn-in '{objectiveName}': work finished but completion was NOT confirmed (attempt {attempts})."
                );
            },
            (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
            maxWorkAttempts: refarmBeforeRetry != null ? 3 : 2
        );
    }

    // Dailies, weeklies, LoO daily chain and cosmetic FarmerJoe extras may be skipped after
    // retries without breaking progression. Everything else must really complete.
    private static bool IsOptionalObjective(string objectiveName) =>
        objectiveName.Contains("_DAILY", StringComparison.OrdinalIgnoreCase)
        || objectiveName.Contains("_WEEKLY", StringComparison.OrdinalIgnoreCase)
        || objectiveName.Contains("WHEEL_OF_DOOM", StringComparison.OrdinalIgnoreCase)
        || objectiveName.Contains("_LOO_", StringComparison.OrdinalIgnoreCase)
        || objectiveName.Contains("DAGES_SCROLL", StringComparison.OrdinalIgnoreCase)
        || objectiveName.StartsWith("FARMERJOE_", StringComparison.OrdinalIgnoreCase);

    private static readonly HashSet<string> AggressiveSpawnMaps = new(StringComparer.OrdinalIgnoreCase)
    {
        "xantown",
        "xancave",
        "stalagbite",
        "gluttony",
        "oaklore",
        "shadowattack",
        "shadowrise",
        "bloodmoon",
        "wanders",
        "zephyrus",
        "junkyard",
        "finalbattle",
        "chaoslord",
        "finalshowdown",
    };

    private readonly HashSet<string> _detectedAggressiveSpawnMaps = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, int> _detectedMapCaps = new(StringComparer.OrdinalIgnoreCase);

    private bool ShouldSkipMapVerification(string? targetMap)
    {
        if (string.IsNullOrWhiteSpace(targetMap))
            return false;

        string normalized = targetMap.Trim().ToLowerInvariant();
        if (AggressiveSpawnMaps.Contains(normalized) || _detectedAggressiveSpawnMaps.Contains(normalized))
            return true;

        if (Army.IsMapUnsafeSpawn(normalized))
        {
            _detectedAggressiveSpawnMaps.Add(normalized);
            return true;
        }

        return false;
    }

    // playerOne decides the room split for an objective's map:
    //   1. cap already learned this run, or in the shared ArmyMapCaps file -> no join needed;
    //   2. otherwise (allowJoin) playerOne joins the map alone, reads intMaxPlayers and records it.
    //      Aggressive-spawn maps are probed too, but playerOne leaves them right after reading.
    // The leader publishes the result at the MAPCAP barrier, so every account uses the same split.
    private int ProbeMapSubgroupCapForArmy(string? targetMap, bool allowJoin = true)
    {
        if (string.IsNullOrWhiteSpace(targetMap))
            return 0;

        string normalized = targetMap.Trim().ToLowerInvariant();
        // A cached 0 ("unknown") is not final: a teammate may have learned the cap from a
        // "room is full" answer since (ArmyMapCaps.txt), so the file is checked again.
        bool cachedUnknown = _detectedMapCaps.TryGetValue(normalized, out int cachedCap) && cachedCap <= 0;
        if (cachedCap > 0)
            return cachedCap;

        int maxPlayers = Army.GetKnownMapMaxPlayers(normalized);
        if (maxPlayers <= 0 && cachedUnknown)
            return 0;

        if (maxPlayers <= 0)
        {
            if (!allowJoin)
            {
                CoreBots.Instance.Logger($"Room cap for '/{normalized}': unknown and map is not probed by join -> no split, one shared room.");
                return 0;
            }

            bool aggressive = ShouldSkipMapVerification(normalized);
            ApplyArmyRoomSettings();
            if (!JoinMapVerified(normalized))
            {
                CoreBots.Instance.Logger($"Room cap for '/{normalized}': probe join failed (current map '{Bot.Map?.Name ?? "?"}') -> no split, one shared room.");
                return 0;
            }

            maxPlayers = Army.DetectCurrentMapMaxPlayers(normalized);
            Army.RecordMapMaxPlayers(normalized, maxPlayers);

            if (aggressive || Bot.Player.InCombat || Bot.Monsters.CurrentMonsters.Any(m => m.Alive))
            {
                if (!aggressive)
                {
                    _detectedAggressiveSpawnMaps.Add(normalized);
                    Army.PublishMapUnsafeSpawn(normalized);
                }
                LeaveCombatRoomForEquipmentChange();
            }
        }

        // Raw map cap (0 = unknown). A cap >= Army size means "everyone fits in one room",
        // which must win over a caller's fallback split, so it is not collapsed to 0 any more.
        int cap = maxPlayers > 0 ? maxPlayers : 0;
        _detectedMapCaps[normalized] = cap;
        // Always log the result (once per map and run): a silent 0 / ">= Army" hid why rooms filled up.
        if (cap <= 0)
        {
            CoreBots.Instance.Logger(
                $"Room cap for '/{normalized}': unknown (current map '{Bot.Map?.Name ?? "?"}') -> no split, one shared room."
            );
        }
        else if (cap < Army.ArmyPlayerCount)
        {
            int groups = (Army.ArmyPlayerCount + cap - 1) / cap;
            CoreBots.Instance.Logger(
                $"Room cap for '/{normalized}': {cap} players/room (Army={Army.ArmyPlayerCount}) -> splitting into {groups} rooms."
            );
        }
        else
        {
            CoreBots.Instance.Logger(
                $"Room cap for '/{normalized}': {cap} players/room (Army={Army.ArmyPlayerCount}) -> one shared room."
            );
        }
        return cap;
    }

    // Back to the enclosing ApplySubgroupRoomSettings(...) block, or to the shared room.
    private void RestoreSubgroupRoomSettings(int previousSubgroupCap)
    {
        if (previousSubgroupCap > 0)
            ApplySubgroupRoomSettings(previousSubgroupCap);
        else
            ApplyArmyRoomSettings();
    }

    private void ApplyEffectiveSubgroupRoomSettings(string objectiveName, int fixedCap)
    {
        // Detected map cap first; the caller's fixed cap is only a fallback for unknown maps.
        int detected = Army.ReadMapSubgroupCap(objectiveName);
        int cap = detected > 0 ? detected : fixedCap;
        if (cap > 0)
            ApplySubgroupRoomSettings(cap);
        else if (_activeSubgroupMaxPlayers == 0)
            ApplyArmyRoomSettings();
    }

    private bool RunCoordinatedCombatStep(
        string objectiveName,
        Func<bool> initialSkipCheck,
        Func<bool> liveDoneCheck,
        string helpMonster,
        ClassType role,
        Action work,
        int softRetryLimit = 2,
        string? targetMap = null,
        Action? beforeHelp = null
    )
    {
        int attempts = 0;
        bool done = initialSkipCheck();
        // Any objective with a known map uses that map's real cap, also inside an
        // ApplySubgroupRoomSettings(...) block (the block's cap is only the fallback).
        int previousSubgroupCap = _activeSubgroupMaxPlayers;
        bool autoDetectCap = !string.IsNullOrWhiteSpace(targetMap);

        try
        {
            return RunCooperativeObjective(
                objectiveName,
                () => done || liveDoneCheck(),
                () =>
                {
                    if (done || liveDoneCheck())
                    {
                        done = true;
                        return;
                    }

                    if (autoDetectCap)
                        ApplyEffectiveSubgroupRoomSettings(objectiveName, 0);

                    attempts++;
                    PrepareCombatLoadoutForArmy(role, targetMap);
                    work();

                    if (liveDoneCheck())
                    {
                        done = true;
                        return;
                    }

                    if (softRetryLimit > 0 && attempts >= softRetryLimit)
                    {
                        if (IsOptionalObjective(objectiveName))
                        {
                            CoreBots.Instance.Logger(
                                $"Optional objective '{objectiveName}' could not finish after {attempts} attempts; skipping cleanly so the Army can continue."
                            );
                            done = true;
                        }
                        else
                        {
                            CoreBots.Instance.Logger(
                                $"Progression objective '{objectiveName}' still incomplete after {attempts} attempts; one last try before stopping the Army (not faking completion)."
                            );
                        }
                    }
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    if (autoDetectCap)
                        ApplyEffectiveSubgroupRoomSettings(objectiveName, 0);

                    beforeHelp?.Invoke();
                    Army.CoordinateFollowAndCombat(
                        targetPlayerName,
                        helpMonster,
                        compositionType: role,
                        targetMap: targetMap
                    );
                },
                maxWorkAttempts: softRetryLimit > 0 ? softRetryLimit + 1 : 0,
                prepareForCombat: () =>
                {
                    if (autoDetectCap)
                        ApplyEffectiveSubgroupRoomSettings(objectiveName, 0);
                    PrepareCombatLoadoutForArmy(role, targetMap);
                },
                resolveSubgroupCap: autoDetectCap ? () => ProbeMapSubgroupCapForArmy(targetMap) : null,
                targetMap: targetMap
            );
        }
        finally
        {
            if (autoDetectCap)
                RestoreSubgroupRoomSettings(previousSubgroupCap);
        }
    }

    private bool RunSubgroupCooperativeObjective(
        int subgroupCap,
        string objectiveName,
        Func<bool> isComplete,
        Action doWork,
        Action<int, string> help,
        int maxWorkAttempts = 0,
        Action? prepareForCombat = null,
        string? targetMap = null,
        bool probeMapByJoin = true,
        Func<bool>? workDoneProbe = null,
        Func<int?>? workProgressProbe = null,
        int helperSeatsPerRoom = 0
    )
    {
        // subgroupCap (or the enclosing block's cap) is only a fallback: with a targetMap the
        // real map cap is detected (learned caps are cached, so playerOne probes each map once).
        int previousSubgroupCap = _activeSubgroupMaxPlayers;
        int effectiveCap = previousSubgroupCap > 0 ? 0 : subgroupCap;
        int fallbackCap = effectiveCap > 0 ? effectiveCap : previousSubgroupCap;
        bool autoDetectCap = !string.IsNullOrWhiteSpace(targetMap);
        if (effectiveCap > 0)
            ApplySubgroupRoomSettings(effectiveCap);

        try
        {
            return RunCooperativeObjective(
                objectiveName,
                isComplete,
                () =>
                {
                    if (effectiveCap > 0 || autoDetectCap)
                        ApplyEffectiveSubgroupRoomSettings(objectiveName, fallbackCap);
                    doWork();
                },
                (targetPlayerNumber, targetPlayerName) =>
                {
                    if (effectiveCap > 0 || autoDetectCap)
                        ApplyEffectiveSubgroupRoomSettings(objectiveName, fallbackCap);
                    help(targetPlayerNumber, targetPlayerName);
                },
                maxWorkAttempts: maxWorkAttempts,
                maxPlayersPerSubgroup: effectiveCap,
                prepareForCombat: prepareForCombat == null
                    ? null
                    : () =>
                    {
                        if (effectiveCap > 0 || autoDetectCap)
                            ApplyEffectiveSubgroupRoomSettings(objectiveName, fallbackCap);
                        prepareForCombat();
                    },
                resolveSubgroupCap: autoDetectCap ? () => ProbeMapSubgroupCapForArmy(targetMap, probeMapByJoin) : null,
                targetMap: targetMap,
                workDoneProbe: workDoneProbe,
                workProgressProbe: workProgressProbe,
                helperSeatsPerRoom: helperSeatsPerRoom
            );
        }
        finally
        {
            if (effectiveCap > 0 || autoDetectCap)
                RestoreSubgroupRoomSettings(previousSubgroupCap);
        }
    }

    private bool RunCoordinatedHuntStep(
        string objectiveName,
        int questId,
        string map,
        string monster,
        string itemName,
        int quant = 1,
        bool isTemp = false,
        ClassType role = ClassType.Solo,
        string? cell = null,
        string? pad = null,
        bool acceptQuest = true,
        bool checkBankAlso = true,
        int softRetryLimit = 2,
        Action<CoreBots>? beforeHunt = null,
        Func<bool>? isEnabled = null
    )
    {
        CoreBots core = CoreBots.Instance;

        bool IsStepDisabled() => isEnabled != null && !isEnabled();

        bool HasTargetItem() =>
            isTemp
                ? Bot.TempInv.Contains(itemName, quant)
                : core.CheckInventory(itemName, quant, toInv: !checkBankAlso);

        return RunCoordinatedCombatStep(
            objectiveName,
            () => IsStepDisabled() || HasTargetItem(),
            () => IsStepDisabled() || HasTargetItem(),
            monster,
            role,
            () =>
            {
                if (IsStepDisabled())
                    return;

                beforeHunt?.Invoke(core);
                if (!isTemp)
                    core.AddDrop(itemName);
                if (acceptQuest && questId > 0)
                    core.EnsureAccept(questId);

                if (string.IsNullOrEmpty(cell) && ShouldSkipMapVerification(map))
                {
                    Army.EnsureMapAccessBypass(map);
                }
                else if (!JoinMapVerified(map, cell, pad))
                {
                    core.Logger($"Map '/{map}' is currently unavailable for '{objectiveName}'.");
                    return;
                }

                Army.EnsureSkillRotationActive();
                if (!string.IsNullOrEmpty(cell) && !string.IsNullOrEmpty(pad))
                    core.KillMonster(map, cell, pad, monster, itemName, quant, isTemp);
                else
                    core.HuntMonster(map, monster, itemName, quant, isTemp);
            },
            softRetryLimit: softRetryLimit,
            targetMap: map
        );
    }

    // isCompletedBefore reads the client slot, which map bypasses raise client-side
    // (e.g. /timespace fakes 2518 as done). A "done" answer is double-checked against the
    // real slot value recorded by CoreArmyFJ; "not done" is always true (bypasses only raise).
    private bool IsStoryQuestDone(int questId)
    {
        if (!CoreBots.Instance.isCompletedBefore(questId, log: false))
            return false;

        return Army.IsQuestDoneByRealSlot(questId) ?? true;
    }

    private bool RunCoordinatedStoryChain(
        string objectivePrefix,
        CoordinatedStoryStep[] steps,
        Func<bool>? isEnabled = null,
        params string[] dropsToKeep
    )
    {
        CoreBots core = CoreBots.Instance;
        bool IsDisabled() => isEnabled != null && !isEnabled();

        if (!IsDisabled())
        {
            int[] questIdsToPreload = steps
                .SelectMany(s => new[] { s.QuestId, s.UnlockQuestId })
                .Where(id => id > 0)
                .Distinct()
                .ToArray();
            if (questIdsToPreload.Length > 0)
                core.EnsureLoad(questIdsToPreload);

            if (dropsToKeep != null && dropsToKeep.Length > 0)
                core.AddDrop(dropsToKeep);
        }

        // Whole-chain skip: when every account already finished every step (typical on a restart),
        // pay one AllPlayersSatisfy (2 barriers) instead of one objective per step.
        if (
            Army.AllPlayersSatisfy(
                $"{objectivePrefix}_CHAIN_DONE",
                () => IsDisabled() || steps.All(s => IsStoryQuestDone(s.QuestId))
            )
        )
            return !Bot.ShouldExit;

        foreach (CoordinatedStoryStep step in steps)
        {
            if (Bot.ShouldExit)
                return false;

            string objName = $"{objectivePrefix}_{step.QuestId}";
            if (!step.IsCombat)
            {
                // Non-combat steps (map items, buys, chain turn-ins) are solo by nature: give every
                // account its own private room and skip the map-cap probe. The probe made the leader
                // park inside the target map, which blocked the shared room on small story maps
                // (e.g. /chaoscrypt for quest 6217: everyone else got "Failed to join" forever).
                if (
                    !RunSubgroupCooperativeObjective(
                        1,
                        objName,
                        () => IsDisabled() || IsStoryQuestDone(step.QuestId),
                        () =>
                        {
                            if (IsDisabled() || IsStoryQuestDone(step.QuestId))
                                return;

                            Army.RestoreRealQuestSlots();

                            if (!IsStoryStepUnlocked(step.UnlockQuestId, objName))
                                return;

                            LeaveCombatRoomForEquipmentChange();
                            step.Work(core);
                        },
                        (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                        maxWorkAttempts: 3
                    )
                )
                    return false;

                continue;
            }

            if (
                !RunSubgroupCooperativeObjective(
                    0,
                    objName,
                    () => IsDisabled() || IsStoryQuestDone(step.QuestId),
                    () =>
                    {
                        if (IsDisabled() || IsStoryQuestDone(step.QuestId))
                            return;

                        Army.RestoreRealQuestSlots();

                        if (!IsStoryStepUnlocked(step.UnlockQuestId, objName))
                            return;

                        SetClass(step.Role);
                        if (!step.SkipMapVerify && !ShouldSkipMapVerification(step.Map) && !string.IsNullOrEmpty(step.Map))
                            core.Join(step.Map);
                        step.Work(core);
                    },
                    (targetPlayerNumber, targetPlayerName) =>
                        Army.CoordinateFollowAndCombat(
                            targetPlayerName,
                            step.HelpMonster,
                            compositionType: step.Role,
                            targetMap: step.Map
                        ),
                    maxWorkAttempts: 5,
                    prepareForCombat: () => PrepareCombatLoadoutForArmy(step.Role, step.SkipMapVerify ? null : step.Map),
                    // Always plan the room split from the step map (static per step, so every account
                    // takes the same MAPCAP barrier). SkipMapVerify maps are never joined for a probe:
                    // they only use a cap already learned in ArmyMapCaps.
                    targetMap: string.IsNullOrWhiteSpace(step.Map) || step.Map == "*" ? null : step.Map,
                    probeMapByJoin: !step.SkipMapVerify,
                    // Story quest done / quest items held: lets the StallGuard catch a farm loop that
                    // keeps killing (XP/gold) without the quest ever advancing (7611, 2026-11-30).
                    workDoneProbe: () => IsStoryQuestDone(step.QuestId),
                    workProgressProbe: () => Army.ReadQuestItemProgress(step.QuestId)
                )
            )
                return false;
        }

        return !Bot.ShouldExit;
    }

    // CoreStory.QuestProgression spins forever (relogging every 5 tries) when a quest is locked.
    // Detect the locked prerequisite up front, log exactly what is missing and let the
    // objective fail cleanly instead.
    private bool IsStoryStepUnlocked(int questId, string objectiveName)
    {
        if (questId <= 0 || Bot.Quests.IsUnlocked(questId))
            return true;

        // Slot values can lag right after the previous turn-in.
        Bot.Sleep(1500);
        if (Bot.Quests.IsUnlocked(questId))
            return true;

        try
        {
            Quest? quest = CoreBots.Instance.EnsureLoad(questId);
            if (quest == null)
                return true;

            int current = quest.Slot > 0
                ? Bot.Flash.CallGameFunction<int>("world.getQuestValue", quest.Slot)
                : 0;
            Quest? previous = Bot.Quests.Tree?
                .Where(q => q.Slot == quest.Slot && q.Value < quest.Value)
                .OrderByDescending(q => q.Value)
                .FirstOrDefault();
            string previousText = previous != null
                ? $" Missing prerequisite: [{previous.ID}] \"{previous.Name}\"."
                : string.Empty;

            CoreBots.Instance.Logger(
                $"Story step '{objectiveName}': quest [{questId}] \"{quest.Name}\" is LOCKED "
                    + $"(slot {quest.Slot} = {current}, needs {quest.Value - 1}).{previousText} Skipping work so the objective fails cleanly."
            );
        }
        catch
        {
            CoreBots.Instance.Logger($"Story step '{objectiveName}': quest [{questId}] is locked.");
        }

        return false;
    }
    #endregion Coordinated step engine

    #region Approved Dailies, Weeklies & Future NSoD Daily
    private bool RunBracket30ApprovedDailiesAndWeeklies()
    {
        CoreBots core = CoreBots.Instance;

        // 1b-1. Weekly: Read the Design Notes! [1213] (+150 Loremaster Rep)
        bool skipDesignNotes = !IsDesignNotesEligible();
        if (
            !RunCoordinatedTurnInStep(
                "BRACKET30_DESIGN_NOTES_WEEKLY",
                () => skipDesignNotes,
                IsDesignNotesDone,
                DoDesignNotesWeekly
            )
        )
            return false;

        // 1b-2. Weekly: Wheel of Doom [3076 F2P / 3075 Mem]
        bool skipWheel = !IsWheelOfDoomEligible();
        if (
            !RunCoordinatedTurnInStep(
                "BRACKET30_WHEEL_OF_DOOM",
                () => skipWheel,
                IsWheelOfDoomDone,
                DoWheelOfDoom
            )
        )
            return false;

        // 1b-3. Daily: Odd's 'n' Ends [6187] (Crypto Token, cap 300)
        bool oddsAvailable = IsOddsNEndsEligible();
        if (
            !RunCoordinatedCombatStep(
                "BRACKET30_ODDS_N_ENDS_DAILY",
                () => !oddsAvailable,
                IsOddsNEndsDone,
                "Sneevil",
                ClassType.Farm,
                DoOddsNEndsDaily,
                targetMap: "boxes"
            )
        )
            return false;

        return !Bot.ShouldExit;
    }

    // ---------------------------------------------------------------------------------------
    // Light dailies/weeklies. Eligibility = the minimum the quest itself needs (unlocked,
    // prerequisite done, required item owned, cap not reached, not done this period).
    // Shared by the parallel startup pass and the grouped bracket progression.
    // ---------------------------------------------------------------------------------------

    private bool IsDesignNotesEligible() =>
        Farm.FactionRank("Loremaster") < 10 && CanRunPeriodicQuest(1213);

    private bool IsDesignNotesDone() =>
        Bot.Quests.IsDailyComplete(1213) || Farm.FactionRank("Loremaster") >= 10;

    private void DoDesignNotesWeekly()
    {
        CoreBots.Instance.Logger("Weekly: Read the Design Notes! [1213]");
        CoreBots.Instance.ChainComplete(1213);
    }

    private bool HasGearForWheelSpin() => CoreBots.Instance.CheckInventory("Gear of Doom", 3, toInv: false);

    private bool IsWheelOfDoomEligible() =>
        (HasGearForWheelSpin() && CanRunPeriodicQuest(3076))
        || (CoreBots.Instance.IsMember && CanRunPeriodicQuest(3075));

    private bool IsWheelOfDoomDone() =>
        (!HasGearForWheelSpin() || Bot.Quests.IsDailyComplete(3076))
        && (!CoreBots.Instance.IsMember || Bot.Quests.IsDailyComplete(3075));

    private void DoWheelOfDoom()
    {
        CoreBots core = CoreBots.Instance;
        core.Logger("Weekly: Wheel of Doom [3076/3075]");
        UnbankIfOwned("Gear of Doom");
        core.AddDrop("Treasure Potion");
        Daily.WheelofDoom(log: true);
        BankIfPresent("Gear of Doom", "Treasure Potion");
    }

    private bool IsOddsNEndsEligible() =>
        !CoreBots.Instance.CheckInventory("Crypto Token", 300, toInv: false) && CanRunPeriodicQuest(6187);

    private bool IsOddsNEndsDone() =>
        Bot.Quests.IsDailyComplete(6187) || CoreBots.Instance.CheckInventory("Crypto Token", 300, toInv: false);

    private void DoOddsNEndsDaily()
    {
        CoreBots core = CoreBots.Instance;
        core.Logger("Daily: Odd's 'n' Ends [6187] (/boxes Sneevil -> Crypto Token)");
        UnbankIfOwned("Crypto Token");
        core.AddDrop("Crypto Token");
        core.EnsureAccept(6187);
        core.KillMonster("boxes", "Closet", "Center", "Sneevil", "Metal Ore", 1, isTemp: true);
        LeaveCombatRoomForEquipmentChange();
        core.EnsureComplete(6187);
        WaitForDailyRewardPickup(6187, "Crypto Token");
        BankIfPresent("Crypto Token");
    }

    // Lv 30 is not a quest lock here: it is the minimum to solo 50 Gorillaphants safely.
    // Lower accounts simply skip it until a later startup finds them at Lv 30+.
    private bool IsEldersBloodEligible() =>
        Bot.Player.Level >= 30
        && !CoreBots.Instance.CheckInventory("Elders' Blood", 20, toInv: false)
        && CanRunPeriodicQuest(802);

    private bool IsEldersBloodDone() =>
        Bot.Quests.IsDailyComplete(802) || CoreBots.Instance.CheckInventory("Elders' Blood", 20, toInv: false);

    private void DoEldersBloodDaily()
    {
        UnbankIfOwned("Elders' Blood");
        SetClass(ClassType.Farm);
        Daily.EldersBlood();
    }

    private bool RunEldersBloodDaily(string objectivePrefix = "BRACKET30")
    {
        CoreBots core = CoreBots.Instance;
        bool eldersBloodAvailable = IsEldersBloodEligible();

        return RunCooperativeObjective(
            $"{objectivePrefix}_ELDERS_BLOOD",
            () =>
                !eldersBloodAvailable
                || Bot.Quests.IsDailyComplete(802)
                || core.CheckInventory("Elders' Blood", 20, toInv: false),
            () =>
            {
                if (
                    eldersBloodAvailable
                    && !Bot.Quests.IsDailyComplete(802)
                    && !core.CheckInventory("Elders' Blood", 20, toInv: false)
                )
                {
                    DoEldersBloodDaily();
                }
            },
            (targetPlayerNumber, targetPlayerName) =>
            {
                Army.CoordinateFollowAndCombat(
                    targetPlayerName,
                    "Gorillaphant",
                    compositionType: ClassType.Farm
                );
            },
            maxWorkAttempts: 2
        );
    }

    private bool IsMineCraftingEligible(out string metalName, out int metalId)
    {
        (metalName, metalId) = PickMineCraftingMetal(CoreBots.Instance);
        return CoreBots.Instance.isCompletedBefore(2084, log: false)
            && metalId > 0
            && CanRunPeriodicQuest(2091);
    }

    private void DoMineCraftingDaily(string metalName, int metalId)
    {
        CoreBots core = CoreBots.Instance;
        core.Logger($"Daily: Mine Crafting [2091] -> Target Metal: {metalName} (+2,000 DoomWood Rep)");
        UnbankIfOwned("Axe of the Prospector");
        core.AddDrop("Axe of the Prospector", metalName);
        core.EnsureAccept(2091);
        if (!core.CheckInventory("Axe of the Prospector"))
            core.HuntMonster("stalagbite", "Balboa", "Axe of the Prospector", 1, isTemp: false);
        core.HuntMonster("stalagbite", "Balboa", "Raw Ore", 30, isTemp: true);
        LeaveCombatRoomForEquipmentChange();
        core.EnsureComplete(2091, metalId);
        WaitForDailyRewardPickup(2091, metalName);
        BankIfPresent(metalName, "Axe of the Prospector");
    }

    private bool HasShadowScytheGeneral() => CoreBots.Instance.CheckInventory("ShadowScythe General", toInv: false);

    // 3828/3827 require Lv 50 in the quest data itself.
    private bool IsShadowScytheF2PReady() =>
        Bot.Player.Level >= 50 && !HasShadowScytheGeneral() && CanRunPeriodicQuest(3828);

    private bool IsShadowScytheMemReady() =>
        Bot.Player.Level >= 50 && !HasShadowScytheGeneral() && CoreBots.Instance.IsMember && CanRunPeriodicQuest(3827);

    private bool CanBuyShadowScytheGeneralNow() =>
        !HasShadowScytheGeneral() && CoreBots.Instance.CheckInventory("Shadow Shield", 100, toInv: false);

    private bool IsShadowScytheDone() =>
        HasShadowScytheGeneral()
        || (
            Bot.Quests.IsDailyComplete(3828)
            && (!CoreBots.Instance.IsMember || Bot.Quests.IsDailyComplete(3827))
            && !CoreBots.Instance.CheckInventory("Shadow Shield", 100, toInv: false)
        );

    private void DoShadowScytheDaily(bool f2pReady, bool memReady)
    {
        CoreBots core = CoreBots.Instance;
        core.Logger("Daily: ShadowScythe General [3828/3827]");
        UnbankIfOwned("Shadow Shield");
        core.AddDrop("Shadow Shield");

        if (f2pReady && !Bot.Quests.IsDailyComplete(3828))
        {
            core.EnsureAccept(3828);
            core.HuntMonster("lightguardwar", "Citadel Crusader", "Broken Blade", 1, isTemp: true);
            LeaveCombatRoomForEquipmentChange();
            core.EnsureComplete(3828);
            WaitForDailyRewardPickup(3828, "Shadow Shield");
        }

        if (memReady && !Bot.Quests.IsDailyComplete(3827))
        {
            core.EnsureAccept(3827);
            core.HuntMonster("lightguardwar", "Citadel Crusader", "Broken Blade", 1, isTemp: true);
            LeaveCombatRoomForEquipmentChange();
            core.EnsureComplete(3827);
            WaitForDailyRewardPickup(3827, "Shadow Shield");
        }

        if (!HasShadowScytheGeneral() && core.CheckInventory("Shadow Shield", 100))
        {
            LeaveCombatRoomForEquipmentChange();
            core.BuyItem("shadowfall", 1644, "ShadowScythe General");
            Bot.Wait.ForItemBuy();
        }

        BankIfPresent("Shadow Shield");
    }

    // Startup pass: no per-daily barriers, no helpers, no loadout sync. Each account works in its
    // own private room (subgroup cap 1) so 7 accounts never fight over room caps or mobs, then the
    // whole Army meets at one barrier. Heavy/boss dailies are NOT here; they stay grouped.
    private bool RunStartupLightDailiesParallel()
    {
        CoreBots core = CoreBots.Instance;
        if (!Army.SyncArmy("STARTUP_LIGHT_DAILIES_START"))
            return false;

        List<string> report = new();
        bool loadoutReady = false;
        void PrepSoloLoadout()
        {
            if (loadoutReady)
                return;
            PrepareCombatLoadoutForArmy(ClassType.Farm);
            loadoutReady = true;
        }

        void RunLight(string label, Func<bool> eligible, Action work, Func<bool> done, bool combat)
        {
            if (Bot.ShouldExit)
                return;

            bool isEligible;
            try
            {
                isEligible = eligible();
            }
            catch
            {
                isEligible = false;
            }

            if (!isEligible)
                return;

            try
            {
                LeaveCombatRoomForEquipmentChange();
                if (combat)
                    PrepSoloLoadout();
                work();
            }
            catch (Exception ex) when (!Bot.ShouldExit)
            {
                core.Logger($"Startup daily '{label}' failed ({ex.Message}); skipping it.");
            }
            finally
            {
                LeaveCombatRoomForEquipmentChange();
            }

            bool ok;
            try
            {
                ok = done();
            }
            catch
            {
                ok = false;
            }
            report.Add(ok ? label : $"{label} (not confirmed)");
        }

        ApplySubgroupRoomSettings(1);
        try
        {
            RunLight("Design Notes", IsDesignNotesEligible, DoDesignNotesWeekly, IsDesignNotesDone, combat: false);
            RunLight("Wheel of Doom", IsWheelOfDoomEligible, DoWheelOfDoom, IsWheelOfDoomDone, combat: false);
            RunLight("Odd's 'n' Ends", IsOddsNEndsEligible, DoOddsNEndsDaily, IsOddsNEndsDone, combat: true);
            RunLight("Elders' Blood", IsEldersBloodEligible, DoEldersBloodDaily, IsEldersBloodDone, combat: true);

            string metalName = string.Empty;
            int metalId = 0;
            RunLight(
                "Mine Crafting",
                () => IsMineCraftingEligible(out metalName, out metalId),
                () => DoMineCraftingDaily(metalName, metalId),
                () => Bot.Quests.IsDailyComplete(2091),
                combat: true
            );

            bool ssgF2P = false;
            bool ssgMem = false;
            RunLight(
                "ShadowScythe",
                () =>
                {
                    ssgF2P = IsShadowScytheF2PReady();
                    ssgMem = IsShadowScytheMemReady();
                    return ssgF2P || ssgMem || CanBuyShadowScytheGeneralNow();
                },
                () => DoShadowScytheDaily(ssgF2P, ssgMem),
                IsShadowScytheDone,
                combat: true
            );
        }
        finally
        {
            ApplyArmyRoomSettings();
        }

        if (Bot.ShouldExit)
            return false;

        core.Logger(
            report.Count == 0
                ? "Startup dailies: none available for this account (requirements not met or already done)."
                : $"Startup dailies on this account: {string.Join(", ", report)}."
        );

        return Army.SyncArmy("STARTUP_LIGHT_DAILIES_DONE");
    }

    private bool EnsureLoyalFollowerUnlocked(string objectivePrefix)
    {
        CoreBots core = CoreBots.Instance;
        TryLoadQuest(2084);

        bool IsUnlocked() => core.isCompletedBefore(2084, log: false);

        // Step 1: Ensure 16,000+ Gold before /doomwood Shop 276 so helpers assist if Gold farming runs
        bool IsGoldReadyForSetup() =>
            IsUnlocked()
            || core.isCompletedBefore(2067, log: false)
            || core.CheckInventory("Bonegrinder Medal")
            || Bot.Player.Gold >= 16000;

        if (
            !RunCooperativeObjective(
                $"{objectivePrefix}_LOYAL_FOLLOWER_GOLD",
                IsGoldReadyForSetup,
                () =>
                {
                    if (IsGoldReadyForSetup())
                        return;

                    SetClass(ClassType.Farm);
                    Farm.Gold(20000);
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(
                        targetPlayerName,
                        compositionType: ClassType.Farm
                    )
            )
        )
            return false;

        // Step 2: 2066 (Handle) & 2067 (Bonegrinder Medal, 15,000 Gold) in /doomwood Shop 276
        if (
            !RunCooperativeObjective(
                $"{objectivePrefix}_LOYAL_FOLLOWER_SETUP",
                () => IsUnlocked() || (core.isCompletedBefore(2066, log: false) && core.isCompletedBefore(2067, log: false)),
                () =>
                {
                    if (IsUnlocked() || (core.isCompletedBefore(2066, log: false) && core.isCompletedBefore(2067, log: false)))
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    Story.BuyQuest(2066, "doomwood", 276, "Blinding Light of Destiny Handle");
                    Story.BuyQuest(2067, "doomwood", 276, "Bonegrinder Medal");
                },
                (targetPlayerNumber, targetPlayerName) => Bot.Sleep(1000),
                maxWorkAttempts: 3
            )
        )
            return false;

        // Step 2: 2082, 2083 & 100 Spirit Orbs in /battleunderb (Skeleton Warrior)
        bool AreSpiritOrbsReady() =>
            IsUnlocked()
            || (
                core.isCompletedBefore(2082, log: false)
                && core.isCompletedBefore(2083, log: false)
                && core.CheckInventory("Spirit Orb", 100, toInv: false)
            );

        if (
            !RunCooperativeObjective(
                $"{objectivePrefix}_LOYAL_FOLLOWER_SPIRIT_ORBS",
                AreSpiritOrbsReady,
                () =>
                {
                    if (AreSpiritOrbsReady())
                        return;

                    core.Logger("Unlocking Mine Crafting: 2082, 2083 & 100 Spirit Orbs in /battleunderb");
                    UnbankIfOwned("Spirit Orb", "Undead Essence", "Bone Dust");
                    core.AddDrop("Spirit Orb", "Undead Energy", "Undead Essence", "Bone Dust");
                    SetClass(ClassType.Farm);

                    if (!core.isCompletedBefore(2082, log: false))
                    {
                        core.EnsureAccept(2082);
                        core.HuntMonster("battleunderb", "Skeleton Warrior", "Undead Essence", 25, isTemp: false);
                        core.EnsureComplete(2082);
                    }

                    if (!core.isCompletedBefore(2083, log: false))
                    {
                        core.EnsureAccept(2083);
                        core.HuntMonster("battleunderb", "Skeleton Warrior", "Bone Dust", 40, isTemp: false);
                        core.EnsureComplete(2083);
                    }

                    if (!core.CheckInventory("Spirit Orb", 100))
                    {
                        try
                        {
                            core.RegisterQuests(2082, 2083);
                            while (!Bot.ShouldExit && !core.CheckInventory("Spirit Orb", 100))
                                core.KillMonster("battleunderb", "Enter", "Spawn", "Skeleton Warrior", log: false);
                        }
                        finally
                        {
                            core.CancelRegisteredQuests();
                        }
                    }
                },
                (targetPlayerNumber, targetPlayerName) =>
                    Army.CoordinateFollowAndCombat(
                        targetPlayerName,
                        "Skeleton Warrior",
                        compositionType: ClassType.Farm
                    )
            )
        )
            return false;

        // Step 3: 2084 ("A Loyal Follower" — Ephemerite in /timevoid)
        return RunCooperativeObjective(
            $"{objectivePrefix}_LOYAL_FOLLOWER_COMPLETE",
            IsUnlocked,
            () =>
            {
                if (IsUnlocked())
                    return;

                SetClass(ClassType.Solo);
                core.EnsureAccept(2084);
                core.HuntMonster("timevoid", "Ephemerite", "Celestial Compass");
                LeaveCombatRoomForEquipmentChange();
                core.EnsureComplete(2084);
                BankIfPresent("Spirit Orb", "Loyal Spirit Orb", "Undead Energy", "Bone Dust", "Undead Essence");
            },
            (targetPlayerNumber, targetPlayerName) =>
                Army.CoordinateFollowAndCombat(targetPlayerName, "Ephemerite")
        );
    }

    private (string Name, int ItemId) PickMineCraftingMetal(CoreBots core)
    {
        (string Name, int ItemId, int TargetQuant)[] priority =
        {
            ("Barium", (int)MineCraftingMetalsEnum.Barium, 1),
            ("Copper", (int)MineCraftingMetalsEnum.Copper, 1),
            ("Silver", (int)MineCraftingMetalsEnum.Silver, 1),
            ("Barium", (int)MineCraftingMetalsEnum.Barium, 4),
            ("Aluminum", (int)MineCraftingMetalsEnum.Aluminum, 1),
            ("Gold", (int)MineCraftingMetalsEnum.Gold, 1),
            ("Iron", (int)MineCraftingMetalsEnum.Iron, 1),
            ("Platinum", (int)MineCraftingMetalsEnum.Platinum, 1),
        };

        foreach ((string name, int itemId, int targetQuant) in priority)
        {
            if (!core.CheckInventory(itemId, targetQuant, toInv: false))
                return (name, itemId);
        }

        if (Farm.FactionRank("DoomWood") < 10)
        {
            return priority
                .DistinctBy(m => m.ItemId)
                .Select(m => (m.Name, m.ItemId, Owned: GetInventoryAndBankQuantity(m.ItemId)))
                .Where(m => m.Owned < 999)
                .OrderBy(m => m.Owned)
                .Select(m => (m.Name, m.ItemId))
                .FirstOrDefault();
        }

        return (string.Empty, 0);
    }

    private bool RunBracket50ApprovedDailies()
    {
        CoreBots core = CoreBots.Instance;

        // 8a. Unlock "A Loyal Follower" [2084] (prereq for Mine Crafting, Bright Knight Seals & Embrace Your Chaos)
        if (!EnsureLoyalFollowerUnlocked("BRACKET50"))
            return false;

        // 8b. Daily: Mine Crafting [2091] (Metals for BLoD/NSoD + 2,000 DoomWood Rep)
        bool mineCraftingAvailable = IsMineCraftingEligible(out string targetMetalName, out int targetMetalId);

        if (
            !RunCoordinatedCombatStep(
                "BRACKET50_MINE_CRAFTING_DAILY",
                () => !mineCraftingAvailable,
                () => Bot.Quests.IsDailyComplete(2091),
                "Balboa",
                ClassType.Farm,
                () => DoMineCraftingDaily(targetMetalName, targetMetalId),
                targetMap: "stalagbite"
            )
        )
            return false;

        // 8c. Daily: ShadowScythe General [3828 F2P / 3827 Mem] (Lvl 50+, fixed F2P handling)
        bool ssgF2PReady = IsShadowScytheF2PReady();
        bool ssgMemReady = IsShadowScytheMemReady();
        bool canBuySSGNow = CanBuyShadowScytheGeneralNow();

        if (
            !RunCoordinatedCombatStep(
                "BRACKET50_SHADOWSCYTHE_DAILY",
                () => HasShadowScytheGeneral() || (!ssgF2PReady && !ssgMemReady && !canBuySSGNow),
                IsShadowScytheDone,
                "Citadel Crusader",
                ClassType.Farm,
                () => DoShadowScytheDaily(ssgF2PReady, ssgMemReady)
            )
        )
            return false;

        return !Bot.ShouldExit;
    }

    private bool RunBracket55ApprovedDailies()
    {
        CoreBots core = CoreBots.Instance;

        if (!EnsureLoyalFollowerUnlocked("BRACKET55"))
            return false;

        bool HasBrightKnight() => core.CheckInventory("Bright Knight", toInv: false);
        bool unlocked = core.isCompletedBefore(2084, log: false);

        // 5a. Daily: Seal of Light [3826] (ULTRA Alteon)
        bool sealLightReady =
            unlocked
            && !HasBrightKnight()
            && !core.CheckInventory("Seal of Light", 50, toInv: false)
            && CanRunPeriodicQuest(3826);

        if (
            !RunCoordinatedCombatStep(
                "BRACKET55_SEAL_OF_LIGHT_DAILY",
                () => !sealLightReady,
                () => Bot.Quests.IsDailyComplete(3826) || HasBrightKnight(),
                "ULTRA Alteon",
                ClassType.Solo,
                () =>
                {
                    core.Logger("Daily: Seal of Light [3826] (/alteonbattle ULTRA Alteon)");
                    UnbankIfOwned("Seal of Light");
                    core.AddDrop("Seal of Light");
                    core.EnsureAccept(3826);
                    core.HuntMonster("alteonbattle", "ULTRA Alteon", "Alteon Defeated", 1, isTemp: true);
                    LeaveCombatRoomForEquipmentChange();
                    core.EnsureComplete(3826);
                    WaitForDailyRewardPickup(3826, "Seal of Light");
                },
                targetMap: "alteonbattle"
            )
        )
            return false;

        // 5b. Daily: Seal of Darkness [3825] (ULTRA Sepulchure)
        bool sealDarknessReady =
            unlocked
            && !HasBrightKnight()
            && !core.CheckInventory("Seal of Darkness", 50, toInv: false)
            && CanRunPeriodicQuest(3825);

        if (
            !RunCoordinatedCombatStep(
                "BRACKET55_SEAL_OF_DARKNESS_DAILY",
                () => !sealDarknessReady,
                () => Bot.Quests.IsDailyComplete(3825) || HasBrightKnight(),
                "ULTRA Sepulchure",
                ClassType.Solo,
                () =>
                {
                    core.Logger("Daily: Seal of Darkness [3825] (/sepulchurebattle ULTRA Sepulchure)");
                    UnbankIfOwned("Seal of Darkness");
                    core.AddDrop("Seal of Darkness");
                    core.EnsureAccept(3825);
                    core.HuntMonster("sepulchurebattle", "ULTRA Sepulchure", "Sepulchure Defeated", 1, isTemp: true);
                    LeaveCombatRoomForEquipmentChange();
                    core.EnsureComplete(3825);
                    WaitForDailyRewardPickup(3825, "Seal of Darkness");
                },
                targetMap: "sepulchurebattle"
            )
        )
            return false;

        // 5c. Turn in Seals for Bright Knight if 50+50 seals & 1,000,000 Gold are available, else bank Seals
        bool CanBuyBrightKnightNow() =>
            !HasBrightKnight()
            && core.CheckInventory("Seal of Light", 50, toInv: false)
            && core.CheckInventory("Seal of Darkness", 50, toInv: false)
            && Bot.Player.Gold >= 1000000;

        bool hasLooseSealsInInv =
            Bot.Inventory?.Items.Any(i =>
                i?.Name != null
                && (
                    string.Equals(i.Name.Trim(), "Seal of Light", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(i.Name.Trim(), "Seal of Darkness", StringComparison.OrdinalIgnoreCase)
                )
            ) == true;

        bool buyHandled = !CanBuyBrightKnightNow() && !hasLooseSealsInInv;
        if (
            !RunCoordinatedTurnInStep(
                "BRACKET55_BRIGHT_KNIGHT_CLEANUP",
                () => buyHandled,
                () => buyHandled,
                () =>
                {
                    if (CanBuyBrightKnightNow())
                    {
                        UnbankIfOwned("Seal of Light", "Seal of Darkness");
                        core.BuyItem("alteonbattle", 574, "Bright Knight");
                        Bot.Wait.ForItemBuy();
                    }

                    BankIfPresent("Bright Knight", "Seal of Light", "Seal of Darkness");
                    buyHandled = true;
                }
            )
        )
            return false;

        return !Bot.ShouldExit;
    }

    private bool RunBracket65ApprovedDailies()
    {
        CoreBots core = CoreBots.Instance;

        if (!EnsureLoyalFollowerUnlocked("BRACKET65"))
            return false;

        // 3a. Daily: Embrace Your Chaos [3596] (/mountdoomskull b1 -> +5,000 Chaos Rep + Dage's Scroll Fragment)
        // Every account must enter the objective (it was gated by a per-account condition, which put
        // accounts on different barriers and aborted the Army). Readiness is checked inside, per account.
        if (!RunDagesScrollFragmentDaily())
            return false;

        // 3b. Daily: Lord of Order Progression Chain [7156-7165] (Level 50+, Player 4 Endgame Support Class)
        return RunLordOfOrderProgression();
    }

    private int GetNextAvailableLoOQuest(CoreBots core)
    {
        for (int questId = 7156; questId <= 7165; questId++)
        {
            if (core.isCompletedBefore(questId))
                continue;

            // The chain unlocks one quest per day: if the previous one was turned in today (AFJ,
            // 0DoAllDailies or manually), this one is not available yet. Farming its items would
            // only waste time since the turn-in step already refuses an unavailable quest.
            if (!CanRunPeriodicQuest(questId, requireAvailable: true))
            {
                core.Logger($"Daily: Lord of Order [{questId}/7165] not available yet today (previous part already turned in), skipping.");
                return 0;
            }

            return questId;
        }
        return 0;
    }

    private bool RunLoODay1Stories(
        CoreBots core,
        Func<bool> activeCondition,
        string objectivePrefix = "BRACKET65"
    )
    {
        if (
            !RunCoordinatedStoryChain(
                // Murry's Quests (/citadel 144-149, 181, 182; slot 15 = 1..8), same as the official
                // CitadelRuins.MurrysQuests. 182 needs slot 15 = 7, so starting at 182 locks fresh
                // accounts out (whole Army failed the Day 1 objective 5 times, 2026-12-04).
                $"{objectivePrefix}_LOO_CITADEL",
                new[]
                {
                    new CoordinatedStoryStep(144, "citadel", "Inquisitor Guard", c => Story.KillQuest(144, "Citadel", "Inquisitor Guard")),
                    new CoordinatedStoryStep(145, "citadel", "Crusader", c => Story.KillQuest(145, "Citadel", "Crusader")),
                    new CoordinatedStoryStep(146, "citadel", "Inquisitor Captain", c => Story.KillQuest(146, "Citadel", "Inquisitor Captain")),
                    new CoordinatedStoryStep(147, "citadel", "Burning Witch", c => Story.KillQuest(147, "Citadel", "Burning Witch")),
                    new CoordinatedStoryStep(148, "citadel", "Inquisitor Guard", c => Story.KillQuest(148, "Citadel", "Inquisitor Guard")),
                    new CoordinatedStoryStep(149, "citadel", "Inquisitor Guard", c => Story.KillQuest(149, "Citadel", "Inquisitor Guard", false)),
                    new CoordinatedStoryStep(181, "citadel", "Belrot The Fiend", c => Story.KillQuest(181, "Citadel", "Belrot The Fiend"), ClassType.Solo),
                    new CoordinatedStoryStep(
                        182,
                        "citadel",
                        "Grand Inquisitor",
                        c =>
                        {
                            c.EnsureAccept(182);
                            c.HuntMonster("Citadel", "Grand Inquisitor", "Ring of Evil Intent");
                            c.EnsureComplete(182);
                        },
                        ClassType.Solo
                    ),
                },
                activeCondition
            )
        )
            return false;

        // Polish's Quests (/citadelruins 6172-6182)
        if (
            !RunCoordinatedStoryChain(
                $"{objectivePrefix}_LOO_CITADELRUINS",
                new[]
                {
                    new CoordinatedStoryStep(
                        6172,
                        "citadelruins",
                        "Mana Sprites",
                        c =>
                        {
                            c.EnsureAccept(6172);
                            c.GetMapItem(5592, 1, "citadelruins");
                            c.HuntMonster("citadelruins", "Mana Sprites", "Siphoned Mana", 8);
                            c.EnsureComplete(6172);
                        }
                    ),
                    new CoordinatedStoryStep(6173, "citadelruins", "*", c => Story.MapItemQuest(6173, "citadelruins", 5602), isCombat: false),
                    new CoordinatedStoryStep(
                        6174,
                        "citadelruins",
                        "Inquisitor Hobo",
                        c =>
                        {
                            c.EnsureAccept(6174);
                            c.HuntMonster("citadelruins", "Inquisitor Hobo", "Inquisitor Hobos Defeated", 8);
                            c.HuntMonster("citadelruins", "Inquisitor Hobo", "Inquisitors' Manifesto", 5);
                            c.EnsureComplete(6174);
                        }
                    ),
                    new CoordinatedStoryStep(
                        6175,
                        "citadelruins",
                        "Inquisitor Hobo",
                        c =>
                        {
                            c.EnsureAccept(6175);
                            c.GetMapItem(5593, 5, "citadelruins");
                            c.HuntMonster("citadelruins", "Inquisitor Hobo", "Clue Found", 1);
                            c.EnsureComplete(6175);
                            c.Sleep(2500);
                        }
                    ),
                    new CoordinatedStoryStep(
                        6176,
                        "citadelruins",
                        "Inquisitor Heavy",
                        c =>
                        {
                            c.EnsureAccept(6176);
                            c.HuntMonster("citadelruins", "Inquisitor Heavy", "Heavies Beat Down", 2);
                            c.HuntMonster("citadelruins", "Inquisitor Heavy", "Citadel Key");
                            Story.MapItemQuest(6176, "citadelruins", 5603);
                        }
                    ),
                    new CoordinatedStoryStep(
                        6177,
                        "citadelruins",
                        "Inquisitor Hobo",
                        c =>
                        {
                            c.EnsureAccept(6177);
                            c.GetMapItems(new[] { (5594, 1), (5595, 1), (5596, 1) }, "citadelruins");
                            c.HuntMonster("citadelruins", "Inquisitor Hobo", "Inquisitors Defeated", 6);
                            c.EnsureComplete(6177);
                        }
                    ),
                    new CoordinatedStoryStep(
                        6178,
                        "citadelruins",
                        "Mana Sprites",
                        c =>
                        {
                            c.EnsureAccept(6178);
                            c.GetMapItem(5597, 1, "citadelruins");
                            c.HuntMonster("citadelruins", "Mana Sprites", "Siphoned Mana", 8);
                            c.EnsureComplete(6178);
                        }
                    ),
                    new CoordinatedStoryStep(6179, "citadelruins", "*", c => Story.MapItemQuest(6179, "citadelruins", 5598), isCombat: false),
                    new CoordinatedStoryStep(
                        6180,
                        "citadelruins",
                        "Inquisitor Hobo",
                        c =>
                        {
                            c.EnsureAccept(6180);
                            c.GetMapItems(new[] { (5599, 1), (5600, 1), (5601, 1) }, "citadelruins");
                            c.HuntMonster("citadelruins", "Inquisitor Hobo", "Missing Parts", 6);
                            c.EnsureComplete(6180);
                        }
                    ),
                    new CoordinatedStoryStep(6181, "citadelruins", "Grand Inquisitor Murry", c => Story.KillQuest(6181, "citadelruins", "Grand Inquisitor Murry"), ClassType.Solo),
                    new CoordinatedStoryStep(6182, "citadelruins", "Enn'tröpy", c => Story.KillQuest(6182, "citadelruins", "Enn'tröpy"), ClassType.Solo),
                },
                activeCondition,
                "Mage's Gratitude"
            )
        )
            return false;

        // Ravenscar Storyline (/ravenscar 2901-2907)
        return RunCoordinatedStoryChain(
            $"{objectivePrefix}_LOO_RAVENSCAR",
            new[]
            {
                new CoordinatedStoryStep(2901, "ravenscar", "*", c => Story.MapItemQuest(2901, "ravenscar", 1767), isCombat: false),
                new CoordinatedStoryStep(
                    2902,
                    "ravenscar",
                    "Restless Undead",
                    c =>
                    {
                        c.EnsureAccept(2902);
                        c.HuntMonster("ravenscar", "Restless Undead", "Crumpled Book Page", 1);
                        c.HuntMonster("ravenscar", "Restless Undead", "Undead Slain", 6);
                        c.EnsureComplete(2902);
                    }
                ),
                new CoordinatedStoryStep(2903, "ravenscar", "*", c => Story.MapItemQuest(2903, "ravenscar", 1768), isCombat: false),
                new CoordinatedStoryStep(2904, "ravenscar", "Restless Undead", c => Story.KillQuest(2904, "ravenscar", "Restless Undead")),
                new CoordinatedStoryStep(2905, "ravenscar", "Undead Soldier", c => Story.KillQuest(2905, "ravenscar", "Undead Soldier")),
                new CoordinatedStoryStep(2906, "ravenscar", "Shadowman", c => Story.KillQuest(2906, "ravenscar", "Shadowman"), ClassType.Solo),
                new CoordinatedStoryStep(2907, "ravenscar", "*", c => Story.MapItemQuest(2907, "ravenscar", 1769), isCombat: false),
            },
            activeCondition
        );
    }

    private bool RunLoODay5DFOStories(
        Func<bool> activeCondition,
        string objectivePrefix = "BRACKET65"
    )
    {
        return RunCoordinatedStoryChain(
            $"{objectivePrefix}_LOO_DFO",
            new[]
            {
                new CoordinatedStoryStep(6294, "firewar", "Fire Dragon", c => Story.KillQuest(6294, "firewar", "Fire Dragon")),
                new CoordinatedStoryStep(6295, "firewar", "Fire Dragon", c => Story.KillQuest(6295, "firewar", "Fire Dragon")),
                new CoordinatedStoryStep(
                    6296,
                    "firewar",
                    "Inferno Dragon",
                    c =>
                    {
                        c.EnsureAccept(6296);
                        c.KillMonster("firewar", "r8", "Right", "Inferno Dragon", "Pyritium Shards", 5);
                        c.EnsureComplete(6296);
                    }
                ),
                new CoordinatedStoryStep(
                    6297,
                    "firewar",
                    "Inferno Dragon",
                    c =>
                    {
                        c.EnsureAccept(6297);
                        c.KillMonster("firewar", "r8", "Right", "Inferno Dragon", "Perfect Pyritium");
                        c.EnsureComplete(6297);
                    }
                ),
                new CoordinatedStoryStep(6298, "firewar", "Uriax", c => Story.KillQuest(6298, "firewar", "Uriax"), ClassType.Solo),
                new CoordinatedStoryStep(
                    6299,
                    "firewar",
                    "*",
                    c =>
                    {
                        c.EnsureAccept(6299);
                        c.Join("firewar", "r10", "Left");
                        if (Bot.Player.Cell != "r10")
                            c.Jump("r10", "Left");
                        while (!Bot.ShouldExit && !Bot.TempInv.Contains(43572))
                        {
                            Bot.Combat.Attack("*");
                            Bot.Sleep(500);
                        }
                        c.EnsureComplete(6299);
                        c.JumpWait();
                    },
                    ClassType.Solo
                ),
                new CoordinatedStoryStep(
                    6301,
                    "northmountain",
                    "Ice Elemental",
                    c =>
                    {
                        c.EnsureAccept(6301);
                        c.HuntMonster("northmountain", "Ice Elemental", "Monsters Defeated", 8);
                        c.GetMapItem(5812, 1, "northmountain");
                        c.EnsureComplete(6301);
                    }
                ),
                new CoordinatedStoryStep(6302, "northmountain", "Ice Elemental", c => Story.KillQuest(6302, "northmountain", "Ice Elemental")),
                new CoordinatedStoryStep(6303, "northmountain", "Ursice Savage", c => Story.KillQuest(6303, "northmountain", "Ursice Savage")),
                new CoordinatedStoryStep(6304, "northmountain", "Ice Spitter", c => Story.KillQuest(6304, "northmountain", "Ice Spitter")),
                new CoordinatedStoryStep(6305, "northmountain", "Ice Elemental", c => Story.KillQuest(6305, "northmountain", "Ice Elemental")),
                new CoordinatedStoryStep(
                    6306,
                    "northmountain",
                    "*",
                    c =>
                    {
                        Story.MapItemQuest(6306, "northmountain", 5813, 4);
                        Story.MapItemQuest(6306, "northmountain", 5814);
                    },
                    isCombat: false
                ),
                new CoordinatedStoryStep(6307, "northmountain", "Izotz", c => Story.KillQuest(6307, "northmountain", "Izotz"), ClassType.Solo),
                new CoordinatedStoryStep(6308, "charredplains", "Fire Dragon", c => Story.KillQuest(6308, "charredplains", "Fire Dragon")),
                new CoordinatedStoryStep(6309, "charredplains", "*", c => Story.MapItemQuest(6309, "charredplains", 5815), isCombat: false),
                new CoordinatedStoryStep(6310, "charredplains", "Akriloth", c => Story.KillQuest(6310, "charredplains", "Akriloth"), ClassType.Solo),
                new CoordinatedStoryStep(6311, "northmountain", "Izotz", c => Story.KillQuest(6311, "northmountain", "Izotz"), ClassType.Solo),
                new CoordinatedStoryStep(6312, "drakonnan", "*", c => Story.MapItemQuest(6312, "drakonnan", 5827, 5), isCombat: false),
                new CoordinatedStoryStep(6313, "drakonnan", "Fire Dragon", c => Story.KillQuest(6313, "drakonnan", "Fire Dragon")),
                new CoordinatedStoryStep(6314, "drakonnan", "Living Lava", c => Story.KillQuest(6314, "drakonnan", "Living Lava")),
                new CoordinatedStoryStep(6315, "drakonnan", "Fire Dragon", c => Story.KillQuest(6315, "drakonnan", "Fire Dragon")),
                new CoordinatedStoryStep(6316, "northmountain", "Ice Elemental", c => Story.KillQuest(6316, "northmountain", "Ice Elemental")),
                new CoordinatedStoryStep(6317, "northmountain", "*", c => Story.MapItemQuest(6317, "northmountain", 5826, 6), isCombat: false),
                new CoordinatedStoryStep(6318, "drakonnan", "Fire Elemental", c => Story.KillQuest(6318, "drakonnan", "Fire Elemental")),
                new CoordinatedStoryStep(6319, "drakonnan", "Living Fire", c => Story.KillQuest(6319, "drakonnan", "Living Fire")),
            },
            activeCondition,
            "Ice Katana"
        );
    }

    private bool CompleteLoODayIfReady(
        CoreBots core,
        int questId,
        int nextLoOQuest,
        string[] requiredItems,
        int chooseItemId = -1,
        string objectivePrefix = "BRACKET65"
    )
    {
        bool completeAttempted = false;
        return RunCoordinatedTurnInStep(
            $"{objectivePrefix}_LOO_{questId}_COMPLETE",
            () => completeAttempted || nextLoOQuest != questId || core.isCompletedBefore(questId, log: false) || !Bot.Quests.IsAvailable(questId),
            () => completeAttempted || nextLoOQuest != questId || core.isCompletedBefore(questId, log: false),
            () =>
            {
                completeAttempted = true;
                UnbankIfOwned(requiredItems);
                if (!requiredItems.All(item => core.CheckInventory(item)))
                {
                    core.Logger($"LoO [{questId}] missing one or more required items; will retry on a future daily run.");
                    return;
                }

                LeaveCombatRoomForEquipmentChange();
                core.EnsureAccept(questId);
                core.AddDrop(core.QuestRewards(questId));
                if (chooseItemId > 0)
                {
                    Bot.Drops.Add(chooseItemId);
                    core.EnsureComplete(questId, chooseItemId);
                    Bot.Wait.ForPickup(chooseItemId);
                    BankQuestExtras(questId, "Lord of Order");
                }
                else
                {
                    core.EnsureComplete(questId);
                    BankQuestExtras(questId);
                }
            }
        );
    }

    private bool RunLoOQuestMultiHunt(
        CoreBots core,
        int questId,
        int nextLoOQuest,
        (string Map, string Monster, string Item, int Quant, ClassType Role, string? Cell, string? Pad, Action<CoreBots>? BeforeHunt)[] targets,
        int softRetryLimit = 2,
        string objectivePrefix = "BRACKET65"
    )
    {
        bool IsActiveOnThisQuest() => nextLoOQuest == questId && !core.isCompletedBefore(questId, log: false);

        for (int i = 0; i < targets.Length; i++)
        {
            var t = targets[i];
            if (
                !RunCoordinatedHuntStep(
                    $"{objectivePrefix}_LOO_{questId}_STEP_{i + 1}",
                    questId,
                    t.Map,
                    t.Monster,
                    t.Item,
                    t.Quant,
                    isTemp: false,
                    role: t.Role,
                    cell: t.Cell,
                    pad: t.Pad,
                    acceptQuest: true,
                    checkBankAlso: true,
                    softRetryLimit: softRetryLimit,
                    beforeHunt: t.BeforeHunt,
                    isEnabled: IsActiveOnThisQuest
                )
            )
            {
                return false;
            }
        }

        return CompleteLoODayIfReady(
            core,
            questId,
            nextLoOQuest,
            targets.Select(t => t.Item).ToArray(),
            objectivePrefix: objectivePrefix
        );
    }

    // LoO is one quest per day, but it is called at startup and again in Bracket 65 / 3A / 3B / 3C / 4A.
    // Each full pass costs up to ~22 barriers even when nothing is due, so after a pass every later
    // call on the same AQW day is skipped with a single army-wide check.
    private string _loOCheckedDayKey = string.Empty;

    private static string GetAqwDayKey()
    {
        DateTime serverNow;
        try
        {
            serverNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"));
        }
        catch
        {
            serverNow = DateTime.UtcNow.AddHours(-5);
        }
        return serverNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
    }

    private bool RunLordOfOrderProgression(string objectivePrefix = "BRACKET65")
    {
        string dayKey = GetAqwDayKey();
        if (
            _loOCheckedDayKey.Length > 0
            && Army.AllPlayersSatisfy($"{objectivePrefix}_LOO_SAME_DAY", () => _loOCheckedDayKey == dayKey)
        )
            return !Bot.ShouldExit;

        if (!RunLordOfOrderProgressionPass(objectivePrefix))
            return false;

        _loOCheckedDayKey = dayKey;
        return !Bot.ShouldExit;
    }

    private bool RunLordOfOrderProgressionPass(string objectivePrefix)
    {
        CoreBots core = CoreBots.Instance;
        bool HasLoOClass() => HasClassInInventory(50741) || HasClassInInventory("Lord of Order");

        bool eligible = Bot.Player.Level >= 50 && !HasLoOClass();
        int nextQuestId = eligible ? GetNextAvailableLoOQuest(core) : 0;
        if (nextQuestId > 0)
            core.Logger($"Daily: Lord of Order [{nextQuestId}/7165] active for this account.");

        if (
            Army.AllPlayersSatisfy(
                $"{objectivePrefix}_LOO_ALL_DONE",
                () => nextQuestId == 0 && (!HasLoOClass() || HasRank10Class("Lord of Order"))
            )
        )
            return true;

        // Always keep barriers aligned across all accounts, skipping work instantly when nextQuestId != day.
        // Day 1 [7156]: Heart of Servitude
        if (!RunLordOfOrderDay1(nextQuestId, core, objectivePrefix))
            return false;

        // Day 2 [7157]: Spirit of Justice
        if (!RunLordOfOrderDay2(objectivePrefix, nextQuestId, core))
            return false;

        // Day 3 [7158]: Purification of Chaos
        if (!RunLordOfOrderDay3(objectivePrefix, nextQuestId, core))
            return false;

        // Day 4 [7159]: Steadfast Will
        if (!RunLordOfOrderDay4(objectivePrefix, nextQuestId, core))
            return false;

        // Day 5 [7160]: Strike of Order
        if (!RunLordOfOrderDay5(objectivePrefix, nextQuestId, core))
            return false;

        // Day 6 [7161]: Harmony
        if (!RunLordOfOrderDay6(objectivePrefix, nextQuestId, core))
            return false;

        // Day 7 [7162]: Ordinance
        if (!RunLordOfOrderDay7(objectivePrefix, nextQuestId, core))
            return false;

        // Day 8 [7163]: Axiom
        if (!RunLordOfOrderDay8(objectivePrefix, nextQuestId, core))
            return false;

        // Day 9 [7164]: Blessing of Order
        if (!RunLordOfOrderDay9(objectivePrefix, nextQuestId, core))
            return false;

        // Day 10 [7165]: The Final Challenge -> Unlock Lord of Order + Rank 10 for Player 4
        if (!RunLordOfOrderDay10(objectivePrefix, nextQuestId, core))
            return false;

        return RunCooperativeObjective(
            $"{objectivePrefix}_LOO_RANK_10",
            () => !HasLoOClass() || HasRank10Class("Lord of Order"),
            () =>
            {
                if (!HasLoOClass())
                    return;

                if (!HasRank10Class("Lord of Order"))
                    RankUpClassForArmy("Lord of Order");

                SetClass();
            },
            (targetPlayerNumber, targetPlayerName) =>
                HelpRankUpClass(targetPlayerName)
        );
    }

    private bool RunLordOfOrderDay1(int nextQuestId, CoreBots core, string objectivePrefix)
    {
        if (nextQuestId == 7156)
            core.AddDrop(core.QuestRewards(7156));

        if (
            !Army.AllPlayersSatisfy($"{objectivePrefix}_LOO_DAY_7156_SKIP", () => nextQuestId != 7156)
            && (
                !RunCoordinatedCombatStep(
                $"{objectivePrefix}_LOO_7156_GOLD",
                () => nextQuestId != 7156 || core.CheckInventory("Dreadrock Donation Receipt", 1, toInv: false) || Bot.Player.Gold >= 1000000,
                () => nextQuestId != 7156 || core.CheckInventory("Dreadrock Donation Receipt", 1, toInv: false) || Bot.Player.Gold >= 1000000,
                "*",
                ClassType.Farm,
                () =>
                {
                    if (Bot.Player.Gold < 1000000)
                    {
                        Farm.Gold(1000000);
                        _syncedClassType = ClassType.None;
                        SetClass();
                    }
                }
            )
            || !RunCoordinatedTurnInStep(
                $"{objectivePrefix}_LOO_7156_SHOPS",
                () => nextQuestId != 7156 || core.CheckInventory("Dreadrock Donation Receipt", 1, toInv: false),
                () => nextQuestId != 7156 || core.CheckInventory("Dreadrock Donation Receipt", 1, toInv: false),
                () =>
                {
                    if (!core.CheckInventory("Dreadrock Donation Receipt", 1, toInv: false) && Bot.Player.Gold >= 1000000)
                        core.BuyItem("dreadrock", 1221, "Dreadrock Donation Receipt");
                }
            )
            || !RunLoODay1Stories(core, () => nextQuestId == 7156, objectivePrefix)
            || !RunCoordinatedCombatStep(
                $"{objectivePrefix}_LOO_7156_MAGES_GRATITUDE",
                () => nextQuestId != 7156 || core.CheckInventory("Mage's Gratitude", 1, toInv: false),
                () => nextQuestId != 7156 || core.CheckInventory("Mage's Gratitude", 1, toInv: false),
                "Enn'tröpy",
                ClassType.Solo,
                () =>
                {
                    UnbankIfOwned("Mage's Gratitude");
                    if (!core.CheckInventory("Mage's Gratitude"))
                    {
                        core.AddDrop("Mage's Gratitude");
                        core.EnsureAccept(6182);
                        core.HuntMonster("citadelruins", "Enn'tröpy", "Enn'tröpy Defeated", isTemp: true);
                        LeaveCombatRoomForEquipmentChange();
                        core.EnsureComplete(6182);
                        Bot.Wait.ForPickup("Mage's Gratitude");
                    }
                },
                targetMap: "citadelruins"
            )
            || !RunCoordinatedTurnInStep(
                $"{objectivePrefix}_LOO_7156_RAVENSCAR_TRUTH",
                () => nextQuestId != 7156 || core.CheckInventory("Ravenscar's Truth", 1, toInv: false),
                () => nextQuestId != 7156 || core.CheckInventory("Ravenscar's Truth", 1, toInv: false),
                () =>
                {
                    UnbankIfOwned("Ravenscar's Truth");
                    if (!core.CheckInventory("Ravenscar's Truth"))
                        core.BuyItem("ravenscar", 614, "Ravenscar's Truth");
                }
            )
            || !RunCoordinatedHuntStep(
                $"{objectivePrefix}_LOO_7156_WATCHTOWER",
                7156,
                "watchtower",
                "Chaorrupted Knight",
                "Pristine Blades of Order",
                1,
                role: ClassType.Solo,
                acceptQuest: true,
                isEnabled: () => nextQuestId == 7156
            )
            || !RunCoordinatedHuntStep(
                $"{objectivePrefix}_LOO_7156_DEADMOOR",
                7156,
                "deadmoor",
                "Banshee Mallora",
                "Deadmoor Spirits Helped",
                1,
                role: ClassType.Solo,
                acceptQuest: true,
                isEnabled: () => nextQuestId == 7156
            )
            || !CompleteLoODayIfReady(
                core,
                7156,
                nextQuestId,
                new[]
                {
                    "Pristine Blades of Order",
                    "Dreadrock Donation Receipt",
                    "Deadmoor Spirits Helped",
                    "Mage's Gratitude",
                    "Ravenscar's Truth",
                },
                objectivePrefix: objectivePrefix
            )
            )
        )
            return false;

        return true;
    }

    private bool RunLordOfOrderDay2(string objectivePrefix, int nextQuestId, CoreBots core)
    {
        if (
            !Army.AllPlayersSatisfy($"{objectivePrefix}_LOO_DAY_7157_SKIP", () => nextQuestId != 7157)
            && !RunLoOQuestMultiHunt(
                core,
                7157,
                nextQuestId,
                new (string, string, string, int, ClassType, string?, string?, Action<CoreBots>?)[]
                {
                    ("dwarfprison", "Warden Elfis", "Warden Elfis Detained", 1, ClassType.Solo, null, null, null),
                    ("prison", "Piggy Drake", "Piggy Drake Punished", 1, ClassType.Solo, null, null, null),
                    ("mysteriousdungeon", "Mysterious Stranger", "Mysterious Stranger Foiled", 1, ClassType.Solo, null, null, null),
                    ("dreammaster", "Calico Cobby", "Calico Cobby Crushed", 1, ClassType.Solo, null, null, null),
                },
                objectivePrefix: objectivePrefix
            )
        )
            return false;

        return true;
    }

    private bool RunLordOfOrderDay3(string objectivePrefix, int nextQuestId, CoreBots core)
    {
        if (
            !Army.AllPlayersSatisfy($"{objectivePrefix}_LOO_DAY_7158_SKIP", () => nextQuestId != 7158)
            && (
                !RunCoordinatedCombatStep(
                $"{objectivePrefix}_LOO_7158_GOLD",
                () => nextQuestId != 7158 || core.CheckInventory("Chaoroot", 15, toInv: false) || Bot.Player.Gold >= 500000,
                () => nextQuestId != 7158 || core.CheckInventory("Chaoroot", 15, toInv: false) || Bot.Player.Gold >= 500000,
                "*",
                ClassType.Farm,
                () =>
                {
                    if (Bot.Player.Gold < 500000)
                    {
                        Farm.Gold(500000);
                        _syncedClassType = ClassType.None;
                        SetClass();
                    }
                }
            )
            || !RunCoordinatedTurnInStep(
                $"{objectivePrefix}_LOO_7158_CHAOROOT",
                () => nextQuestId != 7158 || core.CheckInventory("Chaoroot", 15, toInv: false),
                () => nextQuestId != 7158 || core.CheckInventory("Chaoroot", 15, toInv: false),
                () =>
                {
                    UnbankIfOwned("Chaoroot");
                    if (!core.CheckInventory("Chaoroot", 15) && Bot.Player.Gold >= 500000)
                        Adv.BuyItem("tercessuinotlim", 1951, "Chaoroot", 15);
                }
            )
            || !RunLoOQuestMultiHunt(
                core,
                7158,
                nextQuestId,
                new (string, string, string, int, ClassType, string?, string?, Action<CoreBots>?)[]
                {
                    ("chaosboss", "Ultra Chaos Warlord", "Chaotic War Essence", 15, ClassType.Solo, null, null, null),
                    ("shadowgates", "Chaorruption", "Chaorrupting Particles", 15, ClassType.Solo, null, null, null),
                    ("stormtemple", "Chaos Lord Lionfang", "Purified Raindrop", 45, ClassType.Solo, null, null, _ => Bot.Quests.UpdateQuest(2814)),
                },
                objectivePrefix: objectivePrefix
            )
            )
        )
            return false;

        return true;
    }

    private bool RunLordOfOrderDay4(string objectivePrefix, int nextQuestId, CoreBots core)
    {
        if (
            !Army.AllPlayersSatisfy($"{objectivePrefix}_LOO_DAY_7159_SKIP", () => nextQuestId != 7159)
            && !RunLoOQuestMultiHunt(
                core,
                7159,
                nextQuestId,
                new (string, string, string, int, ClassType, string?, string?, Action<CoreBots>?)[]
                {
                    ("gaiazor", "Gaiazor", "Gaiazor's Cornerstone", 1, ClassType.Solo, null, null, null),
                    ("treetitanbattle", "Dakka the Dire Dragon", "Dakka's Crystal", 1, ClassType.Solo, null, null, _ => { Bot.Quests.UpdateQuest(4361); Bot.Sleep(1500); }),
                    ("andre", "Giant Necklace", "Andre's Necklace Fragment", 1, ClassType.Solo, null, null, null),
                    ("desolich", "Desolich", "Desolich's Skull", 1, ClassType.Solo, null, null, _ => LeaveCombatRoomForEquipmentChange()),
                },
                objectivePrefix: objectivePrefix
            )
        )
            return false;

        return true;
    }

    private bool RunLordOfOrderDay5(string objectivePrefix, int nextQuestId, CoreBots core)
    {
        if (
            !Army.AllPlayersSatisfy($"{objectivePrefix}_LOO_DAY_7160_SKIP", () => nextQuestId != 7160)
            && (
                !RunCoordinatedCombatStep(
                $"{objectivePrefix}_LOO_7160_KITSUNE",
                () => nextQuestId != 7160 || core.CheckInventory("Hanzamune Dragon Koi Blade", 1, toInv: false),
                () => nextQuestId != 7160 || core.CheckInventory("Hanzamune Dragon Koi Blade", 1, toInv: false),
                "*",
                ClassType.Solo,
                () =>
                {
                    core.AddDrop("Hanzamune Dragon Koi Blade");
                    core.EnsureAccept(7160);
                    if (!Army.TryJoinWorkMap("kitsune"))
                        return;
                    core.KillKitsune("Hanzamune Dragon Koi Blade");
                },
                targetMap: "kitsune"
            )
            || !RunCoordinatedHuntStep($"{objectivePrefix}_LOO_7160_LEDGERMAYNE", 7160, "ledgermayne", "Ledgermayne", "The Supreme Arcane Staff", 1, role: ClassType.Solo, isEnabled: () => nextQuestId == 7160)
            || !RunCoordinatedHuntStep($"{objectivePrefix}_LOO_7160_DRAGONOID", 7160, "mqlesson", "Dragonoid", "Dragonoid of Hours", 1, role: ClassType.Solo, isEnabled: () => nextQuestId == 7160)
            || !RunCoordinatedTurnInStep(
                $"{objectivePrefix}_LOO_7160_SAFIRIA",
                () => nextQuestId != 7160 || core.CheckInventory("Safiria's Spirit Orb", 1, toInv: false),
                () => nextQuestId != 7160 || core.CheckInventory("Safiria's Spirit Orb", 1, toInv: false),
                () =>
                {
                    UnbankIfOwned("Safiria's Spirit Orb");
                    if (!core.CheckInventory("Safiria's Spirit Orb"))
                    {
                        core.AddDrop("Safiria's Spirit Orb");
                        core.EnsureAccept(7160);
                        core.GetMapItem(5470, 1, "maxius");
                        Bot.Wait.ForPickup("Safiria's Spirit Orb");
                    }
                }
            )
            || !RunLoODay5DFOStories(() => nextQuestId == 7160, objectivePrefix)
            || !RunCoordinatedCombatStep(
                $"{objectivePrefix}_LOO_7160_ICE_KATANA",
                () => nextQuestId != 7160 || core.CheckInventory("Ice Katana", 1, toInv: false),
                () => nextQuestId != 7160 || core.CheckInventory("Ice Katana", 1, toInv: false),
                "Living Fire",
                ClassType.Farm,
                () =>
                {
                    UnbankIfOwned("Ice Katana");
                    if (!core.CheckInventory("Ice Katana"))
                    {
                        core.AddDrop("Ice Katana");
                        core.EnsureAccept(6319);
                        core.HuntMonster("drakonnan", "Living Fire", "Inferno Heart");
                        LeaveCombatRoomForEquipmentChange();
                        core.EnsureComplete(6319);
                        Bot.Wait.ForPickup("Ice Katana");
                    }
                },
                targetMap: "drakonnan"
            )
            || !CompleteLoODayIfReady(
                core,
                7160,
                nextQuestId,
                new[]
                {
                    "Hanzamune Dragon Koi Blade",
                    "The Supreme Arcane Staff",
                    "Dragonoid of Hours",
                    "Safiria's Spirit Orb",
                    "Ice Katana",
                },
                objectivePrefix: objectivePrefix
            )
            )
        )
            return false;

        return true;
    }

    private bool RunLordOfOrderDay6(string objectivePrefix, int nextQuestId, CoreBots core)
    {
        if (
            !Army.AllPlayersSatisfy($"{objectivePrefix}_LOO_DAY_7161_SKIP", () => nextQuestId != 7161)
            && !RunLoOQuestMultiHunt(
                core,
                7161,
                nextQuestId,
                new (string, string, string, int, ClassType, string?, string?, Action<CoreBots>?)[]
                {
                    ("elemental", "Tree of Destiny", "Unity of Life", 1, ClassType.Solo, null, null, null),
                    ("orchestra", "Faust", "Harmony of Solace", 1, ClassType.Solo, null, null, null),
                    ("cathedral", "Pactagonal Knight", "Teamwork Observed", 100, ClassType.Farm, null, null, null),
                    ("goose", "Queen's ArchSage", "Scroll of Enchantment", 1, ClassType.Solo, null, null, null),
                },
                objectivePrefix: objectivePrefix
            )
        )
            return false;

        return true;
    }

    private bool RunLordOfOrderDay7(string objectivePrefix, int nextQuestId, CoreBots core)
    {
        if (
            !Army.AllPlayersSatisfy($"{objectivePrefix}_LOO_DAY_7162_SKIP", () => nextQuestId != 7162)
            && !RunLoOQuestMultiHunt(
                core,
                7162,
                nextQuestId,
                new (string, string, string, int, ClassType, string?, string?, Action<CoreBots>?)[]
                {
                    ("newfinale", "Alliance Healer", "Acolyte's Braille", 1, ClassType.Farm, null, null, null),
                    ("wardwarf", "Drow Assassin", "Suppressed Drows", 50, ClassType.Farm, null, null, null),
                    ("warundead", "Skeletal Fire Mage", "Suppressed Undead", 50, ClassType.Farm, null, null, null),
                    ("warhorc", "Horc Warrior", "Suppressed Horcs", 50, ClassType.Farm, null, null, null),
                    ("weaverwar", "Weaver Queen's Hound", "Suppressed Weavers", 50, ClassType.Farm, null, null, null),
                    ("extriki", "Extriki", "Strength of Resilience", 1, ClassType.Solo, null, null, null),
                },
                objectivePrefix: objectivePrefix
            )
        )
            return false;

        return true;
    }

    private bool RunLordOfOrderDay8(string objectivePrefix, int nextQuestId, CoreBots core)
    {
        if (
            !Army.AllPlayersSatisfy($"{objectivePrefix}_LOO_DAY_7163_SKIP", () => nextQuestId != 7163)
            && !RunLoOQuestMultiHunt(
                core,
                7163,
                nextQuestId,
                new (string, string, string, int, ClassType, string?, string?, Action<CoreBots>?)[]
                {
                    ("elfhame", "Guardian Spirit", "Law of Nature", 1, ClassType.Solo, null, null, null),
                    ("deepchaos", "Kathool", "Law of Time", 1, ClassType.Solo, null, null, null),
                    ("necrocavern", "ShadowStone Support", "Law of Gravity", 1, ClassType.Solo, null, null, null),
                    ("blackholesun", "Reflecteract", "Law of Relativity", 1, ClassType.Solo, null, null, null),
                    ("thunderfang", "Tonitru", "Law of Conservation of Energy", 1, ClassType.Solo, null, null, null),
                    ("lair", "Red Dragon", "Law of Low Drop Rates", 100, ClassType.Solo, null, null, null),
                },
                objectivePrefix: objectivePrefix
            )
        )
            return false;

        return true;
    }

    private bool RunLordOfOrderDay9(string objectivePrefix, int nextQuestId, CoreBots core)
    {
        if (
            !Army.AllPlayersSatisfy($"{objectivePrefix}_LOO_DAY_7164_SKIP", () => nextQuestId != 7164)
            && (
                !RunCoordinatedHuntStep(
                $"{objectivePrefix}_LOO_7164_RAXGORE",
                7164,
                "doomvaultb",
                "Undead Raxgore",
                "Weapon Imprint",
                15,
                role: ClassType.Solo,
                cell: "r26",
                pad: "Left",
                isEnabled: () => nextQuestId == 7164
            )
            || !RunCoordinatedTurnInStep(
                $"{objectivePrefix}_LOO_7164_LURE",
                () => nextQuestId != 7164 || core.CheckInventory("Lure of Order", 1, toInv: false),
                () => nextQuestId != 7164 || core.CheckInventory("Lure of Order", 1, toInv: false),
                () =>
                {
                    UnbankIfOwned("Lure of Order");
                    if (!core.CheckInventory("Lure of Order"))
                    {
                        Farm.FishingREP(7);
                        LeaveCombatRoomForEquipmentChange();
                        core.BuyItem("greenguardwest", 363, "Lure of Order");
                    }
                }
            )
            || !RunCoordinatedCombatStep(
                $"{objectivePrefix}_LOO_7164_XIANG",
                () => nextQuestId != 7164 || core.CheckInventory("Quixotic Mana Essence", 10, toInv: false),
                () => nextQuestId != 7164 || core.CheckInventory("Quixotic Mana Essence", 10, toInv: false),
                "*",
                ClassType.Solo,
                () =>
                {
                    UnbankIfOwned("Quixotic Mana Essence");
                    core.AddDrop("Quixotic Mana Essence");
                    core.EnsureAccept(7164);
                    bool enhAfterRestore = !ShouldPreserveEquippedGear();
                    Adv.GearStore(EnhAfter: enhAfterRestore);
                    core.KillXiang("Quixotic Mana Essence", 10, true);
                    LeaveCombatRoomForEquipmentChange();
                    Adv.GearStore(true, EnhAfter: enhAfterRestore);
                    _syncedClassType = ClassType.None;
                    SetClass();
                },
                targetMap: "mirrorportal"
            )
            || !RunCoordinatedHuntStep($"{objectivePrefix}_LOO_7164_SEREPTHYS", 7164, "yasaris", "Serepthys", "Inversion Infusion", 5, role: ClassType.Solo, isEnabled: () => nextQuestId == 7164)
            || !CompleteLoODayIfReady(
                core,
                7164,
                nextQuestId,
                new[] { "Weapon Imprint", "Lure of Order", "Quixotic Mana Essence", "Inversion Infusion" },
                objectivePrefix: objectivePrefix
            )
            )
        )
            return false;

        return true;
    }

    private bool RunLordOfOrderDay10(string objectivePrefix, int nextQuestId, CoreBots core)
    {
        if (
            !Army.AllPlayersSatisfy($"{objectivePrefix}_LOO_DAY_7165_SKIP", () => nextQuestId != 7165)
            && (
                !RunCoordinatedHuntStep(
                $"{objectivePrefix}_LOO_7165_DRAKATH",
                7165,
                "ultradrakath",
                "Champion of Chaos",
                "Champion of Chaos Confronted",
                1,
                role: ClassType.Solo,
                isEnabled: () => nextQuestId == 7165
            )
            || !CompleteLoODayIfReady(
                core,
                7165,
                nextQuestId,
                new[] { "Champion of Chaos Confronted" },
                chooseItemId: 50741,
                objectivePrefix: objectivePrefix
            )
            )
        )
            return false;

        return true;
    }

    /// <summary>
    /// Level 80+ Daily: "Dage's Scroll Fragment" [3596] (prerequisite for Drakath the Eternal / Hero's Valiance in Stage 4A).
    /// </summary>
    public bool RunDagesScrollFragmentDaily()
    {
        CoreBots core = CoreBots.Instance;
        bool hasEnoughFragments = core.CheckInventory("Dage's Scroll Fragment", 13, toInv: false);
        bool dailyAvailable = Bot.Player.Level >= 75 && !hasEnoughFragments && CanRunPeriodicQuest(3596);
        bool dailyDone = !dailyAvailable;

        return RunCoordinatedCombatStep(
            "STEP3B_DAGES_SCROLL_FRAGMENT",
            () => dailyDone,
            () => dailyDone,
            "*",
            ClassType.Farm,
            () =>
            {
                if (dailyDone)
                    return;
                Daily.DagesScrollFragment(ToBank: true);
                dailyDone = true;
            },
            targetMap: "mountdoomskull"
        );
    }
    #endregion Approved Dailies, Weeklies & Future NSoD Daily

    #region Farmer Joe Optional Cosmetics & Cleanup
    private static readonly string[] StarterClassesToSell =
    {
        "Warrior",
        "Mage",
        "Rogue",
        "Healer",
    };

    private string ResolveSelectedOutfitPetName()
    {
        PetChoice choice = Bot.Config?.Get<PetChoice>("PetChoice") ?? PetChoice.None;
        return choice switch
        {
            PetChoice.HotMama => "Hot Mama",
            PetChoice.Akriloth => "Akriloth Pet",
            _ => string.Empty,
        };
    }

    private List<string> GetSellableStarterClassNames()
    {
        string currentClass = Bot.Player?.CurrentClass?.Name?.Trim() ?? string.Empty;
        string activeBossClass = ResolveClass(GetRoleBossPool());
        string activeFarmClass = ResolveClass(GetRoleFarmPool());

        var ownedByName = new Dictionary<string, InventoryItem>(StringComparer.OrdinalIgnoreCase);
        foreach (InventoryItem item in EnumerateOwnedInventoryAndBankItems())
        {
            if (
                item.Category == ItemCategory.Class
                && !string.IsNullOrWhiteSpace(item.Name)
                && !ownedByName.ContainsKey(item.Name.Trim())
            )
            {
                ownedByName[item.Name.Trim()] = item;
            }
        }

        CoreBots core = CoreBots.Instance;
        bool keepHealerFallback =
            !core.isCompletedBefore(8825, log: false)
            || !core.isCompletedBefore(3189, log: false)
            || !core.isCompletedBefore(7164, log: false)
            || !core.isCompletedBefore(3525, log: false)
            || (
                !ownedByName.ContainsKey("Lord of Order")
                && !ownedByName.ContainsKey("ArchPaladin")
                && !ownedByName.ContainsKey("StoneCrusher")
                && !ownedByName.ContainsKey("Oracle")
            );

        var result = new List<string>();
        foreach (string starterClass in StarterClassesToSell)
        {
            if (!ownedByName.TryGetValue(starterClass, out InventoryItem? item))
                continue;

            // Keep AC/0-AC classes, currently equipped class, and any active role or support fallback class.
            if (item.Coins || item.Equipped)
                continue;

            if (
                (string.Equals(starterClass, "Rogue", StringComparison.OrdinalIgnoreCase) && !core.isCompletedBefore(8824, log: false))
                || (string.Equals(starterClass, "Warrior", StringComparison.OrdinalIgnoreCase) && !core.isCompletedBefore(8826, log: false))
                || (string.Equals(starterClass, "Mage", StringComparison.OrdinalIgnoreCase) && !core.isCompletedBefore(8827, log: false))
            )
            {
                continue;
            }

            if (
                string.Equals(starterClass, currentClass, StringComparison.OrdinalIgnoreCase)
                || string.Equals(starterClass, activeBossClass, StringComparison.OrdinalIgnoreCase)
                || string.Equals(starterClass, activeFarmClass, StringComparison.OrdinalIgnoreCase)
                || (
                    keepHealerFallback
                    && string.Equals(starterClass, "Healer", StringComparison.OrdinalIgnoreCase)
                )
            )
            {
                continue;
            }

            bool inInventory =
                Bot.Inventory?.Items?.Any(inv =>
                    inv != null
                    && inv.Category == ItemCategory.Class
                    && string.Equals(inv.Name?.Trim(), starterClass, StringComparison.OrdinalIgnoreCase)
                ) == true;
            if (!inInventory && CoreBots.Instance.InventoryBagFreeSlots <= 0)
                continue;

            result.Add(item.Name!.Trim());
        }

        return result;
    }

    /// <summary>
    /// Sells superseded non-AC starter classes when <c>SellStarterClasses</c> is enabled,
    /// preserving equipped, AC-tagged, rare, and active Army role classes.
    /// </summary>
    public bool RunSellStarterClasses()
    {
        CoreBots core = CoreBots.Instance;
        ApplyArmyRoomSettings();

        bool sellEnabled = Bot.Config?.Get<bool>("SellStarterClasses") ?? false;
        bool sellAttempted = false;

        return RunCoordinatedTurnInStep(
            "FARMERJOE_SELL_STARTER_CLASSES",
            () => !sellEnabled || GetSellableStarterClassNames().Count == 0,
            () => !sellEnabled || sellAttempted || GetSellableStarterClassNames().Count == 0,
            () =>
            {
                sellAttempted = true;
                if (!sellEnabled)
                    return;

                List<string> toSell = GetSellableStarterClassNames();
                if (toSell.Count == 0)
                    return;

                LeaveCombatRoomForEquipmentChange();
                foreach (string className in toSell)
                {
                    if (Bot.ShouldExit)
                        return;

                    UnbankIfOwned(className);
                    if (core.CheckInventory(className, toInv: true))
                    {
                        core.Logger($"SellStarterClasses: selling superseded starter class \"{className}\".");
                        core.SellItem(className);
                    }
                }
            }
        );
    }

    private bool AcquireOutfitPetStep(
        string objectiveName,
        string expectedPetName,
        string activePetName,
        string map,
        string monster
    )
    {
        CoreBots core = CoreBots.Instance;
        bool IsDone() =>
            !string.Equals(activePetName, expectedPetName, StringComparison.OrdinalIgnoreCase)
            || core.CheckInventory(expectedPetName, toInv: false);

        return RunCoordinatedCombatStep(
            objectiveName,
            IsDone,
            IsDone,
            monster,
            ClassType.Solo,
            () =>
            {
                if (IsDone())
                    return;

                core.Logger($"FarmerJoe Pet: hunting {monster} in /{map} for \"{expectedPetName}\".");
                core.AddDrop(expectedPetName);
                core.HuntMonster(map, monster, expectedPetName, isTemp: false, log: false);
                Bot.Wait.ForPickup(expectedPetName);
            },
            targetMap: map
        );
    }

    /// <summary>
    /// Handles the optional <c>OutFit</c>, <c>EquipOutfit</c>, and <c>PetChoice</c> objectives
    /// at the end of progression while respecting gear preservation policies.
    /// </summary>
    public bool RunFarmerJoeOutfit()
    {
        CoreBots core = CoreBots.Instance;
        ApplyArmyRoomSettings();

        bool getOutfit = Bot.Config?.Get<bool>("OutFit") ?? false;
        bool equipOutfit = Bot.Config?.Get<bool>("EquipOutfit") ?? false;
        string petName = ResolveSelectedOutfitPetName();
        bool hasPetSelection = !string.IsNullOrEmpty(petName);

        bool NeedSynderesSouvenir() =>
            getOutfit
            && !core.CheckInventory("NO BOTS Armor", toInv: false)
            && !core.CheckInventory("Synderes' Souvenir", toInv: false);

        if (
            !RunCoordinatedCombatStep(
                "FARMERJOE_OUTFIT_SYNDERES_SOUVENIR",
                () => !NeedSynderesSouvenir(),
                () => !NeedSynderesSouvenir(),
                "Evil Elemental",
                ClassType.Farm,
                () =>
                {
                    if (!NeedSynderesSouvenir())
                        return;

                    core.Logger("FarmerJoe Outfit: farming \"Synderes' Souvenir\" [4247] in /enemyforest.");
                    core.AddDrop("Synderes' Souvenir");
                    core.EnsureAccept(4247);
                    core.HuntMonster("enemyforest", "Evil Elemental", "Forest Denizen Slain", 5, isTemp: true);
                    LeaveCombatRoomForEquipmentChange();
                    core.EnsureComplete(4247);
                    Bot.Wait.ForPickup("Synderes' Souvenir");
                },
                targetMap: "enemyforest"
            )
        )
            return false;

        bool buyAttempted = false;
        bool NeedShirtOrHat() =>
            getOutfit
            && (
                !core.CheckInventory("NO BOTS Armor", toInv: false)
                || !core.CheckInventory("Scarecrow Hat", toInv: false)
            );

        if (
            !RunCoordinatedTurnInStep(
                "FARMERJOE_OUTFIT_SHIRT_AND_HAT",
                () => !NeedShirtOrHat(),
                () => buyAttempted || !NeedShirtOrHat(),
                () =>
                {
                    buyAttempted = true;
                    if (!NeedShirtOrHat())
                        return;

                    LeaveCombatRoomForEquipmentChange();
                    if (!core.CheckInventory("NO BOTS Armor", toInv: false))
                    {
                        UnbankIfOwned("Synderes' Souvenir");
                        if (core.CheckInventory("Synderes' Souvenir", toInv: true) && Bot.Player.Gold >= 1000)
                        {
                            core.Logger("FarmerJoe Outfit: buying \"NO BOTS Armor\" in /enemyforest (Shop 332).");
                            Adv.BuyItem("enemyforest", 332, "NO BOTS Armor");
                            Bot.Wait.ForItemBuy();
                        }
                        else
                        {
                            core.Logger("FarmerJoe Outfit: skipping \"NO BOTS Armor\" purchase (missing souvenir or 1,000 Gold).");
                        }
                    }

                    if (!core.CheckInventory("Scarecrow Hat", toInv: false))
                    {
                        if (Bot.Player.Gold >= 1000)
                        {
                            core.Logger("FarmerJoe Outfit: buying \"Scarecrow Hat\" in /yulgar (Shop 16).");
                            Adv.BuyItem("yulgar", 16, "Scarecrow Hat");
                            Bot.Wait.ForItemBuy();
                        }
                        else
                        {
                            core.Logger("FarmerJoe Outfit: skipping \"Scarecrow Hat\" purchase (requires 1,000 Gold).");
                        }
                    }
                }
            )
        )
            return false;

        bool NeedServerIsDown() => getOutfit && !core.CheckInventory("The Server is Down", toInv: false);

        if (
            !RunCoordinatedCombatStep(
                "FARMERJOE_OUTFIT_SERVERS_ARE_DOWN",
                () => !NeedServerIsDown(),
                () => !NeedServerIsDown(),
                "Rabid Server Hamster",
                ClassType.Solo,
                () =>
                {
                    if (!NeedServerIsDown())
                        return;

                    core.Logger("FarmerJoe Outfit: hunting Rabid Server Hamster in /undergroundlabb for \"The Server is Down\".");
                    core.AddDrop("The Server is Down");
                    core.HuntMonster("undergroundlabb", "Rabid Server Hamster", "The Server is Down", isTemp: false, log: false);
                    Bot.Wait.ForPickup("The Server is Down");
                },
                targetMap: "undergroundlabb"
            )
        )
            return false;

        if (!AcquireOutfitPetStep("FARMERJOE_PET_HOT_MAMA", "Hot Mama", petName, "battleundere", "Hot Mama"))
            return false;

        if (!AcquireOutfitPetStep("FARMERJOE_PET_AKRILOTH", "Akriloth Pet", petName, "gravestrike", "Ultra Akriloth"))
            return false;

        bool equipAttempted = false;
        bool wantAnyEquip = equipOutfit || hasPetSelection;

        return RunCoordinatedTurnInStep(
            "FARMERJOE_EQUIP_OUTFIT",
            () => !wantAnyEquip,
            () => !wantAnyEquip || equipAttempted,
            () =>
            {
                equipAttempted = true;
                if (!wantAnyEquip)
                    return;

                if (ShouldPreserveEquippedGear())
                {
                    core.Logger(
                        "FarmerJoe Outfit: preserving pre-equipped gear/pet on this account per BoostGearPolicy / KeepEquippedGearPlayers / DisableBestGear."
                    );
                    return;
                }

                var itemsToEquip = new List<string>();
                if (equipOutfit)
                {
                    string[] outfitCandidates =
                    {
                        "NO BOTS Armor",
                        "Scarecrow Hat",
                        "The Server is Down",
                        "Hollowborn Reaper's Scythe",
                    };
                    foreach (string itemName in outfitCandidates)
                    {
                        if (core.CheckInventory(itemName, toInv: false))
                            itemsToEquip.Add(itemName);
                    }
                }

                if (hasPetSelection && core.CheckInventory(petName, toInv: false))
                    itemsToEquip.Add(petName);

                if (itemsToEquip.Count == 0)
                    return;

                LeaveCombatRoomForEquipmentChange();
                UnbankIfOwned(itemsToEquip.ToArray());
                string[] invItems = itemsToEquip
                    .Where(itemName => core.CheckInventory(itemName, toInv: true))
                    .ToArray();
                if (invItems.Length > 0)
                {
                    core.Logger($"FarmerJoe Outfit: equipping {string.Join(", ", invItems)}.");
                    core.Equip(invItems);
                }

                if (equipOutfit && !IsDisableAutoEnhanceEnabled())
                {
                    string currentClass = Bot.Player?.CurrentClass?.Name ?? string.Empty;
                    EnhanceClassForArmyRespectingGearPolicy(currentClass, allowFullGearEnhance: true);
                }
            }
        );
    }
    #endregion Farmer Joe Optional Cosmetics & Cleanup

    #region Army wrappers
    public bool RunCooperativeObjective(
        string objectiveName,
        Func<bool> isComplete,
        Action doWork,
        Action help,
        int maxWorkAttempts = 0,
        int maxPlayersPerSubgroup = 0,
        Action? prepareForCombat = null,
        Func<int>? resolveSubgroupCap = null,
        string? targetMap = null
    ) => RunCooperativeObjective(
        objectiveName,
        isComplete,
        doWork,
        (targetPlayerNumber, targetPlayerName) => help(),
        maxWorkAttempts,
        maxPlayersPerSubgroup,
        prepareForCombat,
        resolveSubgroupCap,
        targetMap
    );

    // Objectives run inside an ApplySubgroupRoomSettings(...) block (e.g. the 1-4 / 5-7 splits)
    // used to pass 0 here, so helpers ignored the split and tried to Goto into the other group's
    // room (often full). Inherit the active split unless the caller set one explicitly.
    private int EffectiveHelperSubgroupCap(int requested) =>
        requested > 0 ? requested : (_activeSubgroupMaxPlayers > 1 ? _activeSubgroupMaxPlayers : 0);

    public bool RunCooperativeObjective(
        string objectiveName,
        Func<bool> isComplete,
        Action doWork,
        Action<int, string> help,
        int maxWorkAttempts = 0,
        int maxPlayersPerSubgroup = 0,
        Action? prepareForCombat = null,
        Func<int>? resolveSubgroupCap = null,
        string? targetMap = null,
        Func<bool>? workDoneProbe = null,
        Func<int?>? workProgressProbe = null,
        int helperSeatsPerRoom = 0
    )
    {
        RestorePlannedRoomAfterOverflow();
        _singlePlayerMapLoadout = false;
        try
        {
            return Army.RunCooperativeObjective(
                objectiveName,
                isComplete,
                doWork,
                help,
                maxWorkAttempts,
                EffectiveHelperSubgroupCap(maxPlayersPerSubgroup),
                prepareForCombat,
                resolveSubgroupCap,
                targetMap,
                workDoneProbe,
                workProgressProbe,
                helperSeatsPerRoom
            );
        }
        finally
        {
            // The solo-map class must not leak into the next objective's SetClass calls.
            _singlePlayerMapLoadout = false;
        }
    }

    public bool IsPlayer(int playerNumber) => Army.IsArmyPlayer(playerNumber);

    public bool StopArmySync(string reason) => Army.StopArmySync(reason);

    public bool WaitForArmyStop() => Army.SyncArmy("STOP_CHECK");
    #endregion Army wrappers
}
