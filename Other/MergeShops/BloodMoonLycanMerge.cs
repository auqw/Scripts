/*
name: Blood Moon Lycan Merge
description: This bot will farm the items belonging to the selected mode for the Blood Moon Lycan Merge [1488] in /bloodwarlycan
tags: blood, moon, lycan, merge, bloodwarlycan, alpha, surfboard, lunar, blaze, werepyre, warrior, morph, wings, weretato, pet
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/Story/BloodMoon.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class BloodMoonLycanMerge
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

    private static BloodMoon BM
    {
        get => _BM ??= new BloodMoon();
        set => _BM = value;
    }
    private static BloodMoon _BM;

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;

    // [Can Change] This should only be changed by the author.
    //              If true, it will not stop the script if the default case triggers and the user chose to only get mats
    private bool dontStopMissingIng = false;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange(new[] { "Sapphires", "Rubies" });
        Core.SetOptions();

        BuyAllMerge();
        Core.SetOptions(false);
    }

    // An ingredient that never arrives (drop not picked up, stale inventory count) would keep
    // a farm loop running forever. KeepFarming picks the item up from the drop window and ends
    // the loop after MaxStaleRounds rounds without progress, so the merge warns and moves on.
    private const int MaxStaleRounds = 20;

    // Ingredients/bosses given up on during this run; later merge items that need them skip at
    // once instead of farming or fighting for them again.
    private readonly System.Collections.Generic.HashSet<string> GivenUp = new();

    private bool KeepFarming(string item, int quant, ref int last, ref int stale, int maxStale = MaxStaleRounds)
    {
        if (GivenUp.Contains(item))
            return false;
        if (Bot.Drops.Exists(item))
            Bot.Drops.Pickup(item);

        int now = Bot.Inventory.GetQuantity(item);
        if (now > last)
        {
            last = now;
            stale = 0;
            return true;
        }
        if (++stale >= maxStale)
        {
            Core.Logger($"No {item} gained in {maxStale} rounds ({now}/{quant}). Skipping it for the rest of this run; check the drop window and inventory.");
            GivenUp.Add(item);
            return false;
        }
        return true;
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        BM.BloodMoonSaga();
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge("bloodwarlycan", 1488, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Sapphires":
                    Core.RegisterQuests(6070, 6071, 6073);
                    Core.Logger($"Farming {req.Name} ({currentQuant}/{quant})");
                    Core.EquipClass(ClassType.Farm);
                    int last2 = Bot.Inventory.GetQuantity(req.Name), stale2 = 0;
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        Core.HuntMonster("bloodwarlycan", "Blood Guardian", "Vampire Medal", 5);
                        Core.HuntMonster("bloodwarlycan", "Blood Guardian", "Mega Vampire Medal", 3);
                        if (!KeepFarming(req.Name, quant, ref last2, ref stale2))
                            break;
                    }
                    Core.CancelRegisteredQuests();
                    break;

                case "Rubies":
                    Core.RegisterQuests(6068, 6069, 6072);
                    Core.Logger($"Farming {req.Name} ({currentQuant}/{quant})");
                    Core.EquipClass(ClassType.Farm);
                    int last1 = Bot.Inventory.GetQuantity(req.Name), stale1 = 0;
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        Core.HuntMonster("bloodwarvamp", "Lunar Blazebinder", "Lycan Medal", 5);
                        Core.HuntMonster("bloodwarvamp", "Lunar Blazebinder", "Mega Lycan Medal", 3);
                        if (!KeepFarming(req.Name, quant, ref last1, ref stale1))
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
            "41788",
            "Alpha Lycan Surfboard",
            "Mode: [select] only\nShould the bot buy \"Alpha Lycan Surfboard\" ?",
            false
        ),
        new Option<bool>(
            "41789",
            "Lunar Blaze Surfboard",
            "Mode: [select] only\nShould the bot buy \"Lunar Blaze Surfboard\" ?",
            false
        ),
        new Option<bool>(
            "41711",
            "Werepyre Warrior",
            "Mode: [select] only\nShould the bot buy \"Werepyre Warrior\" ?",
            false
        ),
        new Option<bool>(
            "41712",
            "Werepyre Morph",
            "Mode: [select] only\nShould the bot buy \"Werepyre Morph\" ?",
            false
        ),
        new Option<bool>(
            "41713",
            "Werepyre Wings",
            "Mode: [select] only\nShould the bot buy \"Werepyre Wings\" ?",
            false
        ),
        new Option<bool>(
            "41714",
            "Werepyre Warrior Blade",
            "Mode: [select] only\nShould the bot buy \"Werepyre Warrior Blade\" ?",
            false
        ),
        new Option<bool>(
            "41787",
            "Weretato Pet",
            "Mode: [select] only\nShould the bot buy \"Weretato Pet\" ?",
            false
        ),
    };
}
