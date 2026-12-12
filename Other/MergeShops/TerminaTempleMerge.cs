/*
name: Termina Temple Merge
description: This bot will farm the items belonging to the selected mode for the Termina Temple Merge [2259] in /terminatemple
tags: termina, temple, merge, terminatemple, dragonlord, good, golden, dragonlords, royal, wrap, evil, tyrannical, doomblade, chaos, chaorrupted, dragonblade, battle, cleric, dragon, clerics, bright, cloak, accoutrements
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/Good/BLoD/CoreBLOD.cs
//cs_include Scripts/CoreDailies.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/Story/BattleUnder.cs
//cs_include Scripts/Evil/SDKA/CoreSDKA.cs
//cs_include Scripts/Other/Classes/Necromancer.cs
//cs_include Scripts/Evil/NSoD/CoreNSOD.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class TerminaTempleMerge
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
    private static CoreBLOD BLOD
    {
        get => _BLOD ??= new CoreBLOD();
        set => _BLOD = value;
    }
    private static CoreBLOD _BLOD;
    private static CoreNSOD NSOD
    {
        get => _NSOD ??= new CoreNSOD();
        set => _NSOD = value;
    }
    private static CoreNSOD _NSOD;
    private static CoreAdvanced sAdv
    {
        get => _sAdv ??= new CoreAdvanced();
        set => _sAdv = value;
    }
    private static CoreAdvanced _sAdv;

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;

    // [Can Change] This should only be changed by the author.
    //              If true, it will not stop the script if the default case triggers and the user chose to only get mats
    private bool dontStopMissingIng = false;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange(
            new[]
            {
                "Termina Sigil",
                "Bright Aura",
                "Void Aura",
                "Trace of Chaos",
                "DragonGuard Badge",
                "Battle Cleric's Draconic Spear",
                "Bright Dragon Shield",
            }
        );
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
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge("terminatemple", 2259, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Bright Dragon Shield":
                case "Battle Cleric's Draconic Spear":
                case "DragonGuard Badge":
                case "Termina Sigil":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.RegisterQuests(9215);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        Core.HuntMonster("terminatemple", "Termina Defender", "Defender Sparred With", 8, log: false);
                        Bot.Wait.ForPickup(req.Name);
                    }
                    Core.CancelRegisteredQuests();
                    break;

                case "Bright Aura":
                    BLOD.BrightAura(quant);
                    break;

                case "Void Aura":
                    NSOD.VoidAuras(quant);
                    break;

                case "Trace of Chaos":
                    Core.EquipClass(ClassType.Solo);
                    // Replaces the unbounded Champion of Chaos loop.
                    if (!StallHunt("ultradrakath", "Champion of Chaos", req.Name, quant, false, 60))
                        Core.Logger($"Gave up on Champion of Chaos for {req.Name}, skipping it this run.");
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "77403",
            "Dragonlord of Good",
            "Mode: [select] only\nShould the bot buy \"Dragonlord of Good\" ?",
            false
        ),
        new Option<bool>(
            "77404",
            "Golden Dragonlord's Helmet",
            "Mode: [select] only\nShould the bot buy \"Golden Dragonlord's Helmet\" ?",
            false
        ),
        new Option<bool>(
            "77405",
            "Royal Dragonlord's Wrap",
            "Mode: [select] only\nShould the bot buy \"Royal Dragonlord's Wrap\" ?",
            false
        ),
        new Option<bool>(
            "77406",
            "Golden Dragonlord's Blade",
            "Mode: [select] only\nShould the bot buy \"Golden Dragonlord's Blade\" ?",
            false
        ),
        new Option<bool>(
            "77407",
            "Dragonlord of Evil",
            "Mode: [select] only\nShould the bot buy \"Dragonlord of Evil\" ?",
            false
        ),
        new Option<bool>(
            "77408",
            "Tyrannical Dragonlord's Helmet",
            "Mode: [select] only\nShould the bot buy \"Tyrannical Dragonlord's Helmet\" ?",
            false
        ),
        new Option<bool>(
            "77409",
            "Tyrannical Dragonlord's Wrap",
            "Mode: [select] only\nShould the bot buy \"Tyrannical Dragonlord's Wrap\" ?",
            false
        ),
        new Option<bool>(
            "77410",
            "Tyrannical Dragonlord's Doomblade",
            "Mode: [select] only\nShould the bot buy \"Tyrannical Dragonlord's Doomblade\" ?",
            false
        ),
        new Option<bool>(
            "77411",
            "Dragonlord of Chaos",
            "Mode: [select] only\nShould the bot buy \"Dragonlord of Chaos\" ?",
            false
        ),
        new Option<bool>(
            "77412",
            "Chaorrupted Dragonlord's Helmet",
            "Mode: [select] only\nShould the bot buy \"Chaorrupted Dragonlord's Helmet\" ?",
            false
        ),
        new Option<bool>(
            "77413",
            "Chaorrupted Dragonlord's Wrap",
            "Mode: [select] only\nShould the bot buy \"Chaorrupted Dragonlord's Wrap\" ?",
            false
        ),
        new Option<bool>(
            "77414",
            "Chaorrupted Dragonblade",
            "Mode: [select] only\nShould the bot buy \"Chaorrupted Dragonblade\" ?",
            false
        ),
        new Option<bool>(
            "77668",
            "Battle Cleric of the Dragon",
            "Mode: [select] only\nShould the bot buy \"Battle Cleric of the Dragon\" ?",
            false
        ),
        new Option<bool>(
            "77669",
            "Battle Cleric's Helm",
            "Mode: [select] only\nShould the bot buy \"Battle Cleric's Helm\" ?",
            false
        ),
        new Option<bool>(
            "77670",
            "Battle Cleric's Bright Cloak",
            "Mode: [select] only\nShould the bot buy \"Battle Cleric's Bright Cloak\" ?",
            false
        ),
        new Option<bool>(
            "77673",
            "Battle Cleric's Bright Accoutrements",
            "Mode: [select] only\nShould the bot buy \"Battle Cleric's Bright Accoutrements\" ?",
            false
        ),
        new Option<bool>(
            "85297",
            "Chaos Gaze Scythe",
            "Mode: [select] only\nShould the bot buy \"Chaos Gaze Scythe\" ?",
            false
        ),
        new Option<bool>(
            "85298",
            "Empire's Origin Scythe",
            "Mode: [select] only\nShould the bot buy \"Empire's Origin Scythe\" ?",
            false
        ),
        new Option<bool>(
            "85299",
            "Justified Victory Scythe",
            "Mode: [select] only\nShould the bot buy \"Justified Victory Scythe\" ?",
            false
        ),
    };
}
