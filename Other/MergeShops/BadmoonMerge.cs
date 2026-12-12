/*
name: Badmoon Merge
description: This bot will farm the items belonging to the selected mode for the Badmoon Merge [2470] in /badmoon
tags: badmoon, merge, badmoon, twisted, hunter, darkovian, captains, masked, hunters, arm, arms, sanguine, dussack, dussacks, shadowslayer, adept, ponytail, chapeau, mendicant, buzzcut, sash, veil, golden, panacea, claymore, claymores, mendicants, last, resort, resorts, sol, intenso
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/CoreDailies.cs
//cs_include Scripts/Story/7DeadlyDragons/Core7DD.cs
//cs_include Scripts/Story/GiantTaleStory.cs
//cs_include Scripts/Farm/BuyScrolls.cs
//cs_include Scripts/Story/ShadowSlayerK.cs
//cs_include Scripts/Other/Various/ShadowslayerSummoningRitual.cs
//cs_include Scripts/Other/Various/ShadowslayerSummoningRitual2.cs
//cs_include Scripts/Other/MergeShops/ShadowSlayerKMerge.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class BadmoonMerge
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

    private static ShadowslayerSummoningRitual SSR
    {
        get => _SSR ??= new ShadowslayerSummoningRitual();
        set => _SSR = value;
    }
    private static ShadowslayerSummoningRitual _SSR;
    private static ShadowslayerSummoningRitual2 ssr2
    {
        get => _ssr2 ??= new ShadowslayerSummoningRitual2();
        set => _ssr2 = value;
    }
    private static ShadowslayerSummoningRitual2 _ssr2;
    private static ShadowSlayerKMerge SSKM
    {
        get => _SSKM ??= new ShadowSlayerKMerge();
        set => _SSKM = value;
    }
    private static ShadowSlayerKMerge _SSKM;
    private static ShadowSlayerK SSK
    {
        get => _SSK ??= new ShadowSlayerK();
        set => _SSK = value;
    }
    private static ShadowSlayerK _SSK;
    private static CoreDailies Daily
    {
        get => _Daily ??= new CoreDailies();
        set => _Daily = value;
    }
    private static CoreDailies _Daily;
    private static Core7DD DD
    {
        get => _DD ??= new Core7DD();
        set => _DD = value;
    }
    private static Core7DD _DD;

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
                "Lunate Sigil",
                "Darkovian Hunter",
                "Darkovia Hunter's Cowl",
                "Iron Dussack",
                "ShadowSlayer's Apprentice",
                "Antiquated Shadow Hair",
                "Antiquated Shadow Locks",
                "Antiquated Shadow Hat",
                "Antiquated Shadow Hat + Locks",
                "Zealous Claymore",
                "Zealous Censer",
                "Shadowslayer Relic Sword",
            }
        );
        Core.SetOptions();

        BuyAllMerge();
        Core.SetOptions(false);
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge("badmoon", 2470, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Lunate Sigil":
                    EnsureApprentice();
                    ssr2.LunateSigil(quant);
                    break;

                case "Darkovia Hunter's Cowl":
                case "Iron Dussack":
                    Core.EquipClass(ClassType.Farm);
                    Core.AddDrop(req.ID);
                    Core.KillMonster("badmoon", "r5", "left", "hunter", req.Name, quant, req.Temp);
                    break;

                case "Darkovian Hunter":
                    Core.EquipClass(ClassType.Farm);
                    Core.AddDrop(req.ID);
                    // Stock used Bot.Quests.UpdateQuest(9844), a client-only fake that skips 9844,
                    // after which 9845 fails with "Missing Quest Progress". Do the real story (9837-9845).
                    SSK.Part2();
                    Core.HuntMonster("badmoon", "Twisted Hunter", req.Name, quant, req.Temp);
                    break;

                case "ShadowSlayer's Apprentice":
                case "Antiquated Shadow Hair":
                case "Antiquated Shadow Locks":
                case "Antiquated Shadow Hat":
                case "Antiquated Shadow Hat + Locks":
                    SSKM.BuyAllMerge(req.Name);
                    break;

                case "Zealous Claymore":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("techdungeon", "Kalron the Cryptborg", req.Name, quant, req.Temp, false);
                    break;

                case "Zealous Censer":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.HuntMonster("stonewood", "BioKnight", req.Name, quant, req.Temp, false);
                    break;

                case "Shadowslayer Relic Sword":
                    Core.FarmingLogger(req.Name, quant);
                    EnsureApprentice();
                    SSR.GetAll(itemFarm: req.Name);
                    break;
            }
        }
    }

    // The stock chain (ShadowSlayerK 8835 block and ShadowslayerSummoningRitual) never checks that the
    // Blessed Water map item, Holy Wasabi or the Apprentice Badge actually arrived. When the server drops
    // the map item, quest 1075 fails with "Missing Quest Progress" and the script carries on without the
    // Apprentice. Getting the Apprentice here first makes both stock blocks skip that chain.
    void EnsureApprentice()
    {
        if (Core.CheckInventory("ShadowSlayer's Apprentice"))
            return;

        Core.FarmingLogger("ShadowSlayer's Apprentice", 1);
        Core.AddDrop("Shadowslayer Apprentice Badge", "Holy Wasabi", "ShadowSlayer's Apprentice");
        const int maxAttempts = 3;

        for (int attempt = 1; attempt <= maxAttempts && !Bot.ShouldExit; attempt++)
        {
            if (!Core.CheckInventory("Shadowslayer Apprentice Badge"))
            {
                Core.HuntMonster("chaosbeast", "Kathool", "Chibi Eldritch Yume", isTemp: false);
                Core.EnsureAccept(8266);
                Daily.EldersBlood();
                if (!Core.CheckInventory("Elders' Blood"))
                {
                    Core.Logger(
                        "No Elders' Blood (daily item, needed for quest 8266). Run this again after the daily reset.",
                        stopBot: true
                    );
                    return;
                }
                if (!GetHolyWasabi())
                    continue;

                Adv.BuyItem("alchemyacademy", 2036, "Sage Tonic", 3);
                DD.HazMatSuit();
                Core.HuntMonster("sloth", "Phlegnn", "Unnatural Ooze", 8);
                Core.HuntMonster("beehive", "Killer Queen Bee", "Sleepy Honey");
                Core.EnsureComplete(8266);
                Bot.Wait.ForPickup("Shadowslayer Apprentice Badge");
                if (!Core.CheckInventory("Shadowslayer Apprentice Badge"))
                {
                    Core.Logger($"Quest 8266 did not give the Apprentice Badge (attempt {attempt}/{maxAttempts}), retrying.");
                    continue;
                }
            }

            Core.BuyItem("safiria", 2044, "ShadowSlayer's Apprentice");
            if (Core.CheckInventory("ShadowSlayer's Apprentice"))
                return;
            Core.Logger($"Buying ShadowSlayer's Apprentice failed (attempt {attempt}/{maxAttempts}), retrying.");
        }

        if (!Bot.ShouldExit)
            Core.Logger(
                $"Could not get ShadowSlayer's Apprentice after {maxAttempts} attempts. Stopping instead of farming without it.",
                stopBot: true
            );
    }

    bool GetHolyWasabi()
    {
        const int maxAttempts = 3;
        for (int attempt = 1; attempt <= maxAttempts && !Bot.ShouldExit; attempt++)
        {
            if (Core.CheckInventory("Holy Wasabi"))
                return true;

            Core.EnsureAccept(1075);
            Core.EquipClass(ClassType.Farm);
            Core.HuntMonster("doomwood", "Doomwood Ectomancer", "Dried Wasabi Powder", 4);
            Core.Join("lightguard");
            Bot.Wait.ForMapLoad("lightguard");

            // Click the Blessed Water map item until the server actually hands it over.
            for (int click = 0; click < 5 && !Bot.ShouldExit && !Bot.TempInv.Contains("Blessed Water"); click++)
            {
                Bot.Map.GetMapItem(428);
                Bot.Sleep(1500);
            }
            if (!Bot.TempInv.Contains("Blessed Water"))
            {
                Core.Logger($"Blessed Water map item was not registered (attempt {attempt}/{maxAttempts}), retrying.");
                continue;
            }

            Core.EnsureComplete(1075);
            Bot.Wait.ForPickup("Holy Wasabi");
            if (!Core.CheckInventory("Holy Wasabi"))
                Core.Logger($"Quest 1075 did not give Holy Wasabi (attempt {attempt}/{maxAttempts}), retrying.");
        }
        return Core.CheckInventory("Holy Wasabi");
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "87583",
            "Twisted Hunter",
            "Mode: [select] only\nShould the bot buy \"Twisted Hunter\" ?",
            false
        ),
        new Option<bool>(
            "87586",
            "Darkovian Hunter Captain's Hat",
            "Mode: [select] only\nShould the bot buy \"Darkovian Hunter Captain's Hat\" ?",
            false
        ),
        new Option<bool>(
            "87585",
            "Darkovian Hunter Captain's Masked Hat",
            "Mode: [select] only\nShould the bot buy \"Darkovian Hunter Captain's Masked Hat\" ?",
            false
        ),
        new Option<bool>(
            "87590",
            "Twisted Hunter's Arm",
            "Mode: [select] only\nShould the bot buy \"Twisted Hunter's Arm\" ?",
            false
        ),
        new Option<bool>(
            "87591",
            "Twisted Hunter's Arms",
            "Mode: [select] only\nShould the bot buy \"Twisted Hunter's Arms\" ?",
            false
        ),
        new Option<bool>(
            "87588",
            "Sanguine Dussack",
            "Mode: [select] only\nShould the bot buy \"Sanguine Dussack\" ?",
            false
        ),
        new Option<bool>(
            "87589",
            "Sanguine Dussacks",
            "Mode: [select] only\nShould the bot buy \"Sanguine Dussacks\" ?",
            false
        ),
        new Option<bool>(
            "87783",
            "ShadowSlayer Adept",
            "Mode: [select] only\nShould the bot buy \"ShadowSlayer Adept\" ?",
            false
        ),
        new Option<bool>(
            "87784",
            "ShadowSlayer Adept Hair",
            "Mode: [select] only\nShould the bot buy \"ShadowSlayer Adept Hair\" ?",
            false
        ),
        new Option<bool>(
            "87785",
            "ShadowSlayer Adept Ponytail",
            "Mode: [select] only\nShould the bot buy \"ShadowSlayer Adept Ponytail\" ?",
            false
        ),
        new Option<bool>(
            "87786",
            "ShadowSlayer Adept Chapeau",
            "Mode: [select] only\nShould the bot buy \"ShadowSlayer Adept Chapeau\" ?",
            false
        ),
        new Option<bool>(
            "87787",
            "ShadowSlayer Adept Ponytail Chapeau",
            "Mode: [select] only\nShould the bot buy \"ShadowSlayer Adept Ponytail Chapeau\" ?",
            false
        ),
        new Option<bool>(
            "87788",
            "ShadowSlayer Mendicant",
            "Mode: [select] only\nShould the bot buy \"ShadowSlayer Mendicant\" ?",
            false
        ),
        new Option<bool>(
            "87789",
            "ShadowSlayer Mendicant Buzzcut",
            "Mode: [select] only\nShould the bot buy \"ShadowSlayer Mendicant Buzzcut\" ?",
            false
        ),
        new Option<bool>(
            "87790",
            "ShadowSlayer Mendicant Sash",
            "Mode: [select] only\nShould the bot buy \"ShadowSlayer Mendicant Sash\" ?",
            false
        ),
        new Option<bool>(
            "87791",
            "ShadowSlayer Mendicant Veil",
            "Mode: [select] only\nShould the bot buy \"ShadowSlayer Mendicant Veil\" ?",
            false
        ),
        new Option<bool>(
            "87794",
            "Golden Panacea Claymore",
            "Mode: [select] only\nShould the bot buy \"Golden Panacea Claymore\" ?",
            false
        ),
        new Option<bool>(
            "87795",
            "Golden Panacea Claymores",
            "Mode: [select] only\nShould the bot buy \"Golden Panacea Claymores\" ?",
            false
        ),
        new Option<bool>(
            "87796",
            "Mendicant's Last Resort",
            "Mode: [select] only\nShould the bot buy \"Mendicant's Last Resort\" ?",
            false
        ),
        new Option<bool>(
            "87797",
            "Mendicant's Last Resorts",
            "Mode: [select] only\nShould the bot buy \"Mendicant's Last Resorts\" ?",
            false
        ),
        new Option<bool>(
            "87602",
            "Sol Intenso",
            "Mode: [select] only\nShould the bot buy \"Sol Intenso\" ?",
            false
        ),
        new Option<bool>(
            "87603",
            "Dual Sol Intenso",
            "Mode: [select] only\nShould the bot buy \"Dual Sol Intenso\" ?",
            false
        ),
    };
}
