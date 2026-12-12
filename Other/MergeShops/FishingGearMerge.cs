/*
name: Fishing Gear Merge
description: This bot will farm the items belonging to the selected mode for the Fishing Gear Merge [363] in /greenguardwest
tags: fishing, gear, merge, greenguardwest, super, pole, crabcake, yaga, hatfish, rod, backstrap, shrimp, fishin, hooks, fishy, amp, shield, old, boot, tackle, box, fish, suit, tail, floppy, mystery, gaping, head, hillbilly, overalls, fishermans, fisherwomans, xtreme, jersey, fisher, for, food, lure, order
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class FishingGearMerge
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

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;

    // [Can Change] This should only be changed by the author.
    //              If true, it will not stop the script if the default case triggers and the user chose to only get mats
    private bool dontStopMissingIng = false;

    int waitTimer = 3500;
    int startingRep = Farm.FactionRep("Fishing");
    int currentRep = Farm.FactionRep("Fishing");

    // Replaces the stock CoreFarms bait-and-dynamite helper (0, 20), which runs KillMonster with no time limit
    // and can sit on 'Farming Fishing Dynamite' indefinitely when quest 1682 never turns in.
    // Quest 1682 always rewards 7 Fishing Bait (stack 500) + 2 Dynamite; a full Bait stack can block
    // the turn-in. This loop accepts and completes 1682 itself, logs the quest state when no Dynamite
    // arrives for 2 min, then recovers once (bank Bait if near full, re-accept 1682, rejoin the map).
    // A second stall gives up (returns false) instead of hanging.
    private bool GetDynamite(int quant)
    {
        const string dyn = "Fishing Dynamite";
        const string stick = "Faith's Fi'shtick";
        if (Core.CheckInventory(dyn, quant))
            return true;

        Core.CancelRegisteredQuests(); // turn-ins done here, no background loops
        Core.FarmingLogger(dyn, quant);
        Core.Join("greenguardwest");
        var sinceProgress = System.Diagnostics.Stopwatch.StartNew();
        int last = Bot.Inventory.GetQuantity(dyn);
        int stalls = 0;

        while (!Bot.ShouldExit && !Core.CheckInventory(dyn, quant))
        {
            if (!Bot.Player.Alive)
                Bot.Wait.ForTrue(() => Bot.Player.Alive, 20);
            if (Bot.Player.Cell != "West4")
            {
                Bot.Map.Jump("West4", "Right", autoCorrect: false);
                Bot.Wait.ForCellChange("West4");
            }
            if (!Bot.Quests.IsInProgress(1682))
                Core.EnsureAccept(1682);

            if (Bot.TempInv.Contains(stick))
            {
                Core.EnsureComplete(1682);
                Bot.Wait.ForPickup(dyn);
            }
            else
            {
                Bot.Combat.Attack("Slime");
                Core.Sleep(500);
            }

            int now = Bot.Inventory.GetQuantity(dyn);
            if (now > last)
            {
                last = now;
                stalls = 0;
                sinceProgress.Restart();
                continue;
            }
            if (sinceProgress.Elapsed < TimeSpan.FromMinutes(2))
                continue;

            int bait = Bot.Inventory.GetQuantity("Fishing Bait");
            Core.Logger(
                $"Fishing: no {dyn} for 2 min (have {now}/{quant}). 1682 in progress: {Bot.Quests.IsInProgress(1682)}, "
                    + $"can complete: {Bot.Quests.CanComplete(1682)}, {stick} {Bot.TempInv.GetQuantity(stick)}, "
                    + $"Fishing Bait {bait}, map {Bot.Map.Name} cell {Bot.Player.Cell}"
            );
            if (++stalls >= 2)
            {
                Core.Logger($"Fishing: {dyn} still stalled after a recovery. Giving up on it this run.");
                return false;
            }
            if (bait >= 493)
                Core.ToBank("Fishing Bait");
            Core.AbandonQuest(1682);
            Core.Join("whitemap");
            Core.Join("greenguardwest");
            sinceProgress.Restart();
        }
        return Core.CheckInventory(dyn, quant);
    }

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange(new[] { "Fishin' Chips" });
        Core.SetOptions();

        BuyAllMerge();
        Core.SetOptions(false);
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        Farm.FishingREP(2);
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge("greenguardwest", 363, findIngredients, buyOnlyThis, buyMode: buyMode);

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


                case "Fishin' Chips":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);

                    bool legendDailyDone = !Core.IsMember || Bot.Quests.IsDailyComplete(1684);
                    bool nonLegendDailyDone = Bot.Quests.IsDailyComplete(1683);

                    if (!legendDailyDone)
                        Core.EnsureAccept(1684);
                    if (!nonLegendDailyDone)
                        Core.EnsureAccept(1683);

                    Core.RegisterQuests(1682, 1614, 1615);
                    // Give up after 3 passes without a new Fishin' Chips
                    int lastChips = Bot.Inventory.GetQuantity(req.Name);
                    int noProgressPasses = 0;
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        // Bounded local farm instead of the stock CoreFarms bait-and-dynamite helper
                        if (!GetDynamite(20) && !Core.CheckInventory("Fishing Dynamite"))
                        {
                            Core.Logger($"Fishing: no Fishing Dynamite, stopping {req.Name} (have {Bot.Inventory.GetQuantity(req.Name)}).");
                            break;
                        }
                        // GetDynamite cancels all registered quests
                        Core.RegisterQuests(1682, 1614, 1615);
                        Bot.Events.ExtensionPacketReceived += FishingWaiter;
                        Core.Join("fishing");
                        while (!Bot.ShouldExit && !Bot.Player.Loaded)
                        {
                            int i = 0;
                            Core.Logger($"Waiting for play to load {i++}");
                            Core.Sleep();
                        }
                        while (
                            !Bot.ShouldExit
                            && !Core.CheckInventory(req.Name, quant)
                            && Core.CheckInventory("Fishing Dynamite")
                        )
                        {
                            Core.Sleep();
                            Bot.Send.Packet("%xt%zm%FishCast%1%Dynamite%30%");
                            Core.Logger($"CatchTimer™ Delay: {waitTimer}ms");
                            Core.Sleep(waitTimer);
                            Bot.Send.Packet("%xt%zm%getFish%1%false%");
                        }
                        Bot.Events.ExtensionPacketReceived -= FishingWaiter;
                        waitTimer = 0;

                        // Hunt monsters based on temporary inventory
                        // Explicit turn-in, capped at 30 hunts per loop
                        int slimeHunts = 0;
                        while (!Bot.ShouldExit && Bot.TempInv.Contains("Fish Caught", 30))
                        {
                            Core.HuntMonster("greenguardwest", "Slime", log: false);
                            if (Bot.Quests.CanCompleteFullCheck(1614))
                                Core.EnsureComplete(1614);
                            if (++slimeHunts >= 30)
                            {
                                Core.Logger(
                                    $"Fishing: gave up Slime loop after {slimeHunts} hunts. Fish Caught {Bot.TempInv.GetQuantity("Fish Caught")}, Slime Sauce {Bot.TempInv.GetQuantity("Slime Sauce")}, quest 1614 in progress: {Bot.Quests.IsInProgress(1614)}"
                                );
                                break;
                            }
                        }
                        int frogzardHunts = 0;
                        while (!Bot.ShouldExit && Bot.TempInv.Contains("Endangered Fish", 5))
                        {
                            Core.HuntMonster("greenguardwest", "Frogzard", log: false);
                            if (Bot.Quests.CanCompleteFullCheck(1615))
                                Core.EnsureComplete(1615);
                            if (++frogzardHunts >= 30)
                            {
                                Core.Logger(
                                    $"Fishing: gave up Frogzard loop after {frogzardHunts} hunts. Endangered Fish {Bot.TempInv.GetQuantity("Endangered Fish")}, Greenguard Seal {Bot.TempInv.GetQuantity("Greenguard Seal")}, quest 1615 in progress: {Bot.Quests.IsInProgress(1615)}"
                                );
                                break;
                            }
                        }

                        // Complete daily quests if conditions are met
                        if (!legendDailyDone && Bot.Quests.CanCompleteFullCheck(1684))
                        {
                            Core.EnsureComplete(1684);
                            legendDailyDone = true;
                        }
                        if (!nonLegendDailyDone && Bot.Quests.CanCompleteFullCheck(1683))
                        {
                            Core.EnsureComplete(1683);
                            nonLegendDailyDone = true;
                        }

                        Bot.Wait.ForPickup(req.Name);

                        // No-progress give-up
                        int chips = Bot.Inventory.GetQuantity(req.Name);
                        if (chips > lastChips)
                            noProgressPasses = 0;
                        else if (++noProgressPasses >= 3)
                        {
                            Core.Logger(
                                $"Fishing: no new {req.Name} in 3 consecutive passes (have {chips}). Giving up on it this run."
                            );
                            break;
                        }
                        lastChips = chips;
                    }

                    Core.CancelRegisteredQuests();
                    break;
            }
        }

        void FishingWaiter(dynamic packet)
        {
            var type = packet["params"].type;
            var data = packet["params"].dataObj;

            if (type is not null && type == "json")
            {
                var cmd = data.cmd.ToString();

                switch (cmd)
                {
                    case "castWait":
                        if (data.wait is not null)
                        {
                            waitTimer = data.wait;
                            Core.Logger(
                                $"Derp Moosefish: {data.derp}, Set CatchTimer™: {waitTimer}ms"
                            );
                        }
                        break;

                    //idt this one works
                    case "CatchResult":
                        foreach (var c in data.catchResult)
                        {
                            if (c is null || (string)c["act"] == null || (int)c["myRep"] == 0)
                                continue;

                            switch ((string)c["act"])
                            {
                                case "Miss":
                                case "CatchPole":
                                    Core.Logger($"{(string)c["act"]}");
                                    break;
                            }

                            if ((int)c["myRep"] != 0)
                            {
                                Core.Logger($"{(int)c["myRep"]}");
                            }
                        }
                        break;
                }
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "9916",
            "The Super Pole",
            "Mode: [select] only\nShould the bot buy \"The Super Pole\" ?",
            false
        ),
        new Option<bool>(
            "10903",
            "Crabcake Hat",
            "Mode: [select] only\nShould the bot buy \"Crabcake Hat\" ?",
            false
        ),
        new Option<bool>(
            "10904",
            "Fishing Hat",
            "Mode: [select] only\nShould the bot buy \"Fishing Hat\" ?",
            false
        ),
        new Option<bool>(
            "10905",
            "Yaga Hatfish Hat",
            "Mode: [select] only\nShould the bot buy \"Yaga Hatfish Hat\" ?",
            false
        ),
        new Option<bool>(
            "10906",
            "Fishing Rod Backstrap",
            "Mode: [select] only\nShould the bot buy \"Fishing Rod Backstrap\" ?",
            false
        ),
        new Option<bool>(
            "10907",
            "Shrimp Axe",
            "Mode: [select] only\nShould the bot buy \"Shrimp Axe\" ?",
            false
        ),
        new Option<bool>(
            "10908",
            "Fishin' Hooks",
            "Mode: [select] only\nShould the bot buy \"Fishin' Hooks\" ?",
            false
        ),
        new Option<bool>(
            "10909",
            "Fishy Sword &amp; Shield",
            "Mode: [select] only\nShould the bot buy \"Fishy Sword &amp; Shield\" ?",
            false
        ),
        new Option<bool>(
            "10910",
            "Old Boot",
            "Mode: [select] only\nShould the bot buy \"Old Boot\" ?",
            false
        ),
        new Option<bool>(
            "10911",
            "Tackle Box",
            "Mode: [select] only\nShould the bot buy \"Tackle Box\" ?",
            false
        ),
        new Option<bool>(
            "10912",
            "Fishin' Rod",
            "Mode: [select] only\nShould the bot buy \"Fishin' Rod\" ?",
            false
        ),
        new Option<bool>(
            "11087",
            "Fish Suit",
            "Mode: [select] only\nShould the bot buy \"Fish Suit\" ?",
            false
        ),
        new Option<bool>(
            "11089",
            "Fish Tail",
            "Mode: [select] only\nShould the bot buy \"Fish Tail\" ?",
            false
        ),
        new Option<bool>(
            "11090",
            "Floppy Fish",
            "Mode: [select] only\nShould the bot buy \"Floppy Fish\" ?",
            false
        ),
        new Option<bool>(
            "11091",
            "Mystery Floppy Fish",
            "Mode: [select] only\nShould the bot buy \"Mystery Floppy Fish\" ?",
            false
        ),
        new Option<bool>(
            "11092",
            "Gaping Fish Head",
            "Mode: [select] only\nShould the bot buy \"Gaping Fish Head\" ?",
            false
        ),
        new Option<bool>(
            "11093",
            "Hillbilly Overalls",
            "Mode: [select] only\nShould the bot buy \"Hillbilly Overalls\" ?",
            false
        ),
        new Option<bool>(
            "11097",
            "Fisherman's Hat",
            "Mode: [select] only\nShould the bot buy \"Fisherman's Hat\" ?",
            false
        ),
        new Option<bool>(
            "11098",
            "Fisherwoman's Hat",
            "Mode: [select] only\nShould the bot buy \"Fisherwoman's Hat\" ?",
            false
        ),
        new Option<bool>(
            "11102",
            "Xtreme Fishing Jersey",
            "Mode: [select] only\nShould the bot buy \"Xtreme Fishing Jersey\" ?",
            false
        ),
        new Option<bool>(
            "11133",
            "Fisher Cape",
            "Mode: [select] only\nShould the bot buy \"Fisher Cape\" ?",
            false
        ),
        new Option<bool>(
            "11135",
            "Fishin' for Food",
            "Mode: [select] only\nShould the bot buy \"Fishin' for Food\" ?",
            false
        ),
        new Option<bool>(
            "50724",
            "Lure of Order",
            "Mode: [select] only\nShould the bot buy \"Lure of Order\" ?",
            false
        ),
    };
}
