/*
name: Nova Shrine Gifts Merge
description: This bot will farm the items belonging to the selected mode for the Nova Shrine Gifts Merge [2458] in /novashrine
tags: nova, shrine, gifts, merge, novashrine, star, light, destiny, celestial, paladin, winged, nightsky, cloak, lights, stella, empyrean, wings, tail, empyreans, claws, reaver, reavers
*/
//cs_include Scripts/Chaos/AscendedDrakathGear.cs
//cs_include Scripts/Chaos/DrakathsArmor.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreDailies.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/Evil/NSoD/CoreNSOD.cs
//cs_include Scripts/Evil/SDKA/CoreSDKA.cs
//cs_include Scripts/Evil/SepulchuresOriginalHelm.cs
//cs_include Scripts/Good/BLoD/CoreBLOD.cs
//cs_include Scripts/Good/BLoD/1SanctifiedLightofDestiny.cs
//cs_include Scripts/Good/BLoD/2UltimateBlindingLightofDestiny.cs
//cs_include Scripts/Hollowborn/CoreHollowborn.cs
//cs_include Scripts/Hollowborn/HollowbornPaladin/CoreHollowbornPaladin.cs
//cs_include Scripts/Nation/CoreNation.cs
//cs_include Scripts/Nation/Various/DragonBlade[mem].cs
//cs_include Scripts/Nation/Various/PurifiedClaymoreOfDestiny.cs
//cs_include Scripts/Nation/Various/TarosManslayer.cs
//cs_include Scripts/Nation/Various/VoidPaladin.cs
//cs_include Scripts/Other/Classes/Necromancer.cs
//cs_include Scripts/Other/Materials/DarknessShard.cs
//cs_include Scripts/Other/MergeShops/DreadspaceReplicatorMerge.cs
//cs_include Scripts/Other/Weapons/CyseroItemUpgradeQuests.cs
//cs_include Scripts/Other/Weapons/ObsidianLightofDestiny.cs
//cs_include Scripts/Story/Artixpointe.cs
//cs_include Scripts/Story/BattleUnder.cs
//cs_include Scripts/Story/Doomwood/CoreDoomwood.cs
//cs_include Scripts/Story/DragonsOfYokai/CoreDOY.cs
//cs_include Scripts/Story/LordsofChaos/Core13LoC.cs
//cs_include Scripts/Story/Summer2015AdventureMap/CoreSummer.cs
//cs_include Scripts/Story/ThroneofDarkness/CoreToD.cs
//cs_include Scripts/Story/TowerOfDoom.cs
//cs_include Scripts/ShadowsOfWar/CoreSoWMats.cs
//cs_include Scripts/Story/ShadowsOfWar/CoreSoW.cs
//cs_include Scripts/ShadowsOfWar/MergeShops/StreamwarMerge.cs

using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class NovaShrineGiftsMerge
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

    private static AscendedDrakathGear ADG
    {
        get => _ADG ??= new AscendedDrakathGear();
        set => _ADG = value;
    }
    private static AscendedDrakathGear _ADG;
    private static DreadspaceReplicatorMerge DRM
    {
        get => _DRM ??= new DreadspaceReplicatorMerge();
        set => _DRM = value;
    }
    private static DreadspaceReplicatorMerge _DRM;
    private static VoidPaladin VP
    {
        get => _VP ??= new VoidPaladin();
        set => _VP = value;
    }
    private static VoidPaladin _VP;
    private static CyseroItemUpgrade CIU
    {
        get => _CIU ??= new CyseroItemUpgrade();
        set => _CIU = value;
    }
    private static CyseroItemUpgrade _CIU;
    private static CoreHollowbornPaladin CHP
    {
        get => _CHP ??= new CoreHollowbornPaladin();
        set => _CHP = value;
    }
    private static CoreHollowbornPaladin _CHP;
    private static ObsidianLightofDestiny ObsidianLightofDestiny
    {
        get => _ObsidianLightofDestiny ??= new ObsidianLightofDestiny();
        set => _ObsidianLightofDestiny = value;
    }
    private static ObsidianLightofDestiny _ObsidianLightofDestiny;
    private static UltimateBLoD UltimateBLoD
    {
        get => _UltimateBLoD ??= new UltimateBLoD();
        set => _UltimateBLoD = value;
    }
    private static UltimateBLoD _UltimateBLoD;
    private static SanctifiedLightofDestiny SanctifiedLightofDestiny
    {
        get => _SanctifiedLightofDestiny ??= new SanctifiedLightofDestiny();
        set => _SanctifiedLightofDestiny = value;
    }
    private static SanctifiedLightofDestiny _SanctifiedLightofDestiny;
    private static DragonBladeofNulgath DBoN
    {
        get => _DBoN ??= new DragonBladeofNulgath();
        set => _DBoN = value;
    }
    private static DragonBladeofNulgath _DBoN;
    private static CoreBLOD BLOD
    {
        get => _BLOD ??= new CoreBLOD();
        set => _BLOD = value;
    }
    private static CoreBLOD _BLOD;
    private static CoreDOY CoreDOY
    {
        get => _CoreDOY ??= new CoreDOY();
        set => _CoreDOY = value;
    }
    private static CoreDOY _CoreDOY;
    private static StreamwarMerge StreamwarMerge
    {
        get => _StreamwarMerge ??= new StreamwarMerge();
        set => _StreamwarMerge = value;
    }
    private static StreamwarMerge _StreamwarMerge;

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
                "Star Piece",
                "Ascended Light of Destiny",
                "Blackhole Light of Dread Space",
                "Void Light of Destiny",
                "Polished Blinding Light of Destiny",
                "Hollowborn Shadow of Fate",
                "Obsidian Light of Destiny",
                "Ultimate Blinding Light of Destiny",
                "Sanctified Light of Destiny",
                "DragonBlade of Nulgath",
                "Star of the Empyrean",
                "ArchPaladin Armor",
                "Blinding Aura",
                "Cosmic Stardust",
                "Nova Empyrean Tail",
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
        CoreDOY.NovaShrine();
        //Only edit the map and shopID here
        Adv.MergeItemisinShopExceptions =
       [
            "Green Dragon Slayer's Halberd"
       ];
        Adv.StartBuyAllMerge("novashrine", 2458, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Star Piece":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.KillMonster("starfield", "r3", "bottom", "*", req.Name, quant, req.Temp, log: false);
                    break;

                case "Ascended Light of Destiny":
                    ADG.AscendedGear("Ascended Light of Destiny");

                    break;

                case "Blackhole Light of Dread Space":
                    DRM.BuyAllMerge(req.Name);
                    break;

                case "Void Light of Destiny":
                    VP.Sacrifice();
                    break;

                case "Polished Blinding Light of Destiny":
                    CIU.GetPolishedBLoD();
                    break;

                case "Hollowborn Shadow of Fate":
                    CHP.HBShadowOfFate();
                    break;

                case "Obsidian Light of Destiny":
                    ObsidianLightofDestiny.Axe();
                    break;

                case "Ultimate Blinding Light of Destiny":
                    UltimateBLoD.UltimateBlindingLightofDestiny();
                    break;

                case "Sanctified Light of Destiny":
                    SanctifiedLightofDestiny.GetSanctifiedLightofDestiny();
                    break;

                case "DragonBlade of Nulgath":
                case "Dark Dragon Slayer's Halberd":
                    if (!Bot.Player.IsMember)
                        StreamwarMerge.BuyAllMerge("Dark Dragon Slayer's Halberd");
                    else
                        DBoN.GetDragonBlade(true);

                    Core.BuyItem(
                        "novashrine",
                        2458,
                        "Star Light of Destiny",
                        1,
                        !Bot.Player.IsMember ? 13334 : 13333
                    );
                    break;

                case "Star of the Empyrean":
                    Core.Logger(
                        $"Cannot Obtain {req.Name} as its from an \"Ultra\", and Skua cannot do ultras. Please Wait until InsertCreates/adds this ultra to his Bot Collecetion (and update grim li to 1.5.2 for the newest handler)"
                    );

                    break;

                case "ArchPaladin Armor":
                    Adv.BuyItem("darkthronehub", 1303, req.Name);
                    break;

                case "Blinding Aura":
                    BLOD.BlindingAura(quant);
                    break;

                case "Cosmic Stardust":
                case "Nova Empyrean Tail":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Solo);
                    Core.RegisterQuests(9802);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        // Boss loop with a time cap and remembered give-up.
                        if (!StallHunt("novashrine", "Nova Empyrean", req.Name, quant, req.Temp, 45))
                            break;
                    }
                    Core.CancelRegisteredQuests();
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "86372",
            "Star Light of Destiny",
            "Mode: [select] only\nShould the bot buy \"Star Light of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "86846",
            "Celestial Paladin",
            "Mode: [select] only\nShould the bot buy \"Celestial Paladin\" ?",
            false
        ),
        new Option<bool>(
            "86847",
            "Celestial Paladin Winged Helm",
            "Mode: [select] only\nShould the bot buy \"Celestial Paladin Winged Helm\" ?",
            false
        ),
        new Option<bool>(
            "86848",
            "Celestial Paladin Helmet",
            "Mode: [select] only\nShould the bot buy \"Celestial Paladin Helmet\" ?",
            false
        ),
        new Option<bool>(
            "86849",
            "Celestial Nightsky Cloak",
            "Mode: [select] only\nShould the bot buy \"Celestial Nightsky Cloak\" ?",
            false
        ),
        new Option<bool>(
            "86916",
            "Star Lights of Destiny",
            "Mode: [select] only\nShould the bot buy \"Star Lights of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "82857",
            "Stella Empyrean Axe",
            "Mode: [select] only\nShould the bot buy \"Stella Empyrean Axe\" ?",
            false
        ),
        new Option<bool>(
            "82858",
            "Stella Empyrean Axes",
            "Mode: [select] only\nShould the bot buy \"Stella Empyrean Axes\" ?",
            false
        ),
        new Option<bool>(
            "86854",
            "Nova Empyrean Wings",
            "Mode: [select] only\nShould the bot buy \"Nova Empyrean Wings\" ?",
            false
        ),
        new Option<bool>(
            "86855",
            "Nova Empyrean Wings and Tail",
            "Mode: [select] only\nShould the bot buy \"Nova Empyrean Wings and Tail\" ?",
            false
        ),
        new Option<bool>(
            "86858",
            "Nova Empyrean's Claws",
            "Mode: [select] only\nShould the bot buy \"Nova Empyrean's Claws\" ?",
            false
        ),
        new Option<bool>(
            "87394",
            "Star Light of the Empyrean",
            "Mode: [select] only\nShould the bot buy \"Star Light of the Empyrean\" ?",
            false
        ),
        new Option<bool>(
            "87395",
            "Star Lights of the Empyrean",
            "Mode: [select] only\nShould the bot buy \"Star Lights of the Empyrean\" ?",
            false
        ),
        new Option<bool>(
            "82861",
            "Stella Empyrean Reaver",
            "Mode: [select] only\nShould the bot buy \"Stella Empyrean Reaver\" ?",
            false
        ),
        new Option<bool>(
            "82862",
            "Stella Empyrean Reavers",
            "Mode: [select] only\nShould the bot buy \"Stella Empyrean Reavers\" ?",
            false
        ),
    };
}
