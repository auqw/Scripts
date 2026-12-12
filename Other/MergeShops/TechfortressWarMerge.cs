/*
name: TechfortressWarMerge
description: null
tags: null
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/CoreDailies.cs
//cs_include Scripts/Good/BLoD/CoreBLOD.cs
//cs_include Scripts/Story/BattleUnder.cs
//cs_include Scripts/Story/Doomwood/CoreDoomwood.cs
//cs_include Scripts/Other/Weapons/PinkBladeofDestruction.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class TechfortressWarMerge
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

    private static PinkBladeOfDestruciton PBOD
    {
        get => _PBOD ??= new PinkBladeOfDestruciton();
        set => _PBOD = value;
    }
    private static PinkBladeOfDestruciton _PBOD;
    private static CoreDailies Dailies
    {
        get => _Dailies ??= new CoreDailies();
        set => _Dailies = value;
    }
    private static CoreDailies _Dailies;
    private static CoreBLOD BLOD
    {
        get => _BLOD ??= new CoreBLOD();
        set => _BLOD = value;
    }
    private static CoreBLOD _BLOD;

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;

    // [Can Change] This should only be changed by the author.
    //              If true, it will not stop the script if the default case triggers and the user chose to only get mats
    private bool dontStopMissingIng = false;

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

    public void ScriptMain(IScriptInterface bot)
    {
        Core.SetOptions();

        BuyAllMerge();

        Core.SetOptions(false);
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge("techfortress", 1902, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Deadtech War Medal":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    if (GivenUp.Contains(req.Name))
                    {
                        Core.Logger($"TechfortressWar: skipping {req.Name}, gave up on it earlier this run.");
                        break;
                    }
                    Core.RegisterQuests(7638, 7638, 7639, 7641);
                    var medalSince = System.Diagnostics.Stopwatch.StartNew();
                    int lastMedal = req.Temp ? Bot.TempInv.GetQuantity(req.Name) : Bot.Inventory.GetQuantity(req.Name);
                    int medalStalls = 0;
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        Core.KillMonster("techfortress", "Enter", "Spawn", "*", log: false);
                        // No-progress recovery and give-up
                        // Item-less KillMonster returns at once when nothing is there to attack: count medals, 10 min without a new one = stall.
                        int medals = req.Temp ? Bot.TempInv.GetQuantity(req.Name) : Bot.Inventory.GetQuantity(req.Name);
                        if (medals > lastMedal)
                        {
                            lastMedal = medals;
                            medalStalls = 0;
                            medalSince.Restart();
                            continue;
                        }
                        if (medalSince.Elapsed < TimeSpan.FromMinutes(10))
                            continue;
                        Core.Logger($"TechfortressWar: no new {req.Name} for 10 min ({medals}/{quant}). Map {Bot.Map.Name} cell {Bot.Player.Cell}, monsters here {Bot.Monsters.CurrentMonsters.Count}");
                        if (++medalStalls >= 2)
                        {
                            Core.Logger($"TechfortressWar: {req.Name} still stalled after a rejoin. Giving up on it this run.");
                            GivenUp.Add(req.Name);
                            break;
                        }
                        Core.Join("whitemap");
                        Core.Join("techfortress");
                        medalSince.Restart();
                    }
                    Core.CancelRegisteredQuests();
                    break;

                case "Pink Blade of Destruction":
                    PBOD.GetPBoD();
                    break;

                case "Unicorn Essence":
                    Core.EquipClass(ClassType.Solo);
                    if (!StallHunt("undergroundlabb", "Ultra Brutalcorn", req.Name, quant, false, 45))
                        Core.Logger($"TechfortressWar: gave up on Ultra Brutalcorn for {req.Name} this run.");
                    break;

                case "Silver":
                    Dailies.MineCrafting(new[] { "Silver" }, quant);
                    break;

                case "Spirit Orb":
                    BLOD.SpiritOrb(quant);
                    break;

                case "Loyal Spirit Orb":
                    BLOD.LoyalSpiritOrb(quant);
                    break;

                case "Blinding Aura":
                    BLOD.BlindingAura(quant);
                    break;

                case "Sanctified Silver of Destiny":
                    BLOD.UpgradeMetal(MineCraftingMetalsEnum.Silver);
                    break;

                case "Brilliant Aura":
                    BLOD.BrilliantAura(quant);
                    break;

                case "Shard of An Orb":
                    Core.FarmingLogger(req.Name, quant);
                    BLOD.BlindingLightOfDestiny(BLODMethod.Fewest_Hours);

                    Core.EquipClass(ClassType.Solo);
                    if (GivenUp.Contains(req.Name))
                    {
                        Core.Logger($"TechfortressWar: skipping {req.Name}, gave up on it earlier this run.");
                        break;
                    }
                    Core.RegisterQuests(7654);
                    var shardSince = System.Diagnostics.Stopwatch.StartNew();
                    int lastShard = Bot.Inventory.GetQuantity(req.Name);
                    int shardStalls = 0;
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        //More then one item of the same name as drop btoh temp and non-temp.
                        // Capped Fluffy loop
                        int fluffyTries = 0;
                        while (!Bot.ShouldExit && !Core.CheckInventory(55903, 10) && fluffyTries < 60)
                        {
                            Core.KillMonster("dflesson", "r12", "Right", "Fluffy the Dracolich", log: false);
                            fluffyTries++;
                        }
                        if (!Core.CheckInventory(55903, 10))
                            Core.Logger($"TechfortressWar: item 55903 still missing after {fluffyTries} Fluffy kill attempts. Map {Bot.Map.Name} cell {Bot.Player.Cell}, monsters here {Bot.Monsters.CurrentMonsters.Count}");
                            
                        // Capped Bracer and Tog Claw loops (stock KillMonster with an item never returns if it stops dropping)
                        Core.AddDrop("Fire Elemental's Bracer", "Tog Claw");
                        int bracerTries = 0;
                        while (!Bot.ShouldExit && !Core.CheckInventory("Fire Elemental's Bracer", 5) && bracerTries < 60)
                        {
                            Core.KillMonster("dflesson", "r3", "Right", "Fire Elemental", log: false);
                            bracerTries++;
                        }
                        int clawTries = 0;
                        while (!Bot.ShouldExit && !Core.CheckInventory("Tog Claw", 5) && clawTries < 60)
                        {
                            Core.KillMonster("dflesson", "r6", "Right", "Tog", log: false);
                            clawTries++;
                        }
                        if (!Core.CheckInventory("Fire Elemental's Bracer", 5) || !Core.CheckInventory("Tog Claw", 5))
                            Core.Logger($"TechfortressWar: Bracer {Bot.Inventory.GetQuantity("Fire Elemental's Bracer")}/5 after {bracerTries} kills, Tog Claw {Bot.Inventory.GetQuantity("Tog Claw")}/5 after {clawTries} kills. Map {Bot.Map.Name} cell {Bot.Player.Cell}");
                        Bot.Wait.ForPickup(req.Name);
                        // No-progress recovery and give-up
                        int shards = Bot.Inventory.GetQuantity(req.Name);
                        if (shards > lastShard)
                        {
                            lastShard = shards;
                            shardStalls = 0;
                            shardSince.Restart();
                            continue;
                        }
                        if (shardSince.Elapsed < TimeSpan.FromMinutes(10))
                            continue;
                        Core.Logger($"TechfortressWar: no new {req.Name} for 10 min ({shards}/{quant}). Map {Bot.Map.Name} cell {Bot.Player.Cell}, monsters here {Bot.Monsters.CurrentMonsters.Count}");
                        if (++shardStalls >= 2)
                        {
                            Core.Logger($"TechfortressWar: {req.Name} still stalled after a rejoin. Giving up on it this run.");
                            GivenUp.Add(req.Name);
                            break;
                        }
                        Core.Join("whitemap");
                        Core.Join("dflesson");
                        shardSince.Restart();
                    }
                    Core.CancelRegisteredQuests();
                    break;

                case "Purified Undead Dragon Essence":
                    Core.FarmingLogger(req.Name, quant);
                    Core.RegisterQuests(7655, 7291);
                    Core.AddDrop("Rainbow Moonstone");
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        if (!Core.CheckInventory("Rainbow Moonstone", 5))
                        {
                            Core.EquipClass(ClassType.Farm);
                            while (!Bot.ShouldExit && !Core.CheckInventory("Rainbow Moonstone", 5))
                            {
                                Core.HuntMonster("earthstorm", "Diamond Golem", "Chip of Diamond");
                                Core.HuntMonster("earthstorm", "Emerald Golem", "Chip of Emerald");
                                Core.HuntMonster("earthstorm", "Ruby Golem", "Chip of Ruby");
                                Core.HuntMonster("earthstorm", "Sapphire Golem", "Chip of Sapphire");

                                Bot.Wait.ForPickup("Rainbow Moonstone");
                            }
                        }
                        Core.EquipClass(ClassType.Solo);
                        Core.KillMonster("doomwood", "r10", "Right", "Undead Paladin", "Purification Orb", 10, isTemp: false);
                        // KillMonster("desolich","r3","Left",...) sat in Enter and never attacked; HuntMonster finds the real cell.
                        Core.HuntMonster("desolich", "Desolich", "Desolich's Dark Horn", 3, isTemp: false);
                        Bot.Wait.ForPickup(req.Name);
                    }
                    Core.CancelRegisteredQuests();
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "55484",
            "Deadtech Necromancer",
            "Mode: [select] only\nShould the bot buy \"Deadtech Necromancer\" ?",
            false
        ),
        new Option<bool>(
            "55485",
            "Deadtech Necromancer Hood",
            "Mode: [select] only\nShould the bot buy \"Deadtech Necromancer Hood\" ?",
            false
        ),
        new Option<bool>(
            "55486",
            "Deadtech Necromancer Masked Hood",
            "Mode: [select] only\nShould the bot buy \"Deadtech Necromancer Masked Hood\" ?",
            false
        ),
        new Option<bool>(
            "55487",
            "Deadtech Necromancer Skull Hood",
            "Mode: [select] only\nShould the bot buy \"Deadtech Necromancer Skull Hood\" ?",
            false
        ),
        new Option<bool>(
            "55488",
            "Deadtech Necromancer Tech Hood",
            "Mode: [select] only\nShould the bot buy \"Deadtech Necromancer Tech Hood\" ?",
            false
        ),
        new Option<bool>(
            "55490",
            "Deadtech Necromancer Skeleton Arms",
            "Mode: [select] only\nShould the bot buy \"Deadtech Necromancer Skeleton Arms\" ?",
            false
        ),
        new Option<bool>(
            "55491",
            "Deadtech Necromancer Hatchet",
            "Mode: [select] only\nShould the bot buy \"Deadtech Necromancer Hatchet\" ?",
            false
        ),
        new Option<bool>(
            "55492",
            "Deadtech Necromancer Staff",
            "Mode: [select] only\nShould the bot buy \"Deadtech Necromancer Staff\" ?",
            false
        ),
        new Option<bool>(
            "55493",
            "Deadtech Lich",
            "Mode: [select] only\nShould the bot buy \"Deadtech Lich\" ?",
            false
        ),
        new Option<bool>(
            "55494",
            "Deadtech Lich Hood",
            "Mode: [select] only\nShould the bot buy \"Deadtech Lich Hood\" ?",
            false
        ),
        new Option<bool>(
            "55495",
            "Deadtech Lich Masked Hood",
            "Mode: [select] only\nShould the bot buy \"Deadtech Lich Masked Hood\" ?",
            false
        ),
        new Option<bool>(
            "55496",
            "Deadtech Lich Skull Hood",
            "Mode: [select] only\nShould the bot buy \"Deadtech Lich Skull Hood\" ?",
            false
        ),
        new Option<bool>(
            "55497",
            "Deadtech Lich Borg Hood",
            "Mode: [select] only\nShould the bot buy \"Deadtech Lich Borg Hood\" ?",
            false
        ),
        new Option<bool>(
            "55498",
            "Deadtech Lich Hatchet",
            "Mode: [select] only\nShould the bot buy \"Deadtech Lich Hatchet\" ?",
            false
        ),
        new Option<bool>(
            "55499",
            "Deadtech Lich Staff",
            "Mode: [select] only\nShould the bot buy \"Deadtech Lich Staff\" ?",
            false
        ),
        new Option<bool>(
            "55897",
            "Mechanized Armblades",
            "Mode: [select] only\nShould the bot buy \"Mechanized Armblades\" ?",
            false
        ),
        new Option<bool>(
            "55885",
            "Uni-Blade of Destruction",
            "Mode: [select] only\nShould the bot buy \"Uni-Blade of Destruction\" ?",
            false
        ),
        new Option<bool>(
            "55886",
            "Rainbow Uni-Blade of Destruction",
            "Mode: [select] only\nShould the bot buy \"Rainbow Uni-Blade of Destruction\" ?",
            false
        ),
        new Option<bool>(
            "55889",
            "Ultimate Blinding Light of Destiny",
            "Mode: [select] only\nShould the bot buy \"Ultimate Blinding Light of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "55893",
            "Ultimate Twin Blades of Destiny",
            "Mode: [select] only\nShould the bot buy \"Ultimate Twin Blades of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "55892",
            "Ultimate DragonStaff of Destiny",
            "Mode: [select] only\nShould the bot buy \"Ultimate DragonStaff of Destiny\" ?",
            false
        ),
    };
}
