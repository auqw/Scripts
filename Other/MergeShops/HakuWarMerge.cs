/*
name: Haku War Merge
description: This bot will farm the items belonging to the selected mode for the Haku War Merge [2416] in /hakuwar
tags: haku, war, merge, hakuwar, yokai, dragonslayer, noble, beard, cloak, quiver, luminous, mikazuki, kisshoten, naginata, seven, fang, dragonbane, tanto, enchanted
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/Story/DragonsOfYokai/CoreDOY.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class HakuWarMerge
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

    private static CoreDOY DOY
    {
        get => _DOY ??= new CoreDOY();
        set => _DOY = value;
    }
    private static CoreDOY _DOY;

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;

    // [Can Change] This should only be changed by the author.
    //              If true, it will not stop the script if the default case triggers and the user chose to only get mats
    private bool dontStopMissingIng = false;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange(new[] { "Village's Grace" });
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
            $"Haku: {why}. Map {Bot.Map.Name} cell {Bot.Player.Cell}, monsters here {Bot.Monsters.CurrentMonsters.Count}, "
                + $"{item} {have}/{quant}, in combat {Bot.Player.InCombat}"
        );
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        DOY.HakuWar();
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge("hakuwar", 2416, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Village's Grace":
                    if (GivenUp.Contains(req.Name))
                    {
                        Core.Logger("Haku: skipping " + req.Name + ", gave up on it earlier this run.");
                        break;
                    }
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    Core.RegisterQuests(9601, 9602);
                    var sinceProgress = System.Diagnostics.Stopwatch.StartNew();
                    int lastHave = req.Temp ? Bot.TempInv.GetQuantity(req.Name) : Bot.Inventory.GetQuantity(req.Name);
                    int stalls = 0;
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        Core.KillMonster("hakuwar", "Enter", "Spawn", "*", log: false);
                        Bot.Wait.ForPickup(req.Name);
                        // No-progress recovery and give-up
                        int have = req.Temp ? Bot.TempInv.GetQuantity(req.Name) : Bot.Inventory.GetQuantity(req.Name);
                        if (have > lastHave)
                        {
                            lastHave = have;
                            stalls = 0;
                            sinceProgress.Restart();
                            continue;
                        }
                        if (sinceProgress.Elapsed < TimeSpan.FromMinutes(10))
                            continue;
                        LogStallState($"no new {req.Name} for 10 min", req.Name, have, quant);
                        if (++stalls >= 2)
                        {
                            Core.Logger($"Haku: {req.Name} still stalled after a rejoin. Giving up on it this run.");
                            GivenUp.Add(req.Name);
                            break;
                        }
                        Core.Join("whitemap");
                        Core.Join("hakuwar");
                        sinceProgress.Restart();
                    }
                    Core.CancelRegisteredQuests();
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "83795",
            "Yokai Dragonslayer",
            "Mode: [select] only\nShould the bot buy \"Yokai Dragonslayer\" ?",
            false
        ),
        new Option<bool>(
            "83796",
            "Noble Yokai Dragonslayer Helm",
            "Mode: [select] only\nShould the bot buy \"Noble Yokai Dragonslayer Helm\" ?",
            false
        ),
        new Option<bool>(
            "83797",
            "Yokai Dragonslayer Helm",
            "Mode: [select] only\nShould the bot buy \"Yokai Dragonslayer Helm\" ?",
            false
        ),
        new Option<bool>(
            "83798",
            "Noble Yokai Dragonslayer Beard",
            "Mode: [select] only\nShould the bot buy \"Noble Yokai Dragonslayer Beard\" ?",
            false
        ),
        new Option<bool>(
            "83799",
            "Yokai Dragonslayer Beard",
            "Mode: [select] only\nShould the bot buy \"Yokai Dragonslayer Beard\" ?",
            false
        ),
        new Option<bool>(
            "83803",
            "Yokai Dragonslayer War Cloak",
            "Mode: [select] only\nShould the bot buy \"Yokai Dragonslayer War Cloak\" ?",
            false
        ),
        new Option<bool>(
            "83805",
            "Yokai Dragonslayer Quiver Cloak",
            "Mode: [select] only\nShould the bot buy \"Yokai Dragonslayer Quiver Cloak\" ?",
            false
        ),
        new Option<bool>(
            "83808",
            "Luminous Mikazuki",
            "Mode: [select] only\nShould the bot buy \"Luminous Mikazuki\" ?",
            false
        ),
        new Option<bool>(
            "83809",
            "Dual Luminous Mikazuki",
            "Mode: [select] only\nShould the bot buy \"Dual Luminous Mikazuki\" ?",
            false
        ),
        new Option<bool>(
            "83812",
            "Kisshoten Naginata",
            "Mode: [select] only\nShould the bot buy \"Kisshoten Naginata\" ?",
            false
        ),
        new Option<bool>(
            "83806",
            "Seven Fang Blade",
            "Mode: [select] only\nShould the bot buy \"Seven Fang Blade\" ?",
            false
        ),
        new Option<bool>(
            "83807",
            "Seven Fang Blades",
            "Mode: [select] only\nShould the bot buy \"Seven Fang Blades\" ?",
            false
        ),
        new Option<bool>(
            "83810",
            "Dragonbane Tanto",
            "Mode: [select] only\nShould the bot buy \"Dragonbane Tanto\" ?",
            false
        ),
        new Option<bool>(
            "83811",
            "Dual Dragonbane Tanto",
            "Mode: [select] only\nShould the bot buy \"Dual Dragonbane Tanto\" ?",
            false
        ),
        new Option<bool>(
            "83814",
            "Enchanted Yokai Dragonslayer",
            "Mode: [select] only\nShould the bot buy \"Enchanted Yokai Dragonslayer\" ?",
            false
        ),
        new Option<bool>(
            "83815",
            "Enchanted Noble Yokai Dragonslayer Helm",
            "Mode: [select] only\nShould the bot buy \"Enchanted Noble Yokai Dragonslayer Helm\" ?",
            false
        ),
        new Option<bool>(
            "83816",
            "Enchanted Yokai Dragonslayer Helm",
            "Mode: [select] only\nShould the bot buy \"Enchanted Yokai Dragonslayer Helm\" ?",
            false
        ),
        new Option<bool>(
            "83817",
            "Enchanted Noble Yokai Dragonslayer Beard",
            "Mode: [select] only\nShould the bot buy \"Enchanted Noble Yokai Dragonslayer Beard\" ?",
            false
        ),
        new Option<bool>(
            "83818",
            "Enchanted Yokai Dragonslayer Beard",
            "Mode: [select] only\nShould the bot buy \"Enchanted Yokai Dragonslayer Beard\" ?",
            false
        ),
        new Option<bool>(
            "83821",
            "Enchanted Yokai Dragonslayer War Cloak",
            "Mode: [select] only\nShould the bot buy \"Enchanted Yokai Dragonslayer War Cloak\" ?",
            false
        ),
        new Option<bool>(
            "83823",
            "Enchanted Yokai Dragonslayer Quiver Cloak",
            "Mode: [select] only\nShould the bot buy \"Enchanted Yokai Dragonslayer Quiver Cloak\" ?",
            false
        ),
        new Option<bool>(
            "83824",
            "Enchanted Seven Fang Blade",
            "Mode: [select] only\nShould the bot buy \"Enchanted Seven Fang Blade\" ?",
            false
        ),
        new Option<bool>(
            "83825",
            "Enchanted Seven Fang Blades",
            "Mode: [select] only\nShould the bot buy \"Enchanted Seven Fang Blades\" ?",
            false
        ),
        new Option<bool>(
            "83826",
            "Enchanted Luminous Mikazuki",
            "Mode: [select] only\nShould the bot buy \"Enchanted Luminous Mikazuki\" ?",
            false
        ),
        new Option<bool>(
            "83827",
            "Dual Enchanted Luminous Mikazuki",
            "Mode: [select] only\nShould the bot buy \"Dual Enchanted Luminous Mikazuki\" ?",
            false
        ),
        new Option<bool>(
            "83828",
            "Enchanted Dragonbane Tanto",
            "Mode: [select] only\nShould the bot buy \"Enchanted Dragonbane Tanto\" ?",
            false
        ),
        new Option<bool>(
            "83829",
            "Dual Enchanted Dragonbane Tanto",
            "Mode: [select] only\nShould the bot buy \"Dual Enchanted Dragonbane Tanto\" ?",
            false
        ),
        new Option<bool>(
            "83830",
            "Enchanted Kisshoten Naginata",
            "Mode: [select] only\nShould the bot buy \"Enchanted Kisshoten Naginata\" ?",
            false
        ),
    };
}
