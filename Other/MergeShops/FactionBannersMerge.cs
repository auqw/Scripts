/*
name: Faction Banners Merge
description: This bot will farm the items belonging to the selected mode for the Faction Banners Merge [1717] in /snowmore
tags: faction, banners, merge, snowmore, alchemy, banner, i, left, ii, arcangrove, chaos, chronospan, crystallis, doomwood, dwarfhold, evil, good, hollowborn, horc, legion, lycan, nation, ravenloss, seraphic, seraph, troll, vampire, blight, kings, winter, throne
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class FactionBannersMerge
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

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;

    // [Can Change] This should only be changed by the author.
    // If true, it will not stop the script if the default case triggers and the user chose to only get mats
    private bool dontStopMissingIng = false;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange(
            new[]
            {
                "Blighted Deer's Hide",
                "Blighted Lion's Fang",
                "Blighted Wolf's Blood",
                "Blighted Dragon's Bone",
                "Northern Crown",
                "Winter Throne",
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
        Adv.StartBuyAllMerge("snowmore", 1717, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Blighted Deer's Hide":
                    Core.FarmingLogger(req.Name, quant);
                    Core.HuntMonster("snowmore", "Blighted Deer", req.Name, quant, false, false);
                    Bot.Wait.ForPickup(req.Name);
                    break;

                case "Blighted Lion's Fang":
                    Core.FarmingLogger(req.Name, quant);
                    Core.HuntMonster("snowmore", "Blighted Lion", req.Name, quant, false, false);
                    Bot.Wait.ForPickup(req.Name);
                    break;

                case "Blighted Wolf's Blood":
                    Core.FarmingLogger(req.Name, quant);
                    Core.HuntMonster("snowmore", "Blighted Wolf", req.Name, quant, false, false);
                    Bot.Wait.ForPickup(req.Name);
                    break;

                case "Blighted Dragon's Bone":
                    Core.FarmingLogger(req.Name, quant);
                    Core.HuntMonster("snowmore", "Blighted Dragon", req.Name, quant, false, false);
                    Bot.Wait.ForPickup(req.Name);
                    break;

                case "Northern Crown":
                case "Winter Throne":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Solo);
                    if (!StallHunt("snowmore", "Jon S'NOOOOOOO", req.Name, quant, false, 60))
                        break;
                    ;
                    Bot.Wait.ForPickup(req.Name);
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "48413",
            "Alchemy Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Alchemy Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48433",
            "Alchemy Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Alchemy Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48414",
            "Arcangrove Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Arcangrove Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48434",
            "Arcangrove Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Arcangrove Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48415",
            "Chaos Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Chaos Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48435",
            "Chaos Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Chaos Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48416",
            "Chronospan Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Chronospan Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48436",
            "Chronospan Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Chronospan Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48417",
            "Crystallis Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Crystallis Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48437",
            "Crystallis Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Crystallis Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48418",
            "Doomwood Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Doomwood Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48438",
            "Doomwood Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Doomwood Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48419",
            "Dwarfhold Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Dwarfhold Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48439",
            "Dwarfhold Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Dwarfhold Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48420",
            "Evil Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Evil Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48440",
            "Evil Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Evil Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48421",
            "Good Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Good Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48441",
            "Good Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Good Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48422",
            "Hollowborn Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Hollowborn Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48442",
            "Hollowborn Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Hollowborn Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48423",
            "Horc Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Horc Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48443",
            "Horc Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Horc Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48424",
            "Legion Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Legion Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48444",
            "Legion Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Legion Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48425",
            "Lycan Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Lycan Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48445",
            "Lycan Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Lycan Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48426",
            "Nation Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Nation Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48446",
            "Nation Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Nation Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48427",
            "Ravenloss Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Ravenloss Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48447",
            "Ravenloss Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Ravenloss Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48428",
            "Seraphic Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Seraphic Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48448",
            "Seraph Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Seraph Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48429",
            "Troll Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Troll Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48449",
            "Troll Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Troll Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48430",
            "Vampire Banner I (Left)",
            "Mode: [select] only\nShould the bot buy \"Vampire Banner I (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48450",
            "Vampire Banner II (Left)",
            "Mode: [select] only\nShould the bot buy \"Vampire Banner II (Left)\" ?",
            false
        ),
        new Option<bool>(
            "48432",
            "Blight King's Winter Throne",
            "Mode: [select] only\nShould the bot buy \"Blight King's Winter Throne\" ?",
            false
        ),
    };
}
