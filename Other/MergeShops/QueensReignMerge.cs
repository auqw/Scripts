/*
name: QueensReignMerge
description: null
tags: null
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/CoreAdvanced.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class QueensReignMerge
{
    public IScriptInterface Bot => IScriptInterface.Instance;
    public CoreBots Core => CoreBots.Instance;
    private static CoreFarms Farm
    {
        get => _Farm ??= new CoreFarms();
        set => _Farm = value;
    }
    private static CoreFarms _Farm;
    private static CoreStory Story
    {
        get => _Story ??= new CoreStory();
        set => _Story = value;
    }
    private static CoreStory _Story;
    private static CoreAdvanced Adv
    {
        get => _Adv ??= new CoreAdvanced();
        set => _Adv = value;
    }
    private static CoreAdvanced _Adv;
    public static CoreAdvanced sAdv
    {
        get => _sAdv ??= new CoreAdvanced();
        set => _sAdv = value;
    }
    public static CoreAdvanced _sAdv;

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;

    // [Can Change] This should only be changed by the author.
    //              If true, it will not stop the script if the default case triggers and the user chose to only get mats
    private bool dontStopMissingIng = false;

    public void ScriptMain(IScriptInterface bot)
    {
        Core.BankingBlackList.AddRange(
            new[]
            {
                "Ancient Hourglass",
                "LightningLord",
                "LightningLord Helm",
                "LightningLord Locks",
                "LightningLord Rune ",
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
        Adv.StartBuyAllMerge("queenreign", 2058, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Ancient Hourglass":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Solo);
                    Core.RegisterQuests(8326);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        Core.HuntMonster("queenreign", "Sa-Laatan", "Sa-Lataan Defeated");
                        Core.HuntMonster("queenreign", "Grou'luu", "Grou'luu Defeated");
                        Core.HuntMonster("queenreign", "Extriki", "Extriki Defeated");
                        Core.HuntMonster("queenreign", "Jaaku", "Jaaku Defeated");
                        Bot.Wait.ForPickup(req.Name);
                    }
                    Core.CancelRegisteredQuests();
                    break;

                case "LightningLord":
                case "LightningLord Helm":
                case "LightningLord Locks":
                case "LightningLord Rune":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Solo);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        // Extriki is a boss; LightningLord items are non-temp (also fixes the default isTemp: true).
                        if (!StallHunt("queenreign", "Extriki", req.Name, quant, req.Temp, 45))
                            break;
                        Bot.Wait.ForPickup(req.Name);
                    }
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "64192",
            "Geomancer Armor",
            "Mode: [select] only\nShould the bot buy \"Geomancer Armor\" ?",
            false
        ),
        new Option<bool>(
            "64193",
            "Geomancer Hair",
            "Mode: [select] only\nShould the bot buy \"Geomancer Hair\" ?",
            false
        ),
        new Option<bool>(
            "64194",
            "Geomancer Cape",
            "Mode: [select] only\nShould the bot buy \"Geomancer Cape\" ?",
            false
        ),
        new Option<bool>(
            "64195",
            "Geomancer Dagger",
            "Mode: [select] only\nShould the bot buy \"Geomancer Dagger\" ?",
            false
        ),
        new Option<bool>(
            "64248",
            "Prismatic LightningLord",
            "Mode: [select] only\nShould the bot buy \"Prismatic LightningLord\" ?",
            false
        ),
        new Option<bool>(
            "64249",
            "Prismatic LightningLord Helm",
            "Mode: [select] only\nShould the bot buy \"Prismatic LightningLord Helm\" ?",
            false
        ),
        new Option<bool>(
            "64250",
            "Prismatic LightningLord Locks",
            "Mode: [select] only\nShould the bot buy \"Prismatic LightningLord Locks\" ?",
            false
        ),
        new Option<bool>(
            "64251",
            "Prismatic LightningLord Rune",
            "Mode: [select] only\nShould the bot buy \"Prismatic LightningLord Rune\" ?",
            false
        ),
        new Option<bool>(
            "64258",
            "Magistral Aeromancer",
            "Mode: [select] only\nShould the bot buy \"Magistral Aeromancer\" ?",
            false
        ),
        new Option<bool>(
            "64260",
            "Magistral Sage's Hood",
            "Mode: [select] only\nShould the bot buy \"Magistral Sage's Hood\" ?",
            false
        ),
        new Option<bool>(
            "64261",
            "Magistral's Velificatio",
            "Mode: [select] only\nShould the bot buy \"Magistral's Velificatio\" ?",
            false
        ),
        new Option<bool>(
            "64262",
            "Magistral's Divine Velificatio",
            "Mode: [select] only\nShould the bot buy \"Magistral's Divine Velificatio\" ?",
            false
        ),
        new Option<bool>(
            "64263",
            "Magistral's Longbow",
            "Mode: [select] only\nShould the bot buy \"Magistral's Longbow\" ?",
            false
        ),
        new Option<bool>(
            "64264",
            "Magistral's Bow + Arrow",
            "Mode: [select] only\nShould the bot buy \"Magistral's Bow + Arrow\" ?",
            false
        ),
        new Option<bool>(
            "64265",
            "Magistral's Weather Staff",
            "Mode: [select] only\nShould the bot buy \"Magistral's Weather Staff\" ?",
            false
        ),
        new Option<bool>(
            "64359",
            "Drenched Monk",
            "Mode: [select] only\nShould the bot buy \"Drenched Monk\" ?",
            false
        ),
        new Option<bool>(
            "64365",
            "Liquified Hood",
            "Mode: [select] only\nShould the bot buy \"Liquified Hood\" ?",
            false
        ),
        new Option<bool>(
            "64361",
            "Drenched Pigtails",
            "Mode: [select] only\nShould the bot buy \"Drenched Pigtails\" ?",
            false
        ),
        new Option<bool>(
            "64360",
            "Drenched Cut",
            "Mode: [select] only\nShould the bot buy \"Drenched Cut\" ?",
            false
        ),
        new Option<bool>(
            "64367",
            "Drenched Ringstaff",
            "Mode: [select] only\nShould the bot buy \"Drenched Ringstaff\" ?",
            false
        ),
    };
}
