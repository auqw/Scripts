/*
name: Nanurklurk Merge
description: Farms the Nanurklurk Merge [2816] in /nanurluk.
tags: nanurluk, merge, nanurklurk, merge
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/Seasonal/Frostvale/Nanurluk.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class NanurklurkShop
{
    private IScriptInterface Bot => IScriptInterface.Instance;
    private CoreBots Core => CoreBots.Instance;
    private static CoreFarms Farm { get => _Farm ??= new CoreFarms(); set => _Farm = value; }
    private static CoreFarms _Farm;
    private static CoreAdvanced Adv { get => _Adv ??= new CoreAdvanced(); set => _Adv = value; }
    private static CoreAdvanced _Adv;
    private static CoreAdvanced sAdv { get => _sAdv ??= new CoreAdvanced(); set => _sAdv = value; }
    private static CoreAdvanced _sAdv;
	private static Nanurluk Nanurklurk{ get => _Nanurklurk ??= new Nanurluk(); set => _Nanurklurk = value; }
    private static Nanurluk _Nanurklurk;

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;
    private bool dontStopMissingIng = false;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange([
            "Nanurluk Fur",
            "Nanurluk's Will Bow",
            "Nanurluk's Will Hood",
            "Snow Moon Aura",
            "Ursine Guardian Cape",
        ]);
        Core.SetOptions();
        BuyAllMerge();
        Core.SetOptions(false);
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
		if (!Core.isSeasonalMapActive("nanurluk")){
			Core.Logger("Map is not in season", messageBox: true);
			return;
		}
		
        Nanurklurk.Storyline();
        Adv.StartBuyAllMerge("nanurluk", 2816, findIngredients, buyOnlyThis, buyMode: buyMode);

        void findIngredients()
        {
            ItemBase req = Adv.externalItem;
            int quant = Adv.externalQuant;
            if (req == null)
                return;

            switch (req.Name)
            {
                case "Nanurluk Fur":
                    Core.FarmingLogger(req.Name, quant);
                    Core.RegisterQuests(10973);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                    {
                        Core.EquipClass(ClassType.Solo);
                        Core.HuntMonster("nanurluk", "Nanurluk", "Nanurluk Claw", 1);
                        Bot.Wait.ForPickup(req.Name);
                    }
                    Core.CancelRegisteredQuests();
                    break;
                case "Nanurluk's Will Bow":
                case "Nanurluk's Will Hood":
                case "Snow Moon Aura":
                case "Ursine Guardian Cape":
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("nanurluk", "Nanurluk", req.Name, quant, req.Temp);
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
        new Option<bool>("105482", "Ursine Guardian", "Mode: [select] only\nShould the bot buy \"Ursine Guardian\" ?", false),
        new Option<bool>("105486", "Snow Moon Quiver", "Mode: [select] only\nShould the bot buy \"Snow Moon Quiver\" ?", false),
        new Option<bool>("105489", "Nanurluk's Will Bow and Arrow", "Mode: [select] only\nShould the bot buy \"Nanurluk's Will Bow and Arrow\" ?", false),
        new Option<bool>("105491", "Nanurluk's Will Bows", "Mode: [select] only\nShould the bot buy \"Nanurluk's Will Bows\" ?", false),
        new Option<bool>("105483", "Nanurluk's Will Morph", "Mode: [select] only\nShould the bot buy \"Nanurluk's Will Morph\" ?", false),
        new Option<bool>("105485", "Nanurluk's Will Locks", "Mode: [select] only\nShould the bot buy \"Nanurluk's Will Locks\" ?", false),
    ];
}
