/*
name: The Shop That Never Was Merge
description: Farms The Shop That Never Was Merge [2840] in /possibility.
tags: possibility, merge, the, shop, that, never, was, new year, seasonal
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class TheShopThatNeverWasShop
{
    private IScriptInterface Bot => IScriptInterface.Instance;
    private CoreBots Core => CoreBots.Instance;
    private static CoreFarms Farm { get => _Farm ??= new CoreFarms(); set => _Farm = value; }
    private static CoreFarms _Farm;
    private static CoreAdvanced Adv { get => _Adv ??= new CoreAdvanced(); set => _Adv = value; }
    private static CoreAdvanced _Adv;
    private static CoreAdvanced sAdv { get => _sAdv ??= new CoreAdvanced(); set => _sAdv = value; }
    private static CoreAdvanced _sAdv;

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;
    private bool dontStopMissingIng = false;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange([
            "Calladus Anomaly",
            "Pure Aeternus Phaser",
            "Pure Aeternus Phasers",
            "Pure Historia Phaser",
            "Pure Historia Phasers",
            "Pure Praeteritum Phaser",
            "Pure Praeteritum Phasers",
            "Pure Reliquum Phaser",
            "Pure Reliquum Phasers",
        ]);
        Core.SetOptions();
        BuyAllMerge();
        Core.SetOptions(false);
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        Adv.StartBuyAllMerge("possibility", 2840, findIngredients, buyOnlyThis, buyMode: buyMode);

        void findIngredients()
        {
            ItemBase req = Adv.externalItem;
            int quant = Adv.externalQuant;
            if (req == null)
                return;

            switch (req.Name)
            {
                case "Calladus Anomaly":
                    Core.FarmingLogger(req.Name, quant);
                    // Name and type (temp or not) of the required drop come from the quest itself
                    ItemBase? remnant = Core.EnsureLoad(11011)?.Requirements?.FirstOrDefault();
                    if (remnant == null)
                    {
                        Core.Logger("Could not load the requirements of quest 11011.");
                        break;
                    }

                    Core.EquipClass(ClassType.Solo);
                    Core.RegisterQuests(11011);
                    try
                    {
                        while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                        {
                            Core.HuntMonster("possibility", "Calladus, Dragon Master", remnant.Name, remnant.Quantity, remnant.Temp);
                            Bot.Wait.ForPickup(req.Name);
                        }
                    }
                    finally
                    {
                        Core.CancelRegisteredQuests();
                    }
                    break;
                case "Pure Aeternus Phaser":
                case "Pure Aeternus Phasers":
                case "Pure Historia Phaser":
                case "Pure Historia Phasers":
                case "Pure Praeteritum Phaser":
                case "Pure Praeteritum Phasers":
                case "Pure Reliquum Phaser":
                case "Pure Reliquum Phasers":
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("possibility", "Calladus, Dragon Master", req.Name, quant, req.Temp);
                    break;
                default:
                    bool shouldStop = !Adv.matsOnly || !dontStopMissingIng;
                    Core.Logger($"The bot hasn't been taught how to get {req.Name}.", messageBox: shouldStop, stopBot: shouldStop);
                    break;
            }
        }
    }

    public List<IOption> Select =
    [
        new Option<bool>("103937", "Renegade Timebreaker", "Mode: [select] only\nShould the bot buy \"Renegade Timebreaker\" ?", false),
        new Option<bool>("106320", "True Praeteritum Phasers", "Mode: [select] only\nShould the bot buy \"True Praeteritum Phasers\" ?", false),
        new Option<bool>("106322", "True Reliquum Phasers", "Mode: [select] only\nShould the bot buy \"True Reliquum Phasers\" ?", false),
        new Option<bool>("106324", "True Historia Phasers", "Mode: [select] only\nShould the bot buy \"True Historia Phasers\" ?", false),
        new Option<bool>("106326", "True Aeternus Phasers", "Mode: [select] only\nShould the bot buy \"True Aeternus Phasers\" ?", false),
        new Option<bool>("103938", "Renegade Timebreaker Halo", "Mode: [select] only\nShould the bot buy \"Renegade Timebreaker Halo\" ?", false),
        new Option<bool>("103939", "Renegade Timebreaker Halation", "Mode: [select] only\nShould the bot buy \"Renegade Timebreaker Halation\" ?", false),
        new Option<bool>("106325", "True Aeternus Phaser", "Mode: [select] only\nShould the bot buy \"True Aeternus Phaser\" ?", false),
        new Option<bool>("106319", "True Praeteritum Phaser", "Mode: [select] only\nShould the bot buy \"True Praeteritum Phaser\" ?", false),
        new Option<bool>("106323", "True Historia Phaser", "Mode: [select] only\nShould the bot buy \"True Historia Phaser\" ?", false),
        new Option<bool>("106321", "True Reliquum Phaser", "Mode: [select] only\nShould the bot buy \"True Reliquum Phaser\" ?", false),
    ];
}
