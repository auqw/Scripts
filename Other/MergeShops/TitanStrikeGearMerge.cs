/*
name: Titan Strike Gear Merge
description: This bot will farm the items belonging to the selected mode for the Titan Strike Gear Merge [2154] in /titanstrike
tags: titan, strike, gear, merge, titanstrike, titanic, destroyer, tentacles, heroic, titans, greatswords, drakath, drakaths, antititan, corps
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/Story/TitanAttack.cs
//cs_include Scripts/CoreStory.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class TitanStrikeGearMerge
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
    private static TitanAttackStory TAS
    {
        get => _TAS ??= new TitanAttackStory();
        set => _TAS = value;
    }
    private static TitanAttackStory _TAS;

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
                "Destroyer Essence",
                "Titanic Destroyer Blade",
                "Titanic Destroyer Morph",
                "Titanic Tincture",
                "Heroic Titan's Greatsword",
                "Titan Paladin",
                "Vindicator Titan XL",
                "Vindicator Titan's Axes",
                "Titan Paladin's Blades",
                "Titan Drakath's Blade",
                "Titan Paladin's Helm",
                "Vindicator Titan's Helm",
                "Titan Drakath's Morph",
                "Titan Paladin's Cloak",
                "Vindicator Titan's Cloak",
                "Chaorrupted AntiTitan Corps",
                "Titan Hunter",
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
        TAS.DoAll();
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge("titanstrike", 2154, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Destroyer Essence":
                case "Titanic Destroyer Blade":
                case "Titanic Destroyer Morph":
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("titanstrike", "Titanic Destroyer", req.Name, quant, false);
                    break;

                case "Titanic Tincture":
                    Core.EquipClass(ClassType.Solo);
                    if (!StallHunt("titandrakath", "Titan Drakath", req.Name, quant, false, 60))
                        Core.Logger($"Gave up on Titan Drakath for {req.Name}, skipping it this run.");
                    break;

                case "Heroic Titan's Greatsword":
                    if (Core.isCompletedBefore(8776))
                        Core.Logger(
                            $"{req.Name} is obtained from a One-Time only quest that you have already completed. Please check your BuyBack",
                            messageBox: true,
                            stopBot: true
                        );

                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Solo);
                    Core.EnsureAccept(8776);
                    Core.HuntMonster("titanstrike", "Titanic Paladin", "Paladin Punished");
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("titanstrike", "Titanic Doomknight", "Doomknight Decimated");
                    Core.HuntMonster("titanstrike", "Titanic Destroyer", "Destroyer Destroyed");
                    Core.EnsureComplete(8776);
                    Bot.Wait.ForPickup(req.Name);
                    break;

                case "Titan Paladin":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.HuntMonster("titanattack", "Chaorrupted Bandit", "AntiTitan Supplies", 100, false);
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("titanattack", "Titanic Vindicator", "Titanic Fluid", 40, false);
                    Adv.BuyItem("titanattack", 2149, req.Name);
                    break;

                case "Vindicator Titan XL":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.HuntMonster("titanattack", "Chaorrupted Bandit", "AntiTitan Supplies", 100, false);
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("titanattack", "Titanic Vindicator", "Titanic Fluid", 40, false);
                    Core.HuntMonster("titanattack", "Titanic Vindicator", "Vindicator Titan", isTemp: false);
                    Adv.BuyItem("titanattack", 2149, req.Name);
                    break;

                case "Vindicator Titan's Axes":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.HuntMonster("titanattack", "Chaorrupted Bandit", "AntiTitan Supplies", 50, false);
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("titanattack", "Titanic Vindicator", "Titanic Fluid", 20, false);
                    Core.HuntMonster("titanattack", "Titanic Vindicator", "Vindicator Titan's Axe", isTemp: false);
                    Adv.BuyItem("titanattack", 2149, req.Name);
                    break;

                case "Titan Paladin's Blades":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.HuntMonster("titanattack", "Chaorrupted Bandit", "AntiTitan Supplies", 50, false);
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("titanattack", "Titanic Vindicator", "Titanic Fluid", 20, false);
                    Core.HuntMonster("titanattack", "Titanic Paladin", "Titan Paladin's Blade", isTemp: false);
                    Adv.BuyItem("titanattack", 2149, req.Name);
                    break;

                case "Titan Drakath's Blade":
                    Core.EquipClass(ClassType.Solo);
                    if (!StallHunt("titandrakath", "Titan Drakath", req.Name, quant, false, 60))
                        Core.Logger($"Gave up on Titan Drakath for {req.Name}, skipping it this run.");
                    break;

                case "Titan Paladin's Helm":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.HuntMonster("titanattack", "Chaorrupted Bandit", "AntiTitan Supplies", 25, false);
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("titanattack", "Titanic Vindicator", "Titanic Fluid", 10, false);
                    Adv.BuyItem("titanattack", 2149, req.Name);
                    break;

                case "Vindicator Titan's Helm":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.HuntMonster("titanattack", "Chaorrupted Bandit", "AntiTitan Supplies", 25, false);
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("titanattack", "Titanic Vindicator", "Titanic Fluid", 10, false);
                    Adv.BuyItem("titanattack", 2149, req.Name);
                    break;

                case "Titan Drakath's Morph":
                    Core.EquipClass(ClassType.Solo);
                    if (!StallHunt("titandrakath", "Titan Drakath", req.Name, 1, false, 60))
                        Core.Logger($"Gave up on Titan Drakath for {req.Name}, skipping it this run.");
                    break;

                case "Titan Paladin's Cloak":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.HuntMonster("titanattack", "Chaorrupted Bandit", "AntiTitan Supplies", 25, false);
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("titanattack", "Titanic Vindicator", "Titanic Fluid", 10, false);
                    Adv.BuyItem("titanattack", 2149, req.Name);
                    break;

                case "Vindicator Titan's Cloak":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.HuntMonster("titanattack", "Chaorrupted Bandit", "AntiTitan Supplies", 25, false);
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("titanattack", "Titanic Vindicator", "Titanic Fluid", 10, false);
                    Adv.BuyItem("titanattack", 2149, req.Name);
                    break;

                case "Chaorrupted AntiTitan Corps":
                    Core.EquipClass(ClassType.Farm);
                    Core.HuntMonster("titanattack", "AntiTitan Corps", req.Name, quant, false);
                    break;

                case "Titan Hunter":
                    Adv.BuyItem("artistalley", 729, req.Name);
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "68002",
            "Titanic Destroyer",
            "Mode: [select] only\nShould the bot buy \"Titanic Destroyer\" ?",
            false
        ),
        new Option<bool>(
            "68007",
            "Titanic Destroyer Blades",
            "Mode: [select] only\nShould the bot buy \"Titanic Destroyer Blades\" ?",
            false
        ),
        new Option<bool>(
            "68003",
            "Titanic Destroyer Helm",
            "Mode: [select] only\nShould the bot buy \"Titanic Destroyer Helm\" ?",
            false
        ),
        new Option<bool>(
            "68005",
            "Titanic Destroyer Tentacles",
            "Mode: [select] only\nShould the bot buy \"Titanic Destroyer Tentacles\" ?",
            false
        ),
        new Option<bool>(
            "71242",
            "Heroic Titan",
            "Mode: [select] only\nShould the bot buy \"Heroic Titan\" ?",
            false
        ),
        new Option<bool>(
            "71243",
            "Heroic Titan's Helm",
            "Mode: [select] only\nShould the bot buy \"Heroic Titan's Helm\" ?",
            false
        ),
        new Option<bool>(
            "71244",
            "Heroic Titan's Cape",
            "Mode: [select] only\nShould the bot buy \"Heroic Titan's Cape\" ?",
            false
        ),
        new Option<bool>(
            "71246",
            "Heroic Titan's Greatswords",
            "Mode: [select] only\nShould the bot buy \"Heroic Titan's Greatswords\" ?",
            false
        ),
        new Option<bool>(
            "68008",
            "Titan Drakath",
            "Mode: [select] only\nShould the bot buy \"Titan Drakath\" ?",
            false
        ),
        new Option<bool>(
            "68013",
            "Titan Drakath's Blades",
            "Mode: [select] only\nShould the bot buy \"Titan Drakath's Blades\" ?",
            false
        ),
        new Option<bool>(
            "68009",
            "Titan Drakath's Helm",
            "Mode: [select] only\nShould the bot buy \"Titan Drakath's Helm\" ?",
            false
        ),
        new Option<bool>(
            "68011",
            "Titan Drakath's Tentacles",
            "Mode: [select] only\nShould the bot buy \"Titan Drakath's Tentacles\" ?",
            false
        ),
        new Option<bool>(
            "71496",
            "AntiTitan Corps",
            "Mode: [select] only\nShould the bot buy \"AntiTitan Corps\" ?",
            false
        ),
    };
}
