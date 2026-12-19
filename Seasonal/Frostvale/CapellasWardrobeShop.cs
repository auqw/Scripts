/*
name: Capellas Wardrobe Merge
description: Farms the Capellas Wardrobe Merge [2825] in /capellapeak.
tags: capellapeak, merge, capellas, wardrobe, merge
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/Seasonal/Frostvale/Story/CoreFrostvale.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class CapellasWardrobeShop
{
    private IScriptInterface Bot => IScriptInterface.Instance;
    private CoreBots Core => CoreBots.Instance;
    private static CoreFarms Farm { get => _Farm ??= new CoreFarms(); set => _Farm = value; }
    private static CoreFarms _Farm;
    private static CoreAdvanced Adv { get => _Adv ??= new CoreAdvanced(); set => _Adv = value; }
    private static CoreAdvanced _Adv;
    private static CoreAdvanced sAdv { get => _sAdv ??= new CoreAdvanced(); set => _sAdv = value; }
    private static CoreAdvanced _sAdv;
    private static CoreFrostvale Frost { get => _Frost ??= new CoreFrostvale(); set => _Frost = value; }
    private static CoreFrostvale _Frost;

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;
    private bool dontStopMissingIng = false;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange([
            "Amalthea Moonstone",
            "Hyonix's Azure Wave",
            "Hyonix's Horns",
            "Hyonix's Lacia Sacra",
            "Hyonix's Veil",
            "Stille Weiss Axe",
            "Stille Weiss Blade",
            "Stille Weiss Rapier",
        ]);
        Core.SetOptions();
        BuyAllMerge();
        Core.SetOptions(false);
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        if (!Core.isSeasonalMapActive("capellapeak"))
        {
            Core.Logger("Map is not in season", messageBox: true);
            return;
        }

        Frost.CapellaPeak();
        Adv.StartBuyAllMerge("capellapeak", 2825, findIngredients, buyOnlyThis, buyMode: buyMode);

        void findIngredients()
        {
            ItemBase req = Adv.externalItem;
            int quant = Adv.externalQuant;
            if (req == null)
                return;

            switch (req.Name)
            {
                case "Amalthea Moonstone":
                    Core.FarmingLogger(req.Name, quant);
                    Core.RegisterQuests(Core.IsMember ? 10997 : 10996);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.ID, quant))
                    {
                        Core.EquipClass(ClassType.Farm);
                        Core.KillMonster("capellapeak", "r10", "Bottom", "*", "Black Ice Spine", 5);
                        Core.KillMonster("capellapeak", "r10", "Bottom", "*", "Auriga's Lance", 1);
                        Bot.Wait.ForPickup(req.Name);
                    }
                    Core.CancelRegisteredQuests();
                    break;
                case "Hyonix's Azure Wave":
                case "Hyonix's Horns":
                case "Hyonix's Lacia Sacra":
                case "Hyonix's Veil":
                    Core.EquipClass(ClassType.Farm);
                    Core.KillMonster("capellapeak", "r10", "Bottom", "*", req.Name, quant, req.Temp);
                    break;

                case "Stille Weiss Axe":
                    //farm class becuase regardless which of the 2 you hit both atk you.
                    Core.EquipClass(ClassType.Farm);
                    Core.AddDrop(req.ID);
                    while (!Bot.ShouldExit && Core.CheckInventory(req.ID))
                        Core.KillMonster("capellapeak", "r9", "Bottom", "*", log: false);
                    break;
                case "Stille Weiss Blade":
                case "Stille Weiss Rapier":
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("capellapeak", "Dragonlord", req.Name, quant, req.Temp);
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
        new Option<bool>("106133", "Hyonix's Azure Rainfall", "Mode: [select] only\nShould the bot buy \"Hyonix's Azure Rainfall\" ?", false),
        new Option<bool>("106139", "Hyonix's Tail and Cloak", "Mode: [select] only\nShould the bot buy \"Hyonix's Tail and Cloak\" ?", false),
        new Option<bool>("106140", "Hyonix's Azure Bell", "Mode: [select] only\nShould the bot buy \"Hyonix's Azure Bell\" ?", false),
        new Option<bool>("106142", "Hyonix's Dual Lacia Sacra", "Mode: [select] only\nShould the bot buy \"Hyonix's Dual Lacia Sacra\" ?", false),
        new Option<bool>("105629", "Stille Weiss Rapiers", "Mode: [select] only\nShould the bot buy \"Stille Weiss Rapiers\" ?", false),
        new Option<bool>("105631", "Stille Weiss Blades", "Mode: [select] only\nShould the bot buy \"Stille Weiss Blades\" ?", false),
        new Option<bool>("105643", "Stille Weiss Axes", "Mode: [select] only\nShould the bot buy \"Stille Weiss Axes\" ?", false),
        new Option<bool>("105645", "Stille Weiss Battleaxes", "Mode: [select] only\nShould the bot buy \"Stille Weiss Battleaxes\" ?", false),
        new Option<bool>("106136", "Hyonix Visage", "Mode: [select] only\nShould the bot buy \"Hyonix Visage\" ?", false),
        new Option<bool>("97591", "Stella Reale Guardia", "Mode: [select] only\nShould the bot buy \"Stella Reale Guardia\" ?", false),
        new Option<bool>("99189", "Dragon's Horn Spear", "Mode: [select] only\nShould the bot buy \"Dragon's Horn Spear\" ?", false),
        new Option<bool>("97592", "Stella Salvatore", "Mode: [select] only\nShould the bot buy \"Stella Salvatore\" ?", false),
    ];
}
