/*
name: Festival of Victors Rewards Merge
description: This bot will farm the items belonging to the selected mode for the Festival of Victors Rewards Merge [2592] in /victormatsuri
tags: festival, of, victors, rewards, merge, victormatsuri, elvish, yukata, vampiric, crimson, midnight, sunaxe, antares, suncleaver, spectral, staraxe, alnilam, starcleaver, floating, chochin, matsuri, wings, , sensu, sunaxes, suncleavers, starblades, naos, starcleavers, staraxes, morph, novascythe, omicron, novaaxe, sunscythe, cygni, solaxe, higasa, starblade
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/Story/VictorMatsuri.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class FestivalofVictorsMerge
{
    private IScriptInterface Bot => IScriptInterface.Instance;
    private CoreBots Core => CoreBots.Instance;
    private static CoreFarms Farm
    {
        get => _Farm ??= new CoreFarms();
        set => _Farm = value;
    }
    private static CoreFarms _Farm;
    private static CoreAdvanced Adv
    {
        get => _Adv ??= new CoreAdvanced();
        set => _Adv = value;
    }
    private static CoreAdvanced _Adv;
    private static CoreAdvanced sAdv
    {
        get => _sAdv ??= new CoreAdvanced();
        set => _sAdv = value;
    }
    private static CoreAdvanced _sAdv;

    private static VictorMatsuri VM
    {
        get => _VM ??= new VictorMatsuri();
        set => _VM = value;
    }
    private static VictorMatsuri _VM;

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;

    // [Can Change] This should only be changed by the author.
    //              If true, it will not stop the script if the default case triggers and the user chose to only get mats
    private bool dontStopMissingIng = false;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange(new[] { "Jade Silk", "Crimson Silk", "Midnight Silk", "Stellar Wish" });
        Core.SetOptions();

        BuyAllMerge();
        Core.SetOptions(false);
    }

    // HuntMonster can sit on one boss indefinitely without progress. StallHunt counts progress
    // (item count up, target HP down, or a kill), logs kills/deaths/item count every 10 min and on
    // exit, and after 3 min without progress logs the state and rejoins the map once via whitemap.
    // A second 3-min stall with no progress in between, a failed rejoin, a monster that is not in the
    // map, or maxMinutes gives up on that monster (never stops the bot).
    // Core.FindMonster and Core.Jump are kept out of the loop: FindMonster stops the bot on the 5th
    // miss of the run, Jump loops until the cell matches.
    private readonly System.Collections.Generic.HashSet<string> GivenUp = new();

    private bool StallHunt(string map, string monster, string item, int quant, bool isTemp, int maxMinutes)
    {
        bool Have() => isTemp ? Bot.TempInv.Contains(item, quant) : Core.CheckInventory(item, quant);
        int Count() => isTemp ? Bot.TempInv.GetQuantity(item) : Bot.Inventory.GetQuantity(item);
        bool OnMap() => string.Equals(Bot.Map?.Name, map, System.StringComparison.OrdinalIgnoreCase);
        if (Have())
            return true;
        if (GivenUp.Contains(monster))
        {
            Core.Logger($"Skipping {monster}: already gave up on it this run.");
            return false;
        }
        if (!isTemp)
            Core.AddDrop(item);
        Core.Logger($"Fighting {monster} for \"{item}\" (gives up after {maxMinutes} min)");
        if (!OnMap())
            Core.Join(map);
        var total = System.Diagnostics.Stopwatch.StartNew();
        var sinceProgress = System.Diagnostics.Stopwatch.StartNew();
        var sinceReport = System.Diagnostics.Stopwatch.StartNew();
        int kills = 0;
        int deaths = 0;
        int count = Count();
        int lastHP = -1; // last HP seen on the target; -1/0 = none seen / dead
        int stalls = 0;
        bool dead = false;
        string Stats() => $"{monster} - kills: {kills}, deaths: {deaths}, item count: {count}";
        void Progress()
        {
            sinceProgress.Restart();
            stalls = 0;
        }
        bool Exit(bool result)
        {
            count = Count();
            Core.Logger(Stats());
            Core.JumpWait();
            return result;
        }
        // Resolve the monster once; FindMonster also corrects the spelling of its name.
        var found = Core.FindMonster(map, monster);
        if (found == null)
        {
            Bot.Sleep(2000);
            found = Core.FindMonster(map, monster);
        }
        if (found == null)
        {
            Core.Logger($"Could not find {monster} in {map}. Gave up on it.");
            GivenUp.Add(monster);
            return Exit(false);
        }
        int monsterID = found.ID;
        string monsterName = found.Name;
        while (!Bot.ShouldExit && !Have())
        {
            int now = Count();
            if (now > count)
                Progress();
            count = now;
            if (total.Elapsed.TotalMinutes >= maxMinutes)
            {
                Core.Logger($"Gave up on {monster} after {maxMinutes} min without \"{item}\". Skipping.");
                GivenUp.Add(monster);
                return Exit(false);
            }
            if (sinceReport.Elapsed.TotalMinutes >= 10)
            {
                sinceReport.Restart();
                Core.Logger(Stats());
            }
            if (!Bot.Player.Alive)
            {
                if (!dead)
                {
                    dead = true;
                    deaths++;
                }
                Bot.Wait.ForTrue(() => Bot.Player.Alive, 20);
                lastHP = -1; // monster HP is not comparable across a death
                sinceProgress.Restart(); // time spent dead is not a stall (and not progress either)
                continue;
            }
            dead = false;
            if (sinceProgress.Elapsed.TotalMinutes >= 3)
            {
                stalls++;
                var current = Bot.Player.Target;
                string hp = Bot.Player.HasTarget && current != null ? current.HP.ToString() : "none";
                Core.Logger($"No progress for 3 min: {Stats()}, map {Bot.Map?.Name}, cell {Bot.Player.Cell}, alive {Bot.Player.Alive}, HasTarget {Bot.Player.HasTarget}, target HP {hp}");
                if (stalls >= 2)
                {
                    Core.Logger($"Gave up on {monster}: stalled twice without progress. Skipping.");
                    GivenUp.Add(monster);
                    return Exit(false);
                }
                Core.Join("whitemap");
                Core.Join(map);
                if (!OnMap())
                {
                    Core.Logger($"Could not rejoin {map} (now in {Bot.Map?.Name}). Gave up on {monster}.");
                    GivenUp.Add(monster);
                    return Exit(false);
                }
                lastHP = -1;
                sinceProgress.Restart();
                continue;
            }
            // Same pick order as Core.FindMonster: alive in this cell, then alive, then any.
            var mobs = Bot.Monsters?.MapMonsters;
            string cell = Bot.Player.Cell;
            var target = mobs?.Find(m => m != null && m.ID == monsterID && m.Alive && string.Equals(m.Cell, cell, System.StringComparison.OrdinalIgnoreCase))
                ?? mobs?.Find(m => m != null && m.ID == monsterID && m.Alive)
                ?? mobs?.Find(m => m != null && m.ID == monsterID);
            if (target == null)
            {
                if (lastHP > 0) // target had HP and is now gone: a kill
                {
                    kills++;
                    lastHP = 0;
                    Progress();
                }
                Bot.Sleep(1000);
                continue;
            }
            if (target.HP <= 0)
            {
                if (lastHP > 0) // reached 0 HP: a kill
                {
                    kills++;
                    Progress();
                }
                lastHP = 0;
            }
            else
            {
                if (lastHP > 0 && target.HP < lastHP) // HP dropped: progress. A rise (respawn) is not.
                    Progress();
                lastHP = target.HP;
            }
            if (!string.IsNullOrEmpty(target.Cell) && !string.Equals(cell, target.Cell, System.StringComparison.OrdinalIgnoreCase))
            {
                // One bounded try per pass, so the timers above always run.
                Bot.Map.Jump(target.Cell, "Left", autoCorrect: false);
                Bot.Wait.ForCellChange(target.Cell);
            }
            if (!Bot.Player.HasTarget && target.HP > 0)
                Bot.Combat.Attack(monsterName);
            Bot.Sleep(500);
        }
        return Exit(Have());
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        VM.Storyline(true);
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge("victormatsuri", 2592, findIngredients, buyOnlyThis, buyMode: buyMode);

        #region Dont edit this part
        void findIngredients()
        {
            ItemBase req = Adv.externalItem;
            int quant = Adv.externalQuant;
            int currentQuant = req.Temp
                ? Bot.TempInv.GetQuantity(req.Name)
                : Bot.Inventory.GetQuantity(req.Name);
            if (req == null)
            {
                Core.Logger("req is NULL");
                return;
            }

            switch (req.Name)
            {
                default:
                    bool shouldStop = !Adv.matsOnly || !dontStopMissingIng;
                    Core.Logger(
                        $"The bot hasn't been taught how to get {req.Name}."
                            + (shouldStop ? " Please report the issue." : " Skipping"),
                        messageBox: shouldStop,
                        stopBot: shouldStop
                    );
                    break;
        #endregion

                #region Items not setup

                case "Jade Silk":
                    if (req.Upgrade && !Core.IsMember)
                    {
                        Core.Logger($"{req.Name} requires membership to farm, skipping.");
                        return;
                    }

                    Core.FarmingLogger(req.Name, quant);
                    Core.AddDrop(req.ID);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                    {
                        Core.HuntMonsterQuest(
                            10292,
                            ("victormatsuri", "Narcis Arrhythmia", ClassType.Solo)
                        );
                        Bot.Wait.ForPickup(req.Name);
                    }
                    break;

                case "Crimson Silk":
                case "Midnight Silk":
                    if (req.Upgrade && !Core.IsMember)
                    {
                        Core.Logger($"{req.Name} requires membership to farm, skipping.");
                        return;
                    }

                    Core.FarmingLogger(req.Name, quant);
                    Core.AddDrop(req.ID);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                    {
                        Core.HuntMonsterQuest(
                            10290,
                            ("victormatsuri", "Kitsune Himawari", ClassType.Solo)
                        );
                        Bot.Wait.ForPickup(req.Name);
                    }
                    break;

                case "Stellar Wish":
                    if (req.Upgrade && !Core.IsMember)
                    {
                        Core.Logger($"{req.Name} requires membership to farm, skipping.");
                        return;
                    }

                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Solo);
                    Core.AddDrop(req.ID);
                    int failedTurnIns = 0;
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                    {
                        if (!Bot.Quests.IsInProgress(10788))
                            Core.EnsureAccept(10788);
                        if (!StallHunt("victormatsuri", "Doomknight Prince", "Crimson Fortune Slip", 1, true, 15))
                            break;
                        if (Core.EnsureComplete(10788))
                        {
                            failedTurnIns = 0;
                        }
                        else
                        {
                            failedTurnIns++;
                            Core.Logger($"Turn-in of quest 10788 failed ({failedTurnIns}/3): InProgress {Bot.Quests.IsInProgress(10788)}, CanComplete {Bot.Quests.CanCompleteFullCheck(10788)}, Crimson Fortune Slip {Bot.TempInv.GetQuantity("Crimson Fortune Slip")}");
                            Bot.Sleep(2000);
                            if (failedTurnIns >= 3)
                            {
                                Core.Logger("Gave up on Stellar Wish: quest 10788 turn-in failed 3 times in a row. Skipping.");
                                break;
                            }
                        }
                        Bot.Wait.ForPickup(req.Name);
                    }
                    break;
                #endregion
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>("94256", "Elvish Yukata", "Mode: [select] only\nShould the bot buy \"Elvish Yukata\" ?", false),
        new Option<bool>("94260", "Vampiric Crimson Yukata", "Mode: [select] only\nShould the bot buy \"Vampiric Crimson Yukata\" ?", false),
        new Option<bool>("94261", "Vampiric Midnight Yukata", "Mode: [select] only\nShould the bot buy \"Vampiric Midnight Yukata\" ?", false),
        new Option<bool>("91474", "Crimson SunAxe Antares", "Mode: [select] only\nShould the bot buy \"Crimson SunAxe Antares\" ?", false),
        new Option<bool>("91476", "Crimson SunCleaver Antares", "Mode: [select] only\nShould the bot buy \"Crimson SunCleaver Antares\" ?", false),
        new Option<bool>("91487", "Spectral StarAxe Alnilam", "Mode: [select] only\nShould the bot buy \"Spectral StarAxe Alnilam\" ?", false),
        new Option<bool>("91489", "Spectral StarCleaver Alnilam", "Mode: [select] only\nShould the bot buy \"Spectral StarCleaver Alnilam\" ?", false),
        new Option<bool>("94274", "Floating Midnight Chochin", "Mode: [select] only\nShould the bot buy \"Floating Midnight Chochin\" ?", false),
        new Option<bool>("94267", "Vampiric Matsuri Wings + Midnight Chochin", "Mode: [select] only\nShould the bot buy \"Vampiric Matsuri Wings + Midnight Chochin\" ?", false),
        new Option<bool>("94272", "Vampiric Matsuri Wings", "Mode: [select] only\nShould the bot buy \"Vampiric Matsuri Wings\" ?", false),
        new Option<bool>("94273", "Floating Crimson Chochin", "Mode: [select] only\nShould the bot buy \"Floating Crimson Chochin\" ?", false),
        new Option<bool>("94266", "Vampiric Matsuri Wings + Crimson Chochin", "Mode: [select] only\nShould the bot buy \"Vampiric Matsuri Wings + Crimson Chochin\" ?", false),
        new Option<bool>("94269", "Dual Vampiric Crimson Sensu", "Mode: [select] only\nShould the bot buy \"Dual Vampiric Crimson Sensu\" ?", false),
        new Option<bool>("91475", "Crimson SunAxes Antares", "Mode: [select] only\nShould the bot buy \"Crimson SunAxes Antares\" ?", false),
        new Option<bool>("91477", "Crimson SunCleavers Antares", "Mode: [select] only\nShould the bot buy \"Crimson SunCleavers Antares\" ?", false),
        new Option<bool>("91479", "Spectral StarBlades Naos", "Mode: [select] only\nShould the bot buy \"Spectral StarBlades Naos\" ?", false),
        new Option<bool>("91490", "Spectral StarCleavers Alnilam", "Mode: [select] only\nShould the bot buy \"Spectral StarCleavers Alnilam\" ?", false),
        new Option<bool>("91488", "Spectral StarAxes Alnilam", "Mode: [select] only\nShould the bot buy \"Spectral StarAxes Alnilam\" ?", false),
        new Option<bool>("94271", "Dual Vampiric Midnight Sensu", "Mode: [select] only\nShould the bot buy \"Dual Vampiric Midnight Sensu\" ?", false),
        new Option<bool>("94264", "Vampiric Matsuri Morph", "Mode: [select] only\nShould the bot buy \"Vampiric Matsuri Morph\" ?", false),
        new Option<bool>("94265", "Vampiric Matsuri Visage", "Mode: [select] only\nShould the bot buy \"Vampiric Matsuri Visage\" ?", false),
        new Option<bool>("94262", "Vampiric Matsuri Hair", "Mode: [select] only\nShould the bot buy \"Vampiric Matsuri Hair\" ?", false),
        new Option<bool>("94263", "Vampiric Matsuri Locks", "Mode: [select] only\nShould the bot buy \"Vampiric Matsuri Locks\" ?", false),
        new Option<bool>("94257", "Elvish Matsuri Hair", "Mode: [select] only\nShould the bot buy \"Elvish Matsuri Hair\" ?", false),
        new Option<bool>("94258", "Elvish Matsuri Locks", "Mode: [select] only\nShould the bot buy \"Elvish Matsuri Locks\" ?", false),
        new Option<bool>("94268", "Vampiric Crimson Sensu", "Mode: [select] only\nShould the bot buy \"Vampiric Crimson Sensu\" ?", false),
        new Option<bool>("94270", "Vampiric Midnight Sensu", "Mode: [select] only\nShould the bot buy \"Vampiric Midnight Sensu\" ?", false),
        new Option<bool>("91484", "Spectral NovaScythe Omicron", "Mode: [select] only\nShould the bot buy \"Spectral NovaScythe Omicron\" ?", false),
        new Option<bool>("91485", "Spectral NovaAxe Omicron", "Mode: [select] only\nShould the bot buy \"Spectral NovaAxe Omicron\" ?", false),
        new Option<bool>("91471", "Crimson SunScythe Cygni", "Mode: [select] only\nShould the bot buy \"Crimson SunScythe Cygni\" ?", false),
        new Option<bool>("91472", "Crimson SolAxe Cygni", "Mode: [select] only\nShould the bot buy \"Crimson SolAxe Cygni\" ?", false),
        new Option<bool>("94259", "Elvish Higasa", "Mode: [select] only\nShould the bot buy \"Elvish Higasa\" ?", false),
        new Option<bool>("91478", "Spectral StarBlade Naos", "Mode: [select] only\nShould the bot buy \"Spectral StarBlade Naos\" ?", false),
   };
}
