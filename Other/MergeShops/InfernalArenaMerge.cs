/*
name: Infernal Arena Merge
description: This bot will farm the items belonging to the selected mode for the Infernal Arena Merge [2334] in /infernalarena
tags: infernal, arena, merge, infernalarena, tainted, naal, cervus, malus, skull, krampus, claws, defiler, scythe, azalith, fallen, crown, , great, wings, divine, wanderer, wanderers, circlet, champions, mantle, guidance, spear, grace, serene, sharpshooter, bow, celestial, dire, engineers, horns
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/Story/QueenofMonsters/Extra/InfernalArena.cs
//cs_include Scripts/Story/QueenofMonsters/Extra/CelestialArena.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class InfernalArenaMerge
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

    private static InfernalArena IA
    {
        get => _IA ??= new InfernalArena();
        set => _IA = value;
    }
    private static InfernalArena _IA;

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
                "Tainted Blade of Na'al",
                "Champion's Seal",
                "Tainted Dagger of Na'al",
                "Cervus Dente",
                "Infernal Krampus' Claw",
                "Infernal Emblem",
                "Axe of the Infernal Defiler",
                "Infernal Incantation",
                "Scythe Shard",
                "Duo's Dinner",
                "Infernal Badge",
                "Scythe of Azalith",
            }
        );
        Core.SetOptions();

        BuyAllMerge();
        Core.SetOptions(false);
    }

    // Stock HuntMonster never returns when the class cannot beat the boss, so one boss could hold the merge forever.
    // The helpers below give each boss a class chain + rotation (taken from Prototypes/InfernalArenaLW.cs), with the
    // stock CBO Solo class as the last fallback. They wear gear that already carries the preferred enhancement
    // (inventory first, then bank; never enhances anything) and use potions (bought once per boss attempt with gold
    // when missing and affordable). FightForItem/FightAttempt bound each fight.
    private sealed class BossPlan
    {
        public string ClassName = ""; // exact class item name; "" = use CboClass
        public ClassType? CboClass; // stock CBO class for Krampus/Defiler/Mage
        public string Combo = ""; // "" = class default advanced skills
        public Func<string>? ComboSelector;
        public Action? Mechanics;
        public bool AttackWithoutTarget;
        public bool Revitalize;
        public int[] Capes = Array.Empty<int>();
        public int[] Helms = Array.Empty<int>();
        public (int pattern, int proc)[] Weapons = Array.Empty<(int pattern, int proc)>();
    }

    private static readonly HashSet<string> GivenUp = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> potionsTriedThisAttempt = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> potionsSkippedLogged = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, BossPlan[]>? _plans;
    private Dictionary<string, BossPlan[]> Plans => _plans ??= BuildPlans();

    private void UseConditionalSkill(int skill)
    {
        if (Bot.Skills.CanUseSkill(skill))
            Bot.Skills.UseSkill(skill);
    }

    private bool PlayerHealthBelow(double percentage) =>
        Bot.Player.Health < Bot.Player.MaxHealth * percentage;

    private Dictionary<string, BossPlan[]> BuildPlans()
    {
        int[] apCape = { (int)CapeSpecial.Penitence, (int)CapeSpecial.Vainglory, (int)EnhancementType.Lucky };
        int[] apHelm = { (int)EnhancementType.Lucky, (int)HelmSpecial.Forge };
        (int, int)[] apWeapon =
        {
            ((int)EnhancementType.Lucky, (int)WeaponSpecial.Health_Vamp),
            (0, (int)WeaponSpecial.Valiance),
            (0, (int)WeaponSpecial.Ravenous),
        };
        int[] vhCape = { (int)CapeSpecial.Vainglory, (int)EnhancementType.Lucky };
        int[] vhHelm = { (int)HelmSpecial.Anima, (int)HelmSpecial.Forge };
        (int, int)[] vhWeapon =
        {
            (0, (int)WeaponSpecial.Ravenous),
            ((int)EnhancementType.Lucky, (int)WeaponSpecial.Health_Vamp),
        };
        int[] shCape = { (int)CapeSpecial.Absolution, (int)CapeSpecial.Vainglory };
        int[] shHelm = { (int)EnhancementType.Wizard, (int)HelmSpecial.Forge };
        (int, int)[] shWeapon =
        {
            (0, (int)WeaponSpecial.Elysium),
            (0, (int)WeaponSpecial.Ravenous),
        };
        int[] ldkCape = { (int)CapeSpecial.Vainglory, (int)CapeSpecial.Penitence, (int)EnhancementType.Lucky };
        int[] ldkHelm = { (int)HelmSpecial.Forge, (int)HelmSpecial.Vim };
        (int, int)[] ldkWeapon =
        {
            (0, (int)WeaponSpecial.Ravenous),
            (0, (int)WeaponSpecial.Valiance),
            ((int)EnhancementType.Lucky, (int)WeaponSpecial.Health_Vamp),
        };
        int[] caCape = { (int)CapeSpecial.Vainglory, (int)EnhancementType.Lucky };
        int[] caHelm = { (int)HelmSpecial.Forge };
        (int, int)[] caWeapon =
        {
            (0, (int)WeaponSpecial.Valiance),
            (0, (int)WeaponSpecial.Ravenous),
        };

        BossPlan Ap(string combo, Action? mech = null, Func<string>? sel = null, bool rev = false) =>
            new() { ClassName = "ArchPaladin", Combo = combo, Mechanics = mech, ComboSelector = sel, Revitalize = rev, Capes = apCape, Helms = apHelm, Weapons = apWeapon };
        BossPlan Vh(string name, bool awt = false, bool rev = false) =>
            new() { ClassName = name, AttackWithoutTarget = awt, Revitalize = rev, Capes = vhCape, Helms = vhHelm, Weapons = vhWeapon };
        BossPlan Ldk(string name) =>
            new() { ClassName = name, Capes = ldkCape, Helms = ldkHelm, Weapons = ldkWeapon };
        BossPlan Cbo(ClassType type) => new() { CboClass = type };

        return new Dictionary<string, BossPlan[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["Deadly Duo"] = new[]
            {
                Ap("1 | 2 | 4", () => { if (Bot.Player.HasTarget && Bot.Target.HasActiveAura("Eating")) UseConditionalSkill(3); }),
                Vh("Void Highlord"),
                Cbo(ClassType.Solo),
            },
            ["Cervus Malus"] = new[]
            {
                Ap("3 | 1 | 4", () => { if (!Bot.Self.HasActiveAura("Contrarium")) UseConditionalSkill(2); }),
                Ldk("Legion DoomKnight"),
                Ldk("Classic Legion DoomKnight"),
                Cbo(ClassType.Solo),
            },
            ["Key of Sholemoh"] = new[]
            {
                Ap("3 | 1 | 4", () => { if (PlayerHealthBelow(0.50)) UseConditionalSkill(2); }, rev: true),
                Vh("Void Highlord", rev: true),
                Cbo(ClassType.Solo),
            },
            ["Azalith's Scythe"] = new[]
            {
                new BossPlan
                {
                    ClassName = "Shaman",
                    Combo = "1 | 2",
                    AttackWithoutTarget = true,
                    Revitalize = true,
                    Capes = shCape,
                    Helms = shHelm,
                    Weapons = shWeapon,
                    Mechanics = () =>
                    {
                        if (Bot.Player.HasTarget && (Bot.Target.GetAura("Elemental Embrace")?.RemainingTime ?? 0) <= 5)
                            UseConditionalSkill(4);
                    },
                },
                Vh("Void Highlord", awt: true, rev: true),
                new BossPlan { ClassName = "Lord of Order", AttackWithoutTarget = true },
                Cbo(ClassType.Solo),
            },
            ["Na'al"] = new[]
            {
                Ap(
                    "1",
                    () =>
                    {
                        if (Bot.Player.HasTarget && Bot.Target.HasActiveAura("Restrained"))
                            return;
                        if (Bot.Self.HasActiveAura("Veni"))
                            UseConditionalSkill(3);
                        else if (Bot.Self.HasActiveAura("Vidi"))
                            UseConditionalSkill(4);
                        else if (PlayerHealthBelow(0.67))
                            UseConditionalSkill(2);
                    },
                    () => Bot.Player.HasTarget && Bot.Target.HasActiveAura("Restrained") ? "1 | 2" : "1"
                ),
                Vh("Void Highlord (IoDA)", rev: true),
                Vh("Void Highlord", rev: true),
                new BossPlan { ClassName = "Chaos Avenger", Capes = caCape, Helms = caHelm, Weapons = caWeapon },
                Cbo(ClassType.Solo),
            },
            ["Infernal Krampus"] = new[] { Cbo(ClassType.Solo) },
            ["Destructive Defiler"] = new[] { Cbo(ClassType.Solo) },
            ["Infernal Mage"] = new[] { Cbo(ClassType.Farm) },
        };
    }

    // Leaves combat before equipping (equipping mid-combat fails). Bounded: <= 10 s.
    private void LeaveCombatBounded()
    {
        if (!Bot.Player.InCombat)
            return;
        Bot.Map.Jump("Enter", "Spawn", autoCorrect: false);
        Bot.Wait.ForTrue(() => !Bot.Player.InCombat, 100);
        long started = Environment.TickCount64;
        while (!Bot.ShouldExit && Bot.Player.InCombat && Environment.TickCount64 - started < 10_000)
            Bot.Sleep(100);
    }

    // Equips the class of this plan. Returns false when it is not owned or could not be equipped.
    private bool EquipPlanClass(BossPlan plan, out string className)
    {
        className = plan.ClassName;
        if (plan.CboClass.HasValue)
        {
            LeaveCombatBounded();
            Core.EquipClass(plan.CboClass.Value);
            className = Bot.Player.CurrentClass?.Name ?? "";
            return !string.IsNullOrEmpty(className);
        }

        if (!Core.CheckInventory(plan.ClassName))
        {
            Core.Logger($"{plan.ClassName} not owned; skipping this class.");
            return false;
        }

        LeaveCombatBounded();
        Core.Equip(plan.ClassName);
        Bot.Wait.ForItemEquip(plan.ClassName);
        if (!string.Equals(Bot.Player.CurrentClass?.Name, plan.ClassName, StringComparison.OrdinalIgnoreCase))
        {
            Core.Logger($"{plan.ClassName} could not be equipped; skipping this class.");
            return false;
        }

        InventoryItem? classItem = Bot.Inventory.Items.FirstOrDefault(i => i.Equipped && i.Category == ItemCategory.Class);
        if (classItem != null)
            Core.Logger($"Class {classItem.Name}: enhancement pattern {classItem.EnhancementPatternID} (left untouched).");
        return true;
    }

    // Equip-only gear swap: picks owned items that already carry a preferred enhancement. Never enhances.
    private void EquipEnhancedGear(BossPlan plan)
    {
        if (plan.Capes.Length == 0 && plan.Helms.Length == 0 && plan.Weapons.Length == 0)
            return;

        LeaveCombatBounded();
        EquipSlot("Cape", plan.Capes.Select(p => (p, -1)).ToArray(), i => i.Category == ItemCategory.Cape);
        EquipSlot("Helm", plan.Helms.Select(p => (p, -1)).ToArray(), i => i.Category == ItemCategory.Helm);
        EquipSlot("Weapon", plan.Weapons, i => string.Equals(i.ItemGroup, "Weapon", StringComparison.OrdinalIgnoreCase));
    }

    // prefs: (patternID, procID). pattern 0 = any pattern, proc -1 = ignore proc.
    private void EquipSlot(string slot, (int pattern, int proc)[] prefs, Func<InventoryItem, bool> inSlot)
    {
        InventoryItem? equipped = Bot.Inventory.Items.FirstOrDefault(i => i.Equipped && inSlot(i));
        bool isWeapon = slot == "Weapon";

        bool Matches(InventoryItem i, (int pattern, int proc) pref) =>
            (!i.Upgrade || Bot.Player.IsMember)
            && inSlot(i)
            && (pref.pattern == 0 || i.EnhancementPatternID == pref.pattern)
            && (pref.proc < 0 || i.ProcID == pref.proc);

        InventoryItem? Best(IEnumerable<InventoryItem> items, (int pattern, int proc) pref)
        {
            IEnumerable<InventoryItem> c = items.Where(i => Matches(i, pref));
            return isWeapon
                ? c.OrderByDescending(i => i.EnhancementLevel).ThenByDescending(i => Core.GetBoostFloat(i, "dmgAll")).FirstOrDefault()
                : c.OrderByDescending(i => i.EnhancementLevel).FirstOrDefault();
        }

        foreach ((int pattern, int proc) pref in prefs)
        {
            InventoryItem? pick = Best(Bot.Inventory.Items, pref);
            if (pick == null)
            {
                if (!Bot.Bank.Loaded)
                {
                    if (Bot.Flash.GetGameObject("ui.mcPopup.currentLabel") != "\"Bank\"")
                        Bot.Bank.Open();
                    Bot.Bank.Load(waitForLoad: false);
                    Bot.Wait.ForBankLoad(20);
                }
                InventoryItem? banked = Best(Bot.Bank.Items, pref);
                if (banked != null && Core.InventoryBagFreeSlots > 0)
                {
                    int id = banked.ID;
                    Bot.Bank.EnsureToInventory(id);
                    Bot.Wait.ForTrue(() => Bot.Inventory.Items.Any(i => i.ID == id), 20);
                    pick = Bot.Inventory.Items.FirstOrDefault(i => i.ID == id);
                }
            }
            if (pick == null)
                continue;

            if (pick.Equipped)
            {
                Core.Logger($"{slot}: {pick.Name} already equipped (pattern {pick.EnhancementPatternID}, proc {pick.ProcID}).");
                return;
            }

            Core.Equip(pick.ID);
            Bot.Wait.ForItemEquip(pick.ID);
            if (Bot.Inventory.IsEquipped(pick.ID))
            {
                Core.Logger($"{slot}: {pick.Name} equipped from inventory (pattern {pick.EnhancementPatternID}, proc {pick.ProcID}).");
                return;
            }
            Core.Logger($"{slot}: {pick.Name} could not be equipped; trying the next preference.");
        }

        Core.Logger($"{slot}: none owned; keeping {equipped?.Name ?? "current item"} (not enhancing).");
    }

    // Uses Fate Tonic, Potent Battle/Revitalize Elixir and Felicitous Philtre. A missing potion is bought
    // (like InfernalArenaLW) only when gold covers it, at most once per potion per attempt (newAttempt = true
    // starts a new attempt and clears that memory). Re-calling with newAttempt = false after a death only re-applies.
    private void UsePotions(BossPlan plan, bool newAttempt = false)
    {
        if (newAttempt)
            potionsTriedThisAttempt.Clear();

        string elixir = plan.Revitalize ? "Potent Revitalize Elixir" : "Potent Battle Elixir";
        PreparePotion("Fate Tonic", "Gold Voucher 500k", 4, 500_000, 10, requiredAlchemyRank: 8);
        PreparePotion(elixir, "Gold Voucher 500k", plan.Revitalize ? 8 : 4, 500_000, plan.Revitalize ? 20 : 8);
        PreparePotion("Felicitous Philtre", "Gold Voucher 100k", 2, 100_000, 25);

        ApplyPotion("Fate Tonic", "Fate");
        ApplyPotion(elixir, elixir);
        ApplyPotion("Felicitous Philtre", "Felicitous Philtre");
    }

    private void PotionSkipped(string item, string reason)
    {
        if (potionsSkippedLogged.Add(item + "|" + reason))
            Core.Logger($"{item} skipped: {reason}. Continuing without it.");
    }

    private void PreparePotion(string itemName, string voucherName, int voucherQuantity, int voucherCost, int purchaseQuantity, int requiredAlchemyRank = 0)
    {
        try
        {
            if (Bot.Inventory.Contains(itemName))
                return;
            if (!potionsTriedThisAttempt.Add(itemName))
                return; // already tried (moved or bought) once this attempt

            if (Bot.Bank.Contains(itemName))
            {
                if (Core.InventoryBagFreeSlots <= 0)
                {
                    PotionSkipped(itemName, "no free inventory slot to move it from the bank");
                    return;
                }
                Bot.Bank.EnsureToInventory(itemName);
                Bot.Wait.ForTrue(() => Bot.Inventory.Contains(itemName), 20);
                if (!Bot.Inventory.Contains(itemName))
                    PotionSkipped(itemName, "it could not be moved from the bank");
                return;
            }

            if (requiredAlchemyRank > 0 && !Bot.Reputation.HasRank("Alchemy", requiredAlchemyRank))
            {
                PotionSkipped(itemName, $"Alchemy rank {requiredAlchemyRank} is required");
                return;
            }

            bool voucherNeedsSlot = !Bot.Inventory.Contains(voucherName);
            int requiredSlots = voucherNeedsSlot ? 2 : 1;
            if (Core.InventoryBagFreeSlots < requiredSlots)
            {
                PotionSkipped(itemName, $"{requiredSlots} free inventory slots are required");
                return;
            }

            if (Bot.Bank.Contains(voucherName))
            {
                Bot.Bank.EnsureToInventory(voucherName);
                Bot.Wait.ForTrue(() => Bot.Inventory.Contains(voucherName), 20);
            }

            int missingVouchers = Math.Max(0, voucherQuantity - Bot.Inventory.GetQuantity(voucherName));
            int requiredGold = missingVouchers * voucherCost;
            if (Bot.Player.Gold < requiredGold)
            {
                PotionSkipped(itemName, $"low gold ({Bot.Player.Gold:N0} of {requiredGold:N0} needed for vouchers)");
                return;
            }

            Core.Join("alchemyacademy");
            Bot.Shops.Load(2036);
            if (!Bot.Shops.IsLoaded || Bot.Shops.ID != 2036)
            {
                PotionSkipped(itemName, "the potion shop could not be loaded");
                return;
            }

            if (missingVouchers > 0)
            {
                Bot.Shops.BuyItem(voucherName, missingVouchers);
                Bot.Wait.ForTrue(() => Bot.Inventory.GetQuantity(voucherName) >= voucherQuantity, 20);
            }
            if (Bot.Inventory.GetQuantity(voucherName) < voucherQuantity)
            {
                PotionSkipped(itemName, "the required vouchers could not be purchased");
                return;
            }

            Core.BuyItem("alchemyacademy", 2036, itemName, purchaseQuantity);
            Bot.Wait.ForTrue(() => Bot.Inventory.Contains(itemName), 20);
            if (!Bot.Inventory.Contains(itemName))
                PotionSkipped(itemName, "it could not be purchased");
        }
        catch (Exception ex)
        {
            Bot.Log($"Potion preparation failed for {itemName}: {ex}");
            PotionSkipped(itemName, "preparation failed");
        }
    }

    private void ApplyPotion(string itemName, string auraName)
    {
        try
        {
            if (Bot.Self.HasActiveAura(auraName) || !Bot.Inventory.Contains(itemName))
                return;

            Bot.Inventory.EquipUsableItem(itemName);
            Bot.Wait.ForItemEquip(itemName);
            if (!Bot.Inventory.IsEquipped(itemName))
            {
                PotionSkipped(itemName, "it could not be equipped");
                return;
            }
            Bot.Sleep(500);

            for (int attempt = 0; attempt < 3 && !Bot.ShouldExit; attempt++)
            {
                int before = Bot.Inventory.GetQuantity(itemName);
                Core.UsePotion();
                long started = Environment.TickCount64;
                while (!Bot.ShouldExit && Environment.TickCount64 - started < 1500)
                {
                    if (Bot.Self.HasActiveAura(auraName) || Bot.Inventory.GetQuantity(itemName) < before)
                        return;
                    Bot.Sleep(50);
                }
                Bot.Sleep(250);
            }
            PotionSkipped(itemName, "its effect could not be verified");
        }
        catch (Exception ex)
        {
            Bot.Log($"Potion use failed for {itemName}: {ex}");
            PotionSkipped(itemName, "use failed");
        }
    }

    // Bounded boss fight. Budgets per class attempt: no new item for AttemptNoItemMinutes, or AttemptMaxDeaths
    // deaths since the last new item, or two StallMinutes stalls in a row (the first one rejoins via whitemap) fail
    // the class and the next class in Plans[boss] is tried. After all classes, or TotalMaxMinutes for one call, the
    // boss goes into GivenUp for this run and the merge moves on. Never stops the bot.
    // CoreBots' hunt/kill/find/jump helpers are kept out: they never return, stop the bot, or loop unbounded.
    private const int AttemptNoItemMinutes = 15;
    private const int AttemptMaxDeaths = 5;
    private const int StallMinutes = 3;
    private const int TotalMaxMinutes = 90;
    private const int ReportMinutes = 10;
    private const string ArenaMap = "infernalarena";

    private enum AttemptResult
    {
        Got,
        ClassFailed,
        GiveUp,
    }

    private bool FightForItem(string boss, string item, int quant)
    {
        if (Core.CheckInventory(item, quant))
            return true;
        if (GivenUp.Contains(boss))
        {
            Core.Logger($"Skipping {boss} for \"{item}\": already gave up on it this run.");
            return false;
        }
        if (!Plans.TryGetValue(boss, out BossPlan[]? plans) || plans.Length == 0)
        {
            Core.Logger($"No fight plan for {boss}; gave up on it.");
            GivenUp.Add(boss);
            return false;
        }

        Core.AddDrop(item);
        var total = System.Diagnostics.Stopwatch.StartNew();
        int owned = 0;
        foreach (BossPlan plan in plans)
        {
            if (Bot.ShouldExit)
                return false;
            if (total.Elapsed.TotalMinutes >= TotalMaxMinutes)
                break;
            if (!EquipPlanClass(plan, out string className))
                continue;
            owned++;

            Core.Logger($"Fighting {boss} for \"{item}\" with {className} (class {owned}; gives up on the class after {AttemptNoItemMinutes} min without a drop or {AttemptMaxDeaths} deaths, on the boss after {TotalMaxMinutes} min).");
            AttemptResult result = FightAttempt(plan, className, boss, item, quant, total);
            if (result == AttemptResult.Got)
                return true;
            if (result == AttemptResult.GiveUp || Bot.ShouldExit)
                break;
        }

        if (Bot.ShouldExit)
            return false;
        if (Core.CheckInventory(item, quant))
            return true;
        string why = owned == 0
            ? "none of its classes are owned"
            : total.Elapsed.TotalMinutes >= TotalMaxMinutes ? $"{TotalMaxMinutes} min passed" : "every owned class failed";
        Core.Logger($"Gave up on {boss} for \"{item}\" ({Bot.Inventory.GetQuantity(item)}/{quant}): {why}. Skipping it for this run.");
        GivenUp.Add(boss);
        return false;
    }

    private AttemptResult FightAttempt(BossPlan plan, string className, string boss, string item, int quant, System.Diagnostics.Stopwatch total)
    {
        bool previousAttackWithoutTarget = Bot.Options.AttackWithoutTarget;
        string activeCombo = plan.Combo;
        var attempt = System.Diagnostics.Stopwatch.StartNew();
        var sinceItem = System.Diagnostics.Stopwatch.StartNew();
        var sinceProgress = System.Diagnostics.Stopwatch.StartNew();
        var sinceReport = System.Diagnostics.Stopwatch.StartNew();
        int kills = 0;
        int deaths = 0;
        int deathsSinceItem = 0;
        int stalls = 0;
        int lastHP = -1; // last HP seen on the boss; -1 = none seen, 0 = dead/gone
        bool dead = false;
        int count = Bot.Inventory.GetQuantity(item);
        bool OnMap() => string.Equals(Bot.Map?.Name, ArenaMap, StringComparison.OrdinalIgnoreCase);
        string Stats() => $"{boss} with {className} - kills: {kills}, deaths: {deaths}, {item}: {count}/{quant}, attempt {attempt.Elapsed.TotalMinutes:F1} min, total {total.Elapsed.TotalMinutes:F1} min";
        void Progress()
        {
            sinceProgress.Restart();
            stalls = 0;
        }

        AttemptResult End(AttemptResult result, string reason)
        {
            count = Bot.Inventory.GetQuantity(item);
            Core.Logger($"Attempt ended ({result}): {reason}. {Stats()}");
            return result;
        }

        try
        {
            EquipEnhancedGear(plan);
            UsePotions(plan, newAttempt: true);
            if (!OnMap())
                Core.Join(ArenaMap);

            Bot.Options.AttackWithoutTarget = plan.AttackWithoutTarget;
            Bot.Options.AggroMonsters = false;
            Bot.Skills.Stop();
            if (!Bot.Wait.ForTrue(() => !Bot.Skills.TimerRunning, 100))
                return End(AttemptResult.ClassFailed, "the previous skill timer did not stop");
            if (!string.IsNullOrEmpty(plan.Combo))
                Bot.Skills.StartAdvanced(plan.Combo);
            else
            {
                Skua.Core.Models.Skills.ClassUseMode mode = plan.CboClass switch
                {
                    ClassType.Solo => Core.SoloUseMode,
                    ClassType.Farm => Core.FarmUseMode,
                    _ => Skua.Core.Models.Skills.ClassUseMode.Def,
                };
                Bot.Skills.StartAdvanced(className, autoEquip: false, mode);
            }

            while (!Bot.ShouldExit)
            {
                // 1. New item: progress, goal line, reset the per-item budgets.
                int now = Bot.Inventory.GetQuantity(item);
                if (now > count)
                {
                    count = now;
                    Core.FarmingLogger(item, quant);
                    Progress();
                    sinceItem.Restart();
                    deathsSinceItem = 0;
                }
                count = now;
                if (Core.CheckInventory(item, quant))
                    return End(AttemptResult.Got, "item complete");

                // 2. Budgets.
                if (total.Elapsed.TotalMinutes >= TotalMaxMinutes)
                    return End(AttemptResult.GiveUp, $"{TotalMaxMinutes} min total budget for {boss} used up");
                if (sinceItem.Elapsed.TotalMinutes >= AttemptNoItemMinutes)
                    return End(AttemptResult.ClassFailed, $"no new {item} for {AttemptNoItemMinutes} min");
                if (deathsSinceItem >= AttemptMaxDeaths)
                    return End(AttemptResult.ClassFailed, $"{deathsSinceItem} deaths since the last new {item}");

                // 3. Periodic stats.
                if (sinceReport.Elapsed.TotalMinutes >= ReportMinutes)
                {
                    sinceReport.Restart();
                    Core.Logger(Stats());
                }

                // 4. Dead: count once per death; dead time is neither progress nor a stall.
                if (!Bot.Player.Alive)
                {
                    if (!dead)
                    {
                        dead = true;
                        deaths++;
                        deathsSinceItem++;
                    }
                    Bot.Wait.ForTrue(() => Bot.Player.Alive, 20);
                    if (Bot.Player.Alive)
                        UsePotions(plan); // re-apply only; never re-buys within this attempt
                    lastHP = -1;
                    sinceProgress.Restart();
                    continue;
                }
                dead = false;

                // 5. Stall: first one rejoins via whitemap (clears stale monster state), second one fails the class.
                if (sinceProgress.Elapsed.TotalMinutes >= StallMinutes)
                {
                    stalls++;
                    var current = Bot.Player.Target;
                    string hp = Bot.Player.HasTarget && current != null ? current.HP.ToString() : "none";
                    Core.Logger($"No progress for {StallMinutes} min: {Stats()}, map {Bot.Map?.Name}, cell {Bot.Player.Cell}, HasTarget {Bot.Player.HasTarget}, target HP {hp}");
                    if (stalls >= 2)
                        return End(AttemptResult.ClassFailed, "stalled twice in a row");
                    Core.Join("whitemap");
                    Core.Join(ArenaMap);
                    if (!OnMap())
                        return End(AttemptResult.GiveUp, $"could not rejoin {ArenaMap} (now in {Bot.Map?.Name})");
                    lastHP = -1;
                    sinceProgress.Restart();
                    continue;
                }

                // 6. Stay on the map.
                if (!OnMap())
                {
                    Core.Join(ArenaMap);
                    continue;
                }

                // 7. Locate the boss map-wide.
                Skua.Core.Models.Monsters.Monster? target = Bot.Monsters.MapMonsters.FirstOrDefault(m =>
                    m != null && m.Alive && string.Equals(m.Name, boss, StringComparison.OrdinalIgnoreCase));
                if (target == null)
                {
                    if (lastHP > 0) // had HP and is now gone: a kill
                    {
                        kills++;
                        Progress();
                    }
                    lastHP = 0;
                    Bot.Sleep(250);
                    continue;
                }

                // 8. HP progress (a rise is a respawn, not progress).
                if (target.HP <= 0)
                {
                    if (lastHP > 0)
                    {
                        kills++;
                        Progress();
                    }
                    lastHP = 0;
                }
                else
                {
                    if (lastHP > 0 && target.HP < lastHP)
                        Progress();
                    lastHP = target.HP;
                }

                // 9. One bounded jump per pass so the timers above always run.
                if (!string.IsNullOrEmpty(target.Cell) && !string.Equals(Bot.Player.Cell, target.Cell, StringComparison.OrdinalIgnoreCase))
                {
                    Bot.Map.Jump(target.Cell, "Left", autoCorrect: false);
                    Bot.Wait.ForCellChange(target.Cell);
                }

                // 10. Attack by MapID (the arena has one of each boss).
                if (target.HP > 0 && (!Bot.Player.HasTarget || Bot.Player.Target?.MapID != target.MapID))
                    Bot.Combat.Attack(target.MapID);

                // 11. Rotation switch + mechanics only while targeting the boss.
                if (Bot.Player.HasTarget && Bot.Player.Target?.MapID == target.MapID)
                {
                    if (plan.ComboSelector != null)
                        SetAdvancedCombo(plan.ComboSelector(), ref activeCombo);
                    plan.Mechanics?.Invoke();
                }

                Bot.Sleep(100);
            }
            return End(Core.CheckInventory(item, quant) ? AttemptResult.Got : AttemptResult.GiveUp, "bot is stopping");
        }
        catch (Exception ex)
        {
            Bot.Log($"Fight against {boss} with {className} failed: {ex}");
            return End(AttemptResult.ClassFailed, "exception: " + ex.Message);
        }
        finally
        {
            Bot.Skills.Stop();
            Bot.Options.AttackWithoutTarget = previousAttackWithoutTarget;
            LeaveCombatBounded();
        }
    }

    // Copied from InfernalArenaLW: LoadAdvanced -> SetProvider(OverrideProvider) -> Start if the timer is not running.
    private void SetAdvancedCombo(string combo, ref string activeCombo)
    {
        if (string.Equals(combo, activeCombo, StringComparison.Ordinal))
            return;

        Bot.Skills.LoadAdvanced(combo);
        if (Bot.Skills.OverrideProvider != null)
            Bot.Skills.SetProvider(Bot.Skills.OverrideProvider);

        if (!Bot.Skills.TimerRunning)
            Bot.Skills.Start();

        activeCombo = combo;
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        IA.DoStory(true);
        Core.Logger("The mobs are strong so this may take a while.");
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge("infernalarena", 2334, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Tainted Blade of Na'al":
                case "Champion's Seal":
                case "Tainted Dagger of Na'al":
                    Core.FarmingLogger(req.Name, quant);
                    FightForItem("Na'al", req.Name, quant);
                    break;

                case "Cervus Dente":
                    Core.FarmingLogger(req.Name, quant);
                    FightForItem("Cervus Malus", req.Name, quant);
                    break;

                case "Infernal Krampus' Claw":
                case "Infernal Emblem":
                    Core.FarmingLogger(req.Name, quant);
                    FightForItem("Infernal Krampus", req.Name, quant);
                    break;

                case "Axe of the Infernal Defiler":
                    Core.FarmingLogger(req.Name, quant);
                    FightForItem("Destructive Defiler", req.Name, quant);
                    break;

                case "Infernal Incantation":
                    Core.FarmingLogger(req.Name, quant);
                    FightForItem("Key of Sholemoh", req.Name, quant);
                    break;

                case "Scythe Shard":
                    FightForItem("Azalith's Scythe", req.Name, quant);
                    break;

                case "Duo's Dinner":
                    Core.FarmingLogger(req.Name, quant);
                    FightForItem("Deadly Duo", req.Name, quant);
                    break;

                case "Infernal Badge":
                    Core.FarmingLogger(req.Name, quant);
                    FightForItem("Infernal Mage", req.Name, quant);
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "79721",
            "Tainted Blades of Na'al",
            "Mode: [select] only\nShould the bot buy \"Tainted Blades of Na'al\" ?",
            false
        ),
        new Option<bool>(
            "79723",
            "Tainted Daggers of Na'al",
            "Mode: [select] only\nShould the bot buy \"Tainted Daggers of Na'al\" ?",
            false
        ),
        new Option<bool>(
            "79742",
            "Cervus Malus' Skull",
            "Mode: [select] only\nShould the bot buy \"Cervus Malus' Skull\" ?",
            false
        ),
        new Option<bool>(
            "79748",
            "Infernal Krampus' Claws",
            "Mode: [select] only\nShould the bot buy \"Infernal Krampus' Claws\" ?",
            false
        ),
        new Option<bool>(
            "79750",
            "Axes of the Infernal Defiler",
            "Mode: [select] only\nShould the bot buy \"Axes of the Infernal Defiler\" ?",
            false
        ),
        new Option<bool>(
            "79659",
            "Scythe of Azalith",
            "Mode: [select] only\nShould the bot buy \"Scythe of Azalith\" ?",
            false
        ),
        new Option<bool>(
            "79660",
            "Scythe of the Fallen",
            "Mode: [select] only\nShould the bot buy \"Scythe of the Fallen\" ?",
            false
        ),
        new Option<bool>(
            "79713",
            "Armor of Azalith",
            "Mode: [select] only\nShould the bot buy \"Armor of Azalith\" ?",
            false
        ),
        new Option<bool>(
            "79714",
            "Crown of Azalith",
            "Mode: [select] only\nShould the bot buy \"Crown of Azalith\" ?",
            false
        ),
        new Option<bool>(
            "79715",
            "Crown + Locks of Azalith",
            "Mode: [select] only\nShould the bot buy \"Crown + Locks of Azalith\" ?",
            false
        ),
        new Option<bool>(
            "79717",
            "Great Wings of Azalith",
            "Mode: [select] only\nShould the bot buy \"Great Wings of Azalith\" ?",
            false
        ),
        new Option<bool>(
            "79724",
            "Divine Wanderer",
            "Mode: [select] only\nShould the bot buy \"Divine Wanderer\" ?",
            false
        ),
        new Option<bool>(
            "79725",
            "Divine Wanderer's Circlet",
            "Mode: [select] only\nShould the bot buy \"Divine Wanderer's Circlet\" ?",
            false
        ),
        new Option<bool>(
            "79726",
            "Divine Wanderer's Locks",
            "Mode: [select] only\nShould the bot buy \"Divine Wanderer's Locks\" ?",
            false
        ),
        new Option<bool>(
            "79727",
            "Divine Champion's Mantle",
            "Mode: [select] only\nShould the bot buy \"Divine Champion's Mantle\" ?",
            false
        ),
        new Option<bool>(
            "79728",
            "Divine Wanderer's Guidance",
            "Mode: [select] only\nShould the bot buy \"Divine Wanderer's Guidance\" ?",
            false
        ),
        new Option<bool>(
            "79729",
            "Spear of Divine Grace",
            "Mode: [select] only\nShould the bot buy \"Spear of Divine Grace\" ?",
            false
        ),
        new Option<bool>(
            "79730",
            "Serene Sharpshooter Bow",
            "Mode: [select] only\nShould the bot buy \"Serene Sharpshooter Bow\" ?",
            false
        ),
        new Option<bool>(
            "79731",
            "Celestial Wanderer",
            "Mode: [select] only\nShould the bot buy \"Celestial Wanderer\" ?",
            false
        ),
        new Option<bool>(
            "79732",
            "Celestial Champion's Mantle",
            "Mode: [select] only\nShould the bot buy \"Celestial Champion's Mantle\" ?",
            false
        ),
        new Option<bool>(
            "79733",
            "Celestial Wanderer's Guidance",
            "Mode: [select] only\nShould the bot buy \"Celestial Wanderer's Guidance\" ?",
            false
        ),
        new Option<bool>(
            "79734",
            "Celestial Sharpshooter Bow",
            "Mode: [select] only\nShould the bot buy \"Celestial Sharpshooter Bow\" ?",
            false
        ),
        new Option<bool>(
            "79737",
            "Dire Armor of Na'al",
            "Mode: [select] only\nShould the bot buy \"Dire Armor of Na'al\" ?",
            false
        ),
        new Option<bool>(
            "79738",
            "Dire Helm of Na'al",
            "Mode: [select] only\nShould the bot buy \"Dire Helm of Na'al\" ?",
            false
        ),
        new Option<bool>(
            "79740",
            "Infernal Engineer's Skull + Horns",
            "Mode: [select] only\nShould the bot buy \"Infernal Engineer's Skull + Horns\" ?",
            false
        ),
    };
}
