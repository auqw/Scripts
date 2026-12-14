/*
name: Frozen Queen Merge
description: This bot will farm the items belonging to the selected mode for the Frozen Queen Merge [2507] in /frozenqueen
tags: frozen, queen, merge, frozenqueen, northlands, lightcaster, cap, wings, dawning, paradise
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class FrozenQueenMerge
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

    // Stock HuntMonsterQuest -> HuntMonster never returns when the Queen's monster state goes stale.
    // The helper below cannot block: every wait is bounded, and the outer loop rejoins the map when
    // no new Frozen SpiderSilk arrives for 2 min, giving up on the item after 5 rejoins.
    private readonly System.Collections.Generic.HashSet<string> GivenUp = new();

    private Skua.Core.Models.Monsters.Monster? FindQueen()
    {
        foreach (var m in Bot.Monsters.CurrentAvailableMonsters)
            if (m != null && m.Name == "Frostspinner Queen")
                return m;
        foreach (var m in Bot.Monsters.CurrentMonsters)
            if (m != null && m.Name == "Frostspinner Queen")
                return m;
        // The Queen is not always in the current cell, and the two lists above only cover the current cell
        Skua.Core.Models.Monsters.Monster? dead = null;
        foreach (var m in Bot.Monsters.MapMonsters)
            if (m != null && m.Name == "Frostspinner Queen")
            {
                if (m.HP > 0)
                    return m;
                dead ??= m;
            }
        return dead;
    }

    private void QueenState(string why)
    {
        var q = FindQueen();
        Core.Logger(
            $"FrozenQueen: {why} Map {Bot.Map.Name}, cell {Bot.Player.Cell}, monsters here {Bot.Monsters.CurrentMonsters.Count}, "
                + $"Queen HP {(q == null ? "not found" : q.HP.ToString())}, 10018 in progress {Bot.Quests.IsInProgress(10018)}, "
                + $"TempInv Spider Spinner {Bot.TempInv.Contains("Spider Spinner")}"
        );
    }

    // Bounded version of HuntMonsterQuest(10018, "frozenqueen", "Frostspinner Queen"): returns after
    // at most 60 s even if no Spider Spinner dropped.
    private void QueenQuestBounded()
    {
        Core.EnsureAccept(10018);
        if (Bot.Map.Name != "frozenqueen")
            Core.Join("frozenqueen");
        var window = System.Diagnostics.Stopwatch.StartNew();
        while (!Bot.ShouldExit && window.Elapsed < TimeSpan.FromSeconds(60))
        {
            if (Bot.TempInv.Contains("Spider Spinner"))
            {
                Core.EnsureComplete(10018);
                return;
            }
            var queen = FindQueen();
            if (queen != null)
            {
                if (queen.Cell != null && Bot.Player.Cell != queen.Cell)
                {
                    Bot.Map.Jump(queen.Cell, "Left");
                    Core.Sleep(500);
                }
                if (queen.HP > 0)
                    Bot.Combat.Attack("Frostspinner Queen");
            }
            Core.Sleep(500);
        }
    }

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange(new[] { "Frozen SpiderSilk", "Ice Vapor" });
        Core.SetOptions();

        BuyAllMerge();
        Core.SetOptions(false);
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge("frozenqueen", 2507, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Frozen SpiderSilk":
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Solo);
                    if (GivenUp.Contains(req.Name))
                    {
                        Core.Logger($"FrozenQueen: skipping {req.Name}, gave up on it earlier this run.");
                        break;
                    }
                    var sinceSilk = System.Diagnostics.Stopwatch.StartNew();
                    int lastSilk = Bot.Inventory.GetQuantity(req.Name);
                    int rejoins = 0;
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        QueenQuestBounded();
                        Bot.Wait.ForPickup(req.Name);
                        int nowSilk = Bot.Inventory.GetQuantity(req.Name);
                        if (nowSilk > lastSilk)
                        {
                            lastSilk = nowSilk;
                            rejoins = 0;
                            sinceSilk.Restart();
                            continue;
                        }
                        if (sinceSilk.Elapsed < TimeSpan.FromMinutes(2))
                            continue;
                        QueenState($"no new {req.Name} for 2 min ({nowSilk}/{quant}).");
                        if (++rejoins > 5)
                        {
                            Core.Logger($"FrozenQueen: no progress after 5 rejoins. Giving up on {req.Name} this run.");
                            GivenUp.Add(req.Name);
                            break;
                        }
                        Core.Join("whitemap");
                        Core.Join("frozenqueen");
                        sinceSilk.Restart();
                    }
                    break;

                case "Ice Vapor":
                    Core.FarmingLogger(req.Name, quant);
                    Core.KillMonster("lair", "Enter", "Spawn", "*", req.Name, quant, req.Temp, false);
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "90946",
            "Northlands LightCaster",
            "Mode: [select] only\nShould the bot buy \"Northlands LightCaster\" ?",
            false
        ),
        new Option<bool>(
            "90947",
            "Northlands LightCaster Hat",
            "Mode: [select] only\nShould the bot buy \"Northlands LightCaster Hat\" ?",
            false
        ),
        new Option<bool>(
            "90948",
            "Northlands LightCaster Cap",
            "Mode: [select] only\nShould the bot buy \"Northlands LightCaster Cap\" ?",
            false
        ),
        new Option<bool>(
            "90949",
            "Northlands LightCaster Wings",
            "Mode: [select] only\nShould the bot buy \"Northlands LightCaster Wings\" ?",
            false
        ),
        new Option<bool>(
            "90950",
            "Dawning Paradise Staff",
            "Mode: [select] only\nShould the bot buy \"Dawning Paradise Staff\" ?",
            false
        ),
    };
}
