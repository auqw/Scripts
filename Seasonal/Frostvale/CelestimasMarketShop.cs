/*
name: Celestimas Market Merge
description: Farms the Celestimas Market Merge [2818] in /dragonfrostval.
tags: dragonfrostval, merge, celestimas, market, merge
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/Seasonal/Frostvale/Story/CoreFrostvale.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class CelestimasMarketShop
{
    private IScriptInterface Bot => IScriptInterface.Instance;
    private CoreBots Core => CoreBots.Instance;
    private static CoreFarms Farm { get => _Farm ??= new CoreFarms(); set => _Farm = value; }
    private static CoreFarms _Farm;
    private static CoreAdvanced Adv { get => _Adv ??= new CoreAdvanced(); set => _Adv = value; }
    private static CoreAdvanced _Adv;
    private static CoreAdvanced sAdv { get => _sAdv ??= new CoreAdvanced(); set => _sAdv = value; }
    private static CoreAdvanced _sAdv;
	private static CoreFrostvale Frost{ get => _Frost ??= new CoreFrostvale(); set => _Frost = value; }
    private static CoreFrostvale _Frost;

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;
    private bool dontStopMissingIng = false;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange([
            "Black Ice Dragonslayer Armet",
            "Black Ice Dragonslayer Helm",
            "Netherfell Dragonsbane",
        ]);
        Core.SetOptions();
        BuyAllMerge();
        Core.SetOptions(false);
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
		if (!Core.isSeasonalMapActive("dragonfrostval")){
			Core.Logger("Map is not in season", messageBox: true);
			return;
		}
		
        Frost.DragonFrostval();
        Adv.StartBuyAllMerge("dragonfrostval", 2818, findIngredients, buyOnlyThis, buyMode: buyMode);

        void findIngredients()
        {
            ItemBase req = Adv.externalItem;
            int quant = Adv.externalQuant;
            if (req == null)
                return;

            switch (req.Name)
            {
                case "Black Ice Dragonslayer Armet":
                case "Black Ice Dragonslayer Helm":
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("dragonfrostval", "DragonMaster Auriga", req.Name, quant, req.Temp);
                    break;
                case "Netherfell Dragonsbane":
                    Core.FarmingLogger(req.Name, quant);
                    Core.RegisterQuests(Core.IsMember ? 10985 : 10984);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                    {
                        Core.EquipClass(ClassType.Farm);
                        Core.HuntMonster("dragonfrostval", "DragonMaster Auriga", "Auriga's Pendant", 1);
                        Core.HuntMonster("dragonfrostval", "Black Ice Dragon", "Black Ice Scale", 2);
                        Bot.Wait.ForPickup(req.Name);
                    }
                    Core.CancelRegisteredQuests();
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
        new Option<bool>("105802", "Dragonwill's Celeste", "Mode: [select] only\nShould the bot buy \"Dragonwill's Celeste\" ?", false),
        new Option<bool>("105809", "Black Ice Dragonslayer", "Mode: [select] only\nShould the bot buy \"Black Ice Dragonslayer\" ?", false),
        new Option<bool>("105815", "Black Ice Crystals", "Mode: [select] only\nShould the bot buy \"Black Ice Crystals\" ?", false),
        new Option<bool>("105806", "Galanoth's Festive Fur", "Mode: [select] only\nShould the bot buy \"Galanoth's Festive Fur\" ?", false),
        new Option<bool>("105817", "Winter Solstice Dragonblades", "Mode: [select] only\nShould the bot buy \"Winter Solstice Dragonblades\" ?", false),
        new Option<bool>("105848", "Vintage Holly Bush", "Mode: [select] only\nShould the bot buy \"Vintage Holly Bush\" ?", false),
        new Option<bool>("105849", "Vintage Street Lamp", "Mode: [select] only\nShould the bot buy \"Vintage Street Lamp\" ?", false),
        new Option<bool>("105850", "Vintage Lamp and Holly", "Mode: [select] only\nShould the bot buy \"Vintage Lamp and Holly\" ?", false),
        new Option<bool>("105803", "Dragonwill's Celeste Helm", "Mode: [select] only\nShould the bot buy \"Dragonwill's Celeste Helm\" ?", false),
        new Option<bool>("105804", "Dragonwill's Celeste Hood", "Mode: [select] only\nShould the bot buy \"Dragonwill's Celeste Hood\" ?", false),
        new Option<bool>("105811", "Black Ice Dragonslayer Visor", "Mode: [select] only\nShould the bot buy \"Black Ice Dragonslayer Visor\" ?", false),
        new Option<bool>("105813", "Black Ice Dragonslayer Helmet", "Mode: [select] only\nShould the bot buy \"Black Ice Dragonslayer Helmet\" ?", false),
        new Option<bool>("105816", "Winter Solstice Dragonblade", "Mode: [select] only\nShould the bot buy \"Winter Solstice Dragonblade\" ?", false),
    ];
}
