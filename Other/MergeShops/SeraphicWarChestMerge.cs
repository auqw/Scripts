/*
name: Seraphic War Chest Merge
description: This bot will farm the items belonging to the selected mode for the Seraphic War Chest Merge [1573] in /seraphicwardage
tags: seraphic, war, chest, merge, seraphicwardage, ada, statue, laken, blood, legion, warrior, undead, seraph, seraphs, lakens, personal, paladin
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/Story/Legion/SeraphicWar.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class SeraphicWarChestMerge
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

    private static SeraphicWar_Story SW
    {
        get => _SW ??= new SeraphicWar_Story();
        set => _SW = value;
    }
    private static SeraphicWar_Story _SW;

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
                "Blood Token",
                "Dark Token",
                "Seraphic Paladin Shield",
                "Seraphic Paladin Wings",
            }
        );
        Core.SetOptions();

        BuyAllMerge();
        Core.SetOptions(false);
    }

    // The stock farm loops here are `while (!CheckInventory(item)) KillMonster(cell, "*")` with no limit.
    // KillMonster returns at once when there is nothing to attack so the loop can spin silently.
    // Now: progress is the item count; after 10 min
    // without a new one the state is logged and the map rejoined once; a second stall gives up on the
    // item for the rest of the run.
    private readonly System.Collections.Generic.HashSet<string> GivenUp = new();

    private void LogStallState(string why, string item, int have, int quant)
    {
        Core.Logger(
            $"Seraphic: {why}. Map {Bot.Map.Name} cell {Bot.Player.Cell}, monsters here {Bot.Monsters.CurrentMonsters.Count}, "
                + $"{item} {have}/{quant}, in combat {Bot.Player.InCombat}"
        );
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        SW.SeraphicWar_Questline();
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge(
            "seraphicwardage",
            1573,
            findIngredients,
            buyOnlyThis,
            buyMode: buyMode
        );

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

                case "Blood Token":
                    if (GivenUp.Contains(req.Name))
                    {
                        Core.Logger("Seraphic: skipping " + req.Name + ", gave up on it earlier this run.");
                        break;
                    }
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.RegisterQuests(6246, 6247);
                    var sinceProgressLaken = System.Diagnostics.Stopwatch.StartNew();
                    int lastHaveLaken = req.Temp ? Bot.TempInv.GetQuantity(req.Name) : Bot.Inventory.GetQuantity(req.Name);
                    int stallsLaken = 0;
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        Core.KillMonster("seraphicwarlaken", "Enter", "Spawn", "*", log: false);
                        Bot.Wait.ForPickup(req.Name);
                        // No-progress recovery and give-up
                        int haveLaken = req.Temp ? Bot.TempInv.GetQuantity(req.Name) : Bot.Inventory.GetQuantity(req.Name);
                        if (haveLaken > lastHaveLaken)
                        {
                            lastHaveLaken = haveLaken;
                            stallsLaken = 0;
                            sinceProgressLaken.Restart();
                            continue;
                        }
                        if (sinceProgressLaken.Elapsed < TimeSpan.FromMinutes(10))
                            continue;
                        LogStallState($"no new {req.Name} for 10 min", req.Name, haveLaken, quant);
                        if (++stallsLaken >= 2)
                        {
                            Core.Logger($"Seraphic: {req.Name} still stalled after a rejoin. Giving up on it this run.");
                            GivenUp.Add(req.Name);
                            break;
                        }
                        Core.Join("whitemap");
                        Core.Join("seraphicwarlaken");
                        sinceProgressLaken.Restart();
                    }
                    Core.CancelRegisteredQuests();
                    break;

                case "Dark Token":
                    if (GivenUp.Contains(req.Name))
                    {
                        Core.Logger("Seraphic: skipping " + req.Name + ", gave up on it earlier this run.");
                        break;
                    }
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.RegisterQuests(6248, 6249);
                    var sinceProgressDage = System.Diagnostics.Stopwatch.StartNew();
                    int lastHaveDage = req.Temp ? Bot.TempInv.GetQuantity(req.Name) : Bot.Inventory.GetQuantity(req.Name);
                    int stallsDage = 0;
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        Core.KillMonster("seraphicwardage", "Enter", "Spawn", "*", log: false);
                        Bot.Wait.ForPickup(req.Name);
                        // No-progress recovery and give-up
                        int haveDage = req.Temp ? Bot.TempInv.GetQuantity(req.Name) : Bot.Inventory.GetQuantity(req.Name);
                        if (haveDage > lastHaveDage)
                        {
                            lastHaveDage = haveDage;
                            stallsDage = 0;
                            sinceProgressDage.Restart();
                            continue;
                        }
                        if (sinceProgressDage.Elapsed < TimeSpan.FromMinutes(10))
                            continue;
                        LogStallState($"no new {req.Name} for 10 min", req.Name, haveDage, quant);
                        if (++stallsDage >= 2)
                        {
                            Core.Logger($"Seraphic: {req.Name} still stalled after a rejoin. Giving up on it this run.");
                            GivenUp.Add(req.Name);
                            break;
                        }
                        Core.Join("whitemap");
                        Core.Join("seraphicwardage");
                        sinceProgressDage.Restart();
                    }
                    Core.CancelRegisteredQuests();
                    break;

                case "Seraphic Paladin Shield":
                case "Seraphic Paladin Wings":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("seraphicwardage", "Supercharged Laken", req.Name, quant, false, false);
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "43235",
            "Ada Statue",
            "Mode: [select] only\nShould the bot buy \"Ada Statue\" ?",
            false
        ),
        new Option<bool>(
            "43236",
            "Laken Statue",
            "Mode: [select] only\nShould the bot buy \"Laken Statue\" ?",
            false
        ),
        new Option<bool>(
            "43252",
            "Blood Legion Warrior",
            "Mode: [select] only\nShould the bot buy \"Blood Legion Warrior\" ?",
            false
        ),
        new Option<bool>(
            "43253",
            "Blood Legion Helmet",
            "Mode: [select] only\nShould the bot buy \"Blood Legion Helmet\" ?",
            false
        ),
        new Option<bool>(
            "43256",
            "Undead Seraph Warrior",
            "Mode: [select] only\nShould the bot buy \"Undead Seraph Warrior\" ?",
            false
        ),
        new Option<bool>(
            "43258",
            "Undead Seraph's Helm",
            "Mode: [select] only\nShould the bot buy \"Undead Seraph's Helm\" ?",
            false
        ),
        new Option<bool>(
            "43211",
            "Laken's Personal Armor",
            "Mode: [select] only\nShould the bot buy \"Laken's Personal Armor\" ?",
            false
        ),
        new Option<bool>(
            "43273",
            "Laken the Seraphic Paladin",
            "Mode: [select] only\nShould the bot buy \"Laken the Seraphic Paladin\" ?",
            false
        ),
    };
}
