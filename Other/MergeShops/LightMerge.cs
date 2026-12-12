/*
name: Light Merge
description: This bot will farm the items belonging to the selected mode for the Light Merge [422] in /necropolis
tags: light, merge, necropolis, armored, daimyo, battlepet, spirit, orb, destiny, broadsword, scythe, mace, bow, bright, blinding, twilly, moglinrider, twig, zorbak
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreDailies.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/Story/BattleUnder.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/Good/BLoD/CoreBLOD.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class LightMerge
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
    private static CoreBLOD CoreBLOD
    {
        get => _CoreBLOD ??= new CoreBLOD();
        set => _CoreBLOD = value;
    }
    private static CoreBLOD _CoreBLOD;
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

    // Spirit Orb ladder (Brilliant Aura > Bright Aura > Loyal Spirit Orb > Spirit Orb > Undead Energy):
    // the stock code asks for the gross amounts, which exceed the stack limits and hang the farm.
    // EnsureLadder buys only the net shortfall, in batches that fit the stack limits.
    const string LightMap = "necropolis";
    const int LightShop = 422;
    const int UndeadEnergyCap = 10000;
    private List<ShopItem>? lightShop;
    private static readonly int[] LadderIDs = { 6537, 6535, 12311, 12184 };
    private Action? fallbackIngredients;

    private ShopItem? LightItem(int id)
    {
        if (lightShop == null || lightShop.Count == 0)
            lightShop = Core.GetShopItems(LightMap, LightShop);
        return lightShop?.FirstOrDefault(x => x.ID == id);
    }

    // Number of distinct (non ladder, non material) shop items the player already owns.
    private int OwnedLightItems()
    {
        if (lightShop == null || lightShop.Count == 0)
            lightShop = Core.GetShopItems(LightMap, LightShop);
        return (lightShop ?? new List<ShopItem>())
            .Where(x => !LadderIDs.Contains(x.ID) && x.Category != ItemCategory.Item && x.Category != ItemCategory.QuestItem)
            .Select(x => x.ID)
            .Distinct()
            .Count(id => Core.CheckInventory(id, toInv: false));
    }

    private bool EnsureLadder(int id, int target)
    {
        ShopItem? item = LightItem(id);
        if (item == null)
        {
            Core.Logger($"LightMerge ladder: item {id} not found in shop {LightShop}.");
            return false;
        }
        if (target > item.MaxStack)
        {
            Core.Logger($"LightMerge ladder: {item.Name} target {target} clamped to stack limit {item.MaxStack}.");
            target = item.MaxStack;
        }
        if (Bot.Bank.Contains(item.ID))
            Core.Unbank(item.Name);

        if (id == 12184)
            return FarmSpiritOrbs(target);

        int buyFails = 0;
        while (!Bot.ShouldExit)
        {
            int have = Bot.Inventory.GetQuantity(id);
            if (have >= target)
                return true;
            int shortfall = target - have;
            int batch = Math.Min(shortfall, item.MaxStack - have);
            foreach (var r in item.Requirements)
            {
                int rMax = LightItem(r.ID)?.MaxStack ?? (r.ID == 11285 ? UndeadEnergyCap : int.MaxValue);
                batch = Math.Min(batch, rMax / Math.Max(1, r.Quantity));
            }
            if (batch < 1)
            {
                Core.Logger($"LightMerge ladder: cannot fit a batch of {item.Name} into the requirement stack limits.");
                return false;
            }
            Core.Logger(
                $"LightMerge ladder: {item.Name} {have}/{target}, buying {batch} (needs {string.Join(", ", item.Requirements.Select(r => $"{r.Name} x{r.Quantity}"))})"
            );
            foreach (var r in item.Requirements)
            {
                int need = r.Quantity * batch;
                if (Bot.Bank.Contains(r.ID))
                    Core.Unbank(r.ID);
                if (Bot.Inventory.GetQuantity(r.ID) >= need)
                    continue;
                bool ok;
                if (LadderIDs.Contains(r.ID))
                    ok = EnsureLadder(r.ID, need);
                else if (r.ID == 11285)
                    ok = FarmUndeadEnergy(need);
                else
                {
                    Adv.externalItem = r;
                    Adv.externalQuant = need;
                    fallbackIngredients?.Invoke();
                    ok = Core.CheckInventory(r.ID, need);
                }
                if (!ok)
                    return false;
            }
            int before = Bot.Inventory.GetQuantity(id);
            Core.BuyItem(LightMap, LightShop, item.Name, batch, shopItemID: item.ShopItemID);
            Bot.Wait.ForPickup(id);
            if (Bot.Inventory.GetQuantity(id) <= before)
            {
                if (++buyFails >= 3)
                {
                    Core.Logger($"LightMerge ladder: buying {item.Name} failed 3 times, giving up this pass.");
                    return false;
                }
                Core.Sleep(5000);
            }
            else
                buyFails = 0;
        }
        return false;
    }

    // Bounded, self-recovering farms for the ladder leaf (Spirit Orb) and Undead Energy.
    // Stock SoulSearching / BattleUnderB kill until an item arrives, which loops forever
    // (BattleUnderB could never pass the 10000 Undead Energy stack). Every wait below is
    // time-bounded; a 10-min no-progress guard recovers (re-register, whitemap rejoin) and
    // never gives up, so the merge grinds until done.
    private static BattleUnder BattleUnder
    {
        get => _BattleUnder ??= new BattleUnder();
        set => _BattleUnder = value;
    }
    private static BattleUnder _BattleUnder;

    // Live monster with this name (or any live monster when name is null) in the current cell.
    // CurrentAvailableMonsters only covers the current cell; MapMonsters is the fallback.
    private Skua.Core.Models.Monsters.Monster? LiveMonsterHere(string? name)
    {
        foreach (var m in Bot.Monsters.CurrentAvailableMonsters)
            if (m != null && m.HP > 0 && (name == null || string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase)))
                return m;
        foreach (var m in Bot.Monsters.MapMonsters)
            if (
                m != null
                && m.HP > 0
                && m.Cell == Bot.Player.Cell
                && (name == null || string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase))
            )
                return m;
        return null;
    }

    // One bounded attack window (at most `seconds`) in map/cell; stops early when `done` is true.
    private void AttackWindow(string map, string cell, string pad, string? monster, int seconds, Func<bool> done)
    {
        if (!string.Equals(Bot.Map.Name, map, StringComparison.OrdinalIgnoreCase))
            Core.Join(map);
        var window = System.Diagnostics.Stopwatch.StartNew();
        while (!Bot.ShouldExit && window.Elapsed < TimeSpan.FromSeconds(seconds))
        {
            if (done())
                return;
            if (!Bot.Player.Alive)
            {
                Bot.Wait.ForTrue(() => Bot.Player.Alive, 20);
                continue;
            }
            if (!string.Equals(Bot.Map.Name, map, StringComparison.OrdinalIgnoreCase))
                return;
            if (Bot.Player.Cell != cell)
            {
                Bot.Map.Jump(cell, pad);
                Core.Sleep(500);
                continue;
            }
            var m = LiveMonsterHere(monster);
            if (m != null && (!Bot.Player.HasTarget || Bot.Player.Target?.HP <= 0))
                Bot.Combat.Attack(m.MapID);
            Core.Sleep(500);
        }
    }

    // Bounded soul kill (stock kills until the temp item arrives): at most 90 s.
    private bool SoulKill(string map, string cell, string pad, string monster, string soul)
    {
        if (Bot.TempInv.Contains(soul))
            return true;
        var window = System.Diagnostics.Stopwatch.StartNew();
        while (!Bot.ShouldExit && window.Elapsed < TimeSpan.FromSeconds(90))
        {
            AttackWindow(map, cell, pad, monster, 90, () => Bot.TempInv.Contains(soul) || window.Elapsed >= TimeSpan.FromSeconds(90));
            if (Bot.TempInv.Contains(soul))
                return true;
            Core.Sleep(500);
        }
        return Bot.TempInv.Contains(soul);
    }

    private void RegisterSoulQuests()
    {
        Core.AddDrop("Spirit Orb", "Undead Essence", "Bone Dust", "Undead Energy", "Cavern Celestite");
        Core.EquipClass(ClassType.Solo);
        Core.RegisterQuests(2082, 2083, 939);
    }

    // Bounded copy of CoreBLOD.SoulSearching (quests 939 + 2082 + 2083).
    private bool FarmSpiritOrbs(int target)
    {
        int cap = LightItem(12184)?.MaxStack ?? 65000;
        if (cap <= 0 || cap > 65000)
            cap = 65000;
        target = Math.Min(target, cap);
        if (Core.CheckInventory(12184, target))
            return true;

        if (!Bot.Quests.IsUnlocked(939))
            BattleUnder.BattleUnderC();

        RegisterSoulQuests();
        Core.FarmingLogger("Spirit Orb", target);

        int last = Bot.Inventory.GetQuantity("Spirit Orb");
        int stalls = 0;
        var sinceProgress = System.Diagnostics.Stopwatch.StartNew();
        var sinceReport = System.Diagnostics.Stopwatch.StartNew();
        while (!Bot.ShouldExit && !Core.CheckInventory(12184, target))
        {
            SoulKill("battleunderc", "r5", "Left", "Crystalized Jellyfish", "Jellyfish Soul");
            SoulKill("battleundera", "r7", "Left", "Bone Terror", "Bone Terror Soul");
            SoulKill("battleunderb", "r3", "Right", "Undead Champion", "Undead Champion Soul");
            Bot.Wait.ForPickup("Spirit Orb");
            ConvertSpareUndeadEnergy(target);
            GrindGuard("Spirit Orb", target, ref last, sinceProgress, sinceReport, ref stalls, RegisterSoulQuests);
        }
        Core.CancelRegisteredQuests();
        return Core.CheckInventory(12184, target);
    }

    // Spare Undead Energy (>= 5000, keeping 500) -> Spirit Orbs in shop 422, only when the
    // Spirit Orb entry needs nothing but Undead Energy.
    private void ConvertSpareUndeadEnergy(int orbTarget)
    {
        ShopItem? so = LightItem(12184);
        if (so == null || so.Requirements.Count == 0 || !so.Requirements.All(r => r.ID == 11285))
            return;
        int ue = Bot.Inventory.GetQuantity(11285);
        if (ue < 5000)
            return;
        int perOrb = Math.Max(1, so.Requirements.Sum(r => r.Quantity));
        int owned = Bot.Inventory.GetQuantity(12184);
        int n = Math.Min((ue - 500) / perOrb, so.MaxStack - owned);
        n = Math.Min(n, orbTarget - owned);
        if (n <= 0)
            return;
        Core.Logger($"LightMerge: converting {n * perOrb} spare Undead Energy into {n} Spirit Orb.");
        Core.BuyItem(LightMap, LightShop, so.Name, n, shopItemID: so.ShopItemID);
        Bot.Wait.ForPickup(12184);
        RegisterSoulQuests();
    }

    private void RegisterUndeadEnergy()
    {
        Core.AddDrop("Undead Energy");
        Core.EquipClass(ClassType.Farm);
    }

    // Bounded replacement for the stock Undead Energy farm, capped at the stack limit.
    private bool FarmUndeadEnergy(int target)
    {
        if (target > UndeadEnergyCap)
        {
            Core.Logger($"LightMerge: Undead Energy target {target} capped at {UndeadEnergyCap} (stack limit).");
            target = UndeadEnergyCap;
        }
        if (Core.CheckInventory(11285, target))
            return true;
        if (!Core.isCompletedBefore(2084))
            Farm.BattleUnderB("Undead Energy", 1);

        RegisterUndeadEnergy();
        Core.FarmingLogger("Undead Energy", target);

        int last = Bot.Inventory.GetQuantity("Undead Energy");
        int stalls = 0;
        var sinceProgress = System.Diagnostics.Stopwatch.StartNew();
        var sinceReport = System.Diagnostics.Stopwatch.StartNew();
        while (!Bot.ShouldExit && !Core.CheckInventory(11285, target))
        {
            var window = System.Diagnostics.Stopwatch.StartNew();
            AttackWindow("battleunderb", "Enter", "Spawn", null, 60, () => Core.CheckInventory(11285, target) || window.Elapsed >= TimeSpan.FromSeconds(60));
            Bot.Wait.ForPickup("Undead Energy");
            GrindGuard("Undead Energy", target, ref last, sinceProgress, sinceReport, ref stalls, RegisterUndeadEnergy);
        }
        return Core.CheckInventory(11285, target);
    }

    // Progress report (at most every 2 min, only on change) and stall recovery. Never gives up.
    private void GrindGuard(
        string item,
        int target,
        ref int last,
        System.Diagnostics.Stopwatch sinceProgress,
        System.Diagnostics.Stopwatch sinceReport,
        ref int stalls,
        Action reregister
    )
    {
        int now = Bot.Inventory.GetQuantity(item);
        if (now != last)
        {
            bool gained = now > last;
            last = now;
            if (gained)
            {
                stalls = 0;
                sinceProgress.Restart();
            }
            if (sinceReport.Elapsed >= TimeSpan.FromMinutes(2))
            {
                Core.FarmingLogger(item, target);
                sinceReport.Restart();
            }
            if (gained)
                return;
        }
        if (sinceProgress.Elapsed < TimeSpan.FromMinutes(10))
            return;
        Core.Logger(
            $"LightMerge: no new {item} for 10 min ({now}/{target}). Map {Bot.Map.Name}, cell {Bot.Player.Cell}, "
                + $"alive {Bot.Player.Alive}, 939 in progress {Bot.Quests.IsInProgress(939)}, "
                + $"Undead Essence {Bot.Inventory.GetQuantity("Undead Essence")}, Bone Dust {Bot.Inventory.GetQuantity("Bone Dust")}, "
                + $"Undead Energy {Bot.Inventory.GetQuantity("Undead Energy")}, stalls in a row {stalls + 1}."
        );
        Core.CancelRegisteredQuests();
        Core.Join("whitemap");
        Core.Sleep(5000);
        stalls++;
        if (stalls >= 3)
        {
            Core.Logger("LightMerge: repeated stalls, pausing 60 s before retrying.");
            Core.Sleep(60000);
        }
        reregister();
        last = Bot.Inventory.GetQuantity(item);
        sinceProgress.Restart();
    }

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange(
            new[]
            {
                "Golden Daimyo Armor",
                "Undead Energy",
                "Basic Weapon Kit",
                "Almighty Aluminum of Destiny",
                "Blessed Barium of Destiny",
                "Glorious Gold of Destiny",
                "Immortal Iron of Destiny",
                "Celestial Copper of Destiny",
                "Sanctified Silver of Destiny",
                "Advanced Weapon Kit",
                "Ultimate Weapon Kit",
                "Twilly Puppy Saddle",
                "Twig Puppy Saddle",
                "Zorbak Puppy Saddle",
            }
        );
        Core.BankingBlackList.AddRange(
            new[] { "Spirit Orb", "Loyal Spirit Orb", "Bright Aura", "Brilliant Aura", "Undead Essence", "Bone Dust" }
        );
        Core.SetOptions();

        BuyAllMerge();
        Core.SetOptions(false);
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        //Only edit the map and shopID here
        foreach (string ladderName in new[] { "Brilliant Aura", "Bright Aura", "Loyal Spirit Orb", "Spirit Orb" })
            if (!Adv.MergeItemisinShopExceptions.Contains(ladderName))
                Adv.MergeItemisinShopExceptions.Add(ladderName);
        fallbackIngredients = findIngredients;
        int ownedBefore = OwnedLightItems();
        Adv.StartBuyAllMerge("necropolis", 422, findIngredients, buyOnlyThis, buyMode: buyMode);
        // A ladder purchase can eat a requirement of a sibling item, so repeat the pass while it gains items.
        mergeOptionsEnum mode =
            buyMode ?? (Bot.Config != null ? Bot.Config.Get<mergeOptionsEnum>("Generic", "mode") : mergeOptionsEnum.all);
        int prevOwned = ownedBefore;
        for (int pass = 2; pass <= 20 && !Bot.ShouldExit; pass++)
        {
            int nowOwned = OwnedLightItems();
            if (nowOwned <= prevOwned)
            {
                Core.Logger($"LightMerge: pass {pass - 1} bought nothing new, stopping.");
                break;
            }
            prevOwned = nowOwned;
            Core.Logger($"LightMerge: starting pass {pass}");
            Adv.StartBuyAllMerge("necropolis", 422, findIngredients, buyOnlyThis, buyMode: mode);
        }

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

                case "Advanced Weapon Kit":
                    CoreBLOD.AdvancedWK(quant);
                    break;

                case "Ultimate Weapon Kit":
                    CoreBLOD.UltimateWK(quant: quant);
                    break;

                case "Basic Weapon Kit":
                    CoreBLOD.BasicWK(quant);
                    break;

                case "Golden Daimyo Armor":
                    if (!Core.IsMember)
                    {
                        Core.Logger(
                            "Membership Required to start the `Golden Armored Daimyo [2079] Quest."
                        );
                        break;
                    }
                    if (!Core.CheckInventory("Golden Scarab"))
                    {
                        Core.Logger("LightMerge: Golden Daimyo Armor needs the pet Golden Scarab (quest 2079), not owned - skipping.");
                        break;
                    }
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        Core.EnsureAccept(2079);
                        Core.HuntMonster("mafic", "Living Fire", "Heart of Flame", 15);
                        Core.HuntMonster("greenguardwest", "Black Knight", "Black Metal Armor");
                        Core.EnsureComplete(2079);
                        Bot.Wait.ForPickup(req.Name);
                    }
                    Core.CancelRegisteredQuests();
                    break;

                case "Undead Energy":
                    FarmUndeadEnergy(quant);
                    break;

                case "Brilliant Aura":
                case "Bright Aura":
                case "Loyal Spirit Orb":
                case "Spirit Orb":
                    EnsureLadder(req.ID, quant);
                    break;

                #region metals
                case "Sanctified Silver of Destiny":
                    CoreBLOD.UpgradeMetal(MineCraftingMetalsEnum.Silver);
                    break;
                case "Immortal Iron of Destiny":
                    CoreBLOD.UpgradeMetal(MineCraftingMetalsEnum.Iron);
                    break;
                case "Glorious Gold of Destiny":
                    CoreBLOD.UpgradeMetal(MineCraftingMetalsEnum.Gold);
                    break;
                case "Celestial Copper of Destiny":
                    CoreBLOD.UpgradeMetal(MineCraftingMetalsEnum.Copper);
                    break;
                case "Blessed Barium of Destiny":
                    CoreBLOD.UpgradeMetal(MineCraftingMetalsEnum.Barium);
                    break;
                case "Almighty Aluminum of Destiny":
                    CoreBLOD.UpgradeMetal(MineCraftingMetalsEnum.Aluminum);
                    break;
                #endregion metals

                case "Twilly Puppy Saddle":
                case "Twig Puppy Saddle":
                case "Zorbak Puppy Saddle":
                    if (!Core.IsMember) // Daimyo
                    {
                        Core.Logger("Membership Required to buy \"daimyo (pet)\" for this item.");
                        break;
                    }
                    else
                        Adv.BuyItem("necropolis", 422, 152);
                    Core.FarmingLogger(req.Name, quant);
                    Core.EquipClass(ClassType.Farm);
                    while (!Bot.ShouldExit && !Core.CheckInventory(req.Name, quant))
                    {
                        Core.EnsureAccept(5132);
                        Core.KillMonster("castleundead", "Enter", "Left", "Skeletal Warrior", "Undead Head", 10);
                        Core.EnsureComplete(5132, req.ID);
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
            "6673",
            "Armored Daimyo Battlepet",
            "Mode: [select] only\nShould the bot buy \"Armored Daimyo Battlepet\" ?",
            false
        ),
        new Option<bool>(
            "12184",
            "Spirit Orb",
            "Mode: [select] only\nShould the bot buy \"Spirit Orb\" ?",
            false
        ),
        new Option<bool>(
            "12513",
            "Daggers of Destiny",
            "Mode: [select] only\nShould the bot buy \"Daggers of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "12516",
            "Blade of Destiny",
            "Mode: [select] only\nShould the bot buy \"Blade of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "12517",
            "Broadsword of Destiny",
            "Mode: [select] only\nShould the bot buy \"Broadsword of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "12512",
            "Scythe of Destiny",
            "Mode: [select] only\nShould the bot buy \"Scythe of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "12520",
            "Mace of Destiny",
            "Mode: [select] only\nShould the bot buy \"Mace of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "12510",
            "Bow of Destiny",
            "Mode: [select] only\nShould the bot buy \"Bow of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "12689",
            "Bright Bow of Destiny",
            "Mode: [select] only\nShould the bot buy \"Bright Bow of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "12691",
            "Bright Daggers of Destiny",
            "Mode: [select] only\nShould the bot buy \"Bright Daggers of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "12693",
            "Bright Mace of Destiny",
            "Mode: [select] only\nShould the bot buy \"Bright Mace of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "12695",
            "Bright Scythe of Destiny",
            "Mode: [select] only\nShould the bot buy \"Bright Scythe of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "12697",
            "Bright Broadsword of Destiny",
            "Mode: [select] only\nShould the bot buy \"Bright Broadsword of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "12742",
            "Bright Blade of Destiny",
            "Mode: [select] only\nShould the bot buy \"Bright Blade of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "14468",
            "Blinding Bow of Destiny",
            "Mode: [select] only\nShould the bot buy \"Blinding Bow of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "14469",
            "Blinding Daggers of Destiny",
            "Mode: [select] only\nShould the bot buy \"Blinding Daggers of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "14470",
            "Blinding Mace of Destiny",
            "Mode: [select] only\nShould the bot buy \"Blinding Mace of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "14471",
            "Blinding Scythe of Destiny",
            "Mode: [select] only\nShould the bot buy \"Blinding Scythe of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "14472",
            "Blinding Broadsword of Destiny",
            "Mode: [select] only\nShould the bot buy \"Blinding Broadsword of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "14473",
            "Blinding Blade of Destiny",
            "Mode: [select] only\nShould the bot buy \"Blinding Blade of Destiny\" ?",
            false
        ),
        new Option<bool>(
            "35248",
            "Twilly MoglinRider Daimyo",
            "Mode: [select] only\nShould the bot buy \"Twilly MoglinRider Daimyo\" ?",
            false
        ),
        new Option<bool>(
            "35249",
            "Twig MoglinRider Daimyo",
            "Mode: [select] only\nShould the bot buy \"Twig MoglinRider Daimyo\" ?",
            false
        ),
        new Option<bool>(
            "35250",
            "Zorbak MoglinRider Daimyo",
            "Mode: [select] only\nShould the bot buy \"Zorbak MoglinRider Daimyo\" ?",
            false
        ),
        new Option<bool>(
            "152",
            "Daimyo",
            "Mode: [select] only\nShould the bot buy \"Daimyo\" ?",
            false
        ),
    };
}
