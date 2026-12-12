/*
name: Blood Titan Merge [Mem]
description: This bot will farm the items belonging to the selected mode for the Blood Titan Merge [617] in /classhalla
tags: blood, titan, merge, classhallc, horns, titans, gilded, crusher
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/Story/TitanAttack.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/CoreStory.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class BloodTitanMerge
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
    private static TitanAttackStory Tas
    {
        get => _Tas ??= new TitanAttackStory();
        set => _Tas = value;
    }
    private static TitanAttackStory _Tas;

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;

    // [Can Change] This should only be changed by the author.
    //              If true, it will not stop the script if the default case triggers and the user chose to only get mats
    private bool dontStopMissingIng = false;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange(new[] { "Blood Titan Token" });
        Core.SetOptions();

        BuyAllMerge();
        Core.SetOptions(false);
    }

    // A boss the player cannot beat would hold the merge forever (HuntMonster
    // never gives up). TimedHunt fights for at most BossMinutes, then logs and returns false.
    private const int BossMinutes = 15;

    // Ingredients/bosses given up on during this run; later merge items that need them skip at
    // once instead of farming or fighting for them again.
    private readonly System.Collections.Generic.HashSet<string> GivenUp = new();

    private bool TimedHunt(string map, string monster, string item, int quant, bool isTemp, int minutes = BossMinutes)
    {
        bool Have() => isTemp ? Bot.TempInv.Contains(item, quant) : Core.CheckInventory(item, quant);
        if (Have())
            return true;
        if (GivenUp.Contains(monster))
        {
            Core.Logger($"Skipping {monster}: already gave up on it this run.");
            return false;
        }
        if (!isTemp)
            Core.AddDrop(item);
        Core.Logger($"Fighting {monster} for \"{item}\" (gives up after {minutes} min)");
        if (Bot.Map.Name != map)
            Core.Join(map);
        var timer = System.Diagnostics.Stopwatch.StartNew();
        while (!Bot.ShouldExit && !Have())
        {
            if (timer.Elapsed.TotalMinutes >= minutes)
            {
                Core.Logger($"Gave up on {monster} after {minutes} min without \"{item}\". Probably too strong for the current class; skipping.");
                GivenUp.Add(monster);
                Core.JumpWait();
                return false;
            }
            if (!Bot.Player.Alive)
            {
                Bot.Wait.ForTrue(() => Bot.Player.Alive, 20);
                continue;
            }
            var target = Core.FindMonster(map, monster);
            if (target == null)
            {
                Bot.Sleep(1000);
                continue;
            }
            if (Bot.Player.Cell != target.Cell)
            {
                Core.Jump(target.Cell, "Left");
                Bot.Wait.ForCellChange(target.Cell);
            }
            if (!Bot.Player.HasTarget && target.HP > 0)
                Bot.Combat.Attack(target.Name);
            Bot.Sleep(500);
        }
        Core.JumpWait();
        return Have();
    }

    // Joining titandrakath resets quest slot 470 to 18, so 8777 "The BIG Finish" reads as not done
    // after every Titan Drakath farm and Tas.DoAll() would re-fight it each run. Once 8776 is done it is not needed.

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        if (!Core.isCompletedBefore(8776))
            Tas.DoAll();
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge("classhallc", 617, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Blood Titan Token":
                    Core.FarmingLogger(req.Name, quant);
                    Core.AddDrop(
                        Core.EnsureLoad(9253)
                            .Requirements.Select(item => item.Name)
                            .Concat(Core.EnsureLoad(2908).Requirements.Select(item => item.Name))
                            .ToArray()
                    );
                    Core.EquipClass(ClassType.Solo);
                    Core.RegisterQuests(9253);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        if (!Core.CheckInventory("Blood Titan's Tribute"))
                        {
                            Core.EnsureAccept(2908);
                            if (!TimedHunt("bloodtitan", "Blood Titan", "Blood Titan's Phial", 1, false)) break;
                            if (!TimedHunt("titandrakath", "Titan Drakath", "Titanic Drakath's Blood", 1, false)) break;
                            if (!TimedHunt("desoloth", "Desoloth", "Desoloth's Blood", 1, false)) break;
                            if (!TimedHunt("ultracarnax", "Ultra-Carnax", "Ultra Carnax's Blood", 1, false)) break;
                            Core.EnsureComplete(2908);
                            Bot.Wait.ForPickup("Blood Titan's Tribute");
                        }
                        if (!TimedHunt("bloodtitan", "Ultra Blood Titan", "Ultra Blood Titan Defeated", 1, false)) break;
                        Bot.Wait.ForPickup(req.Name);
                    }
                    Core.CancelRegisteredQuests();
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "16641",
            "Blood Titan",
            "Mode: [select] only\nShould the bot buy \"Blood Titan\" ?",
            false
        ),
        new Option<bool>(
            "16650",
            "Blood Titan Horns",
            "Mode: [select] only\nShould the bot buy \"Blood Titan Horns\" ?",
            false
        ),
        new Option<bool>(
            "17253",
            "Titan's Gilded Crusher",
            "Mode: [select] only\nShould the bot buy \"Titan's Gilded Crusher\" ?",
            false
        ),
        new Option<bool>(
            "48200",
            "Blood Titan Armor",
            "Mode: [select] only\nShould the bot buy \"Blood Titan Armor\" ?",
            false
        ),
    };
}
