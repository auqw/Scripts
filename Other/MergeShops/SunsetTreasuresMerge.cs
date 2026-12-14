/*
name: Sunset Treasures Merge
description: This bot will farm the items belonging to the selected mode for the Sunset Treasures Merge [2451] in /sunsetdunes
tags: sunset, treasures, merge, sunsetdunes, phoenixs, glory, golden, phoenix, wings, fury, great, firebirds, spear, immortal, in, flames
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class SunsetTreasuresMerge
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
    //              If true, it will not stop the script if the default case triggers and the user chose to only get mats
    private bool dontStopMissingIng = false;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange(
            new[]
            {
                "Anqa's Feather",
                "Glowing Ember",
                "Golden Firebird's Spear",
                "Golden Firebird's Blade",
                "Golden Firebird's Blades",
                "Miniature Phoenix Guest",
            }
        );
        if (
            Bot.ShowMessageBox(
                "this script requires you to kill an ultra, so just run this on like 7 accounds... continue?",
                "**WARNING**",
                true
            )
            is not true
        )
            Bot.StopSync();

        Core.SetOptions();

        BuyAllMerge();

        Core.SetOptions(false);
    }

    // Bounded boss hunt: stock HuntMonster could sit on one boss indefinitely. Gives up on a boss after maxMinutes
    // or two 3-minute stretches without progress (rejoining the map once in between).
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
        Adv.StartBuyAllMerge("sunsetdunes", 2451, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Anqa's Feather":
                case "Glowing Ember":
                case "Golden Firebird's Spear":
                case "Golden Firebird's Blade":
                case "Golden Firebird's Blades":
                case "Miniature Phoenix Guest":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Solo);
                    //incase u get teh otehr drops along the way vvv
                    Core.AddDrop(
                        new[]
                        {
                            "Glowing Ember",
                            "Golden Firebird's Spear",
                            "Golden Firebird's Blade",
                            "Golden Firebird's Blades",
                            "Miniature Phoenix Guest",
                        }
                    );
                    Core.RegisterQuests(9752);
                    if (!StallHunt("sunsetdunes", "Firebird Anqa", req.Name, quant, req.Temp, 45))
                        Core.Logger($"Gave up on Firebird Anqa for {req.Name} (45 min cap or stall). Skipping it this run.");
                    Core.CancelRegisteredQuests();
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "86290",
            "Phoenix's Glory",
            "Mode: [select] only\nShould the bot buy \"Phoenix's Glory\" ?",
            false
        ),
        new Option<bool>(
            "86292",
            "Phoenix's Glory Helm",
            "Mode: [select] only\nShould the bot buy \"Phoenix's Glory Helm\" ?",
            false
        ),
        new Option<bool>(
            "86298",
            "Golden Phoenix's Glory Blade",
            "Mode: [select] only\nShould the bot buy \"Golden Phoenix's Glory Blade\" ?",
            false
        ),
        new Option<bool>(
            "86300",
            "Golden Phoenix's Glory Blades",
            "Mode: [select] only\nShould the bot buy \"Golden Phoenix's Glory Blades\" ?",
            false
        ),
        new Option<bool>(
            "86294",
            "Golden Phoenix Wings",
            "Mode: [select] only\nShould the bot buy \"Golden Phoenix Wings\" ?",
            false
        ),
        new Option<bool>(
            "86291",
            "Phoenix's Fury",
            "Mode: [select] only\nShould the bot buy \"Phoenix's Fury\" ?",
            false
        ),
        new Option<bool>(
            "86293",
            "Phoenix's Fury Helm",
            "Mode: [select] only\nShould the bot buy \"Phoenix's Fury Helm\" ?",
            false
        ),
        new Option<bool>(
            "86297",
            "Golden Phoenix's Fury Blade",
            "Mode: [select] only\nShould the bot buy \"Golden Phoenix's Fury Blade\" ?",
            false
        ),
        new Option<bool>(
            "86299",
            "Golden Phoenix's Fury Blades",
            "Mode: [select] only\nShould the bot buy \"Golden Phoenix's Fury Blades\" ?",
            false
        ),
        new Option<bool>(
            "86295",
            "Golden Phoenix Great Wings",
            "Mode: [select] only\nShould the bot buy \"Golden Phoenix Great Wings\" ?",
            false
        ),
        new Option<bool>(
            "86279",
            "Firebird's Fury Spear",
            "Mode: [select] only\nShould the bot buy \"Firebird's Fury Spear\" ?",
            false
        ),
        new Option<bool>(
            "86281",
            "Firebird's Fury Blade",
            "Mode: [select] only\nShould the bot buy \"Firebird's Fury Blade\" ?",
            false
        ),
        new Option<bool>(
            "86306",
            "Firebird's Fury Blades",
            "Mode: [select] only\nShould the bot buy \"Firebird's Fury Blades\" ?",
            false
        ),
        new Option<bool>(
            "86302",
            "Immortal Phoenix in Flames",
            "Mode: [select] only\nShould the bot buy \"Immortal Phoenix in Flames\" ?",
            false
        ),
    };
}
