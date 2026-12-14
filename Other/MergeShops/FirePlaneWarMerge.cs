/*
name: FirePlaneWarMerge
description: null
tags: null
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/Story/ShadowsOfWar/CoreSoW.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class FirePlaneWarMerge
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
    private static CoreSoW SoW
    {
        get => _SoW ??= new CoreSoW();
        set => _SoW = value;
    }
    private static CoreSoW _SoW;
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
        Core.SetOptions();

        BuyAllMerge();

        Core.SetOptions(false);
    }

    // Once Elemental Embers is given up, later merge items skip it this run
    private bool embersGivenUp = false;

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge("fireplanewar", 2006, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Elemental Embers":
                    if (embersGivenUp)
                    {
                        Core.Logger("Skipping Elemental Embers: already gave up on it this run.");
                        break;
                    }
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.RegisterQuests(8125, 8126);
                    // Explicit turn-in + stall guard (one re-register, then give up)
                    int lastEmbers = req.Temp ? Bot.TempInv.GetQuantity(req.Name) : Bot.Inventory.GetQuantity(req.Name);
                    var emberTimer = System.Diagnostics.Stopwatch.StartNew();
                    bool emberRetried = false;
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                    {
                        Core.KillMonster("fireplanewar", "r5", "Right", "*", "War Medal", 5, log: false);
                        Core.KillMonster("fireplanewar", "r5", "Right", "*", "Mega War Medal", 3, log: false);
                        foreach (int emberQuest in new[] { 8125, 8126 })
                            if (Bot.Quests.CanCompleteFullCheck(emberQuest))
                                Core.EnsureComplete(emberQuest);
                        Bot.Wait.ForPickup(req.ID);

                        int embers = req.Temp ? Bot.TempInv.GetQuantity(req.Name) : Bot.Inventory.GetQuantity(req.Name);
                        if (embers > lastEmbers)
                        {
                            lastEmbers = embers;
                            emberTimer.Restart();
                            emberRetried = false;
                            continue;
                        }
                        lastEmbers = embers;
                        if (emberTimer.Elapsed.TotalMinutes >= 3)
                        {
                            Core.Logger(
                                $"Elemental Embers stalled 3 min: Embers {embers}/{quant}, "
                                    + $"War Medal {Bot.TempInv.GetQuantity("War Medal")}, Mega War Medal {Bot.TempInv.GetQuantity("Mega War Medal")}, "
                                    + $"8125 InProgress={Bot.Quests.IsInProgress(8125)} CanComplete={Bot.Quests.CanCompleteFullCheck(8125)}, "
                                    + $"8126 InProgress={Bot.Quests.IsInProgress(8126)} CanComplete={Bot.Quests.CanCompleteFullCheck(8126)}"
                            );
                            if (emberRetried)
                            {
                                Core.Logger("Elemental Embers stalled twice in a row; giving up on this item.");
                                embersGivenUp = true;
                                break;
                            }
                            emberRetried = true;
                            Core.CancelRegisteredQuests();
                            Core.RegisterQuests(8125, 8126);
                            emberTimer.Restart();
                        }
                    }
                    Core.CancelRegisteredQuests();
                    break;

                case "Burnt Cinders":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Solo);
                    Core.RegisterQuests(8131);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                    {
                        Core.HuntMonster("fireplanewar", "ShadowClaw", "ShadowClaw Defeated", log: false);
                        Bot.Wait.ForPickup(req.ID);
                    }
                    Core.CancelRegisteredQuests();
                    break;

                case "Seared Ashes":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Solo);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                    {
                        Core.HuntMonster("fireplanewar", "ShadowFlame Phedra", req.Name, quant, isTemp: req.Temp, log: false);
                        Bot.Wait.ForPickup(req.ID);
                    }
                    break;

                case "ShadowFlame Flamberge":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                    {
                        Core.BuyItem("fireplanewar", 2007, req.Name, quant);
                        Bot.Wait.ForPickup(req.ID);
                    }
                    break;

                case "Refulgent Flamberge":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                    {
                        Core.HuntMonster("fireplanewar", "Shadowflame Soldier", req.Name, quant, isTemp: req.Temp, log: false);
                        Bot.Wait.ForPickup(req.ID);
                    }
                    break;

                case "ShadowFlame Great Harp":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                    {
                        Core.BuyItem("fireplanewar", 2007, req.Name, quant);
                        Bot.Wait.ForPickup(req.ID);
                    }
                    break;

                case "Vulcan Great Harp":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                    {
                        Core.HuntMonster("fireplanewar", "Shadefire Onslaught", req.Name, quant, isTemp: req.Temp, log: false);
                        Bot.Wait.ForPickup(req.ID);
                    }
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "60979",
            "Infernus Guardian",
            "Mode: [select] only\nShould the bot buy \"Infernus Guardian\" ?",
            false
        ),
        new Option<bool>(
            "60980",
            "Infernus Guardian's Helm",
            "Mode: [select] only\nShould the bot buy \"Infernus Guardian's Helm\" ?",
            false
        ),
        new Option<bool>(
            "60981",
            "Infernus Guardian's Wings",
            "Mode: [select] only\nShould the bot buy \"Infernus Guardian's Wings\" ?",
            false
        ),
        new Option<bool>(
            "60982",
            "Infernus Guardian's Mace",
            "Mode: [select] only\nShould the bot buy \"Infernus Guardian's Mace\" ?",
            false
        ),
        new Option<bool>(
            "61398",
            "Shadowflame Firebender",
            "Mode: [select] only\nShould the bot buy \"Shadowflame Firebender\" ?",
            false
        ),
        new Option<bool>(
            "61399",
            "ShadowFlame Firebender Morph",
            "Mode: [select] only\nShould the bot buy \"ShadowFlame Firebender Morph\" ?",
            false
        ),
        new Option<bool>(
            "61400",
            "ShadowFlame Firebender Guard",
            "Mode: [select] only\nShould the bot buy \"ShadowFlame Firebender Guard\" ?",
            false
        ),
        new Option<bool>(
            "61401",
            "Shadow of Malgor",
            "Mode: [select] only\nShould the bot buy \"Shadow of Malgor\" ?",
            false
        ),
        new Option<bool>(
            "61402",
            "ShadowFlame Firebender Tail",
            "Mode: [select] only\nShould the bot buy \"ShadowFlame Firebender Tail\" ?",
            false
        ),
        new Option<bool>(
            "61403",
            "ShadowFlame Firebender Daggers",
            "Mode: [select] only\nShould the bot buy \"ShadowFlame Firebender Daggers\" ?",
            false
        ),
        new Option<bool>(
            "61404",
            "ShadowFlame Firebender Claws",
            "Mode: [select] only\nShould the bot buy \"ShadowFlame Firebender Claws\" ?",
            false
        ),
        new Option<bool>(
            "61405",
            "ShadowFlame Firebender Blade",
            "Mode: [select] only\nShould the bot buy \"ShadowFlame Firebender Blade\" ?",
            false
        ),
        new Option<bool>(
            "61334",
            "Enchanted ShadowDrake's Lance",
            "Mode: [select] only\nShould the bot buy \"Enchanted ShadowDrake's Lance\" ?",
            false
        ),
        new Option<bool>(
            "61335",
            "Enchanted ShadowFlame Flamberge",
            "Mode: [select] only\nShould the bot buy \"Enchanted ShadowFlame Flamberge\" ?",
            false
        ),
        new Option<bool>(
            "61336",
            "Enchanted ShadowFlame Great Harp",
            "Mode: [select] only\nShould the bot buy \"Enchanted ShadowFlame Great Harp\" ?",
            false
        ),
        new Option<bool>(
            "61337",
            "Enchanted FireDrake's Lance",
            "Mode: [select] only\nShould the bot buy \"Enchanted FireDrake's Lance\" ?",
            false
        ),
        new Option<bool>(
            "61595",
            "Dual ShadowFlame Firebender Blades",
            "Mode: [select] only\nShould the bot buy \"Dual ShadowFlame Firebender Blades\" ?",
            false
        ),
    };
}
