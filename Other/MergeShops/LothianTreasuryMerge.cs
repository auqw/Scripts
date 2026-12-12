/*
name: Lothian Treasury Merge
description: This bot will farm the items belonging to the selected mode for the Lothian Treasury Merge [2475] in /queeniona
tags: lothian, treasury, merge, queeniona, dark, thunder, master, long, lightning, gloria, scarf, crownslayer, bananach, galvanic, tyrant, tyrants, stormkings, storm, bolt, sovereign, storms
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/Story/ShadowsOfWar/CoreSoW.cs
//cs_include Scripts/Story/AgeOfRuin/CoreAOR.cs
//cs_include Scripts/Other/MergeShops/FelixsGildedGearMerge.cs
//cs_include Scripts/Other/MergeShops/LoughshineLootMerge.cs
//cs_include Scripts/Other/MergeShops/LiaTaraHillLootMerge.cs
//cs_include Scripts/Other/MergeShops/ColdThunderMerge.cs
//cs_include Scripts/Ultrasv3/DependenciesMerge/QueenIona.cs
//cs_include Scripts/Ultrasv3/Entwined Eclipse/CoreEngine.cs
//cs_include Scripts/Ultrasv3/Entwined Eclipse/CoreUltra.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class LothianTreasuryMerge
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

    private static CoreAOR AOR
    {
        get => _AOR ??= new CoreAOR();
        set => _AOR = value;
    }
    private static CoreAOR _AOR;
    private static FelixsGildedGearMerge FGGM
    {
        get => _FGGM ??= new FelixsGildedGearMerge();
        set => _FGGM = value;
    }
    private static FelixsGildedGearMerge _FGGM;
    private static LoughshineLootMerge LLM
    {
        get => _LLM ??= new LoughshineLootMerge();
        set => _LLM = value;
    }
    private static LoughshineLootMerge _LLM;
    private static LiaTaraHillLootMerge LTHLM
    {
        get => _LTHLM ??= new LiaTaraHillLootMerge();
        set => _LTHLM = value;
    }
    private static LiaTaraHillLootMerge _LTHLM;

    private static ColdThunderMerge CTM
    {
        get => _CTM ??= new ColdThunderMerge();
        set => _CTM = value;
    }
    private static ColdThunderMerge _CTM;

    private static QueenIona QI
    {
        get => _QI ??= new QueenIona();
        set => _QI = value;
    }
    private static QueenIona _QI;


    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;

    // [Can Change] This should only be changed by the author.
    //              If true, it will not stop the script if the default case triggers and the user chose to only get mats
    private bool dontStopMissingIng = false;

    // Bounded Queen Iona fight: stock QueenIona.Fight loops forever when the boss is never killed. This version bounds every wait,
    // logs its state, and after giving up makes all later Iona items return at once so the other items still get bought.
    private const int IonaNoKillMinutes = 15;
    private const int IonaMaxDeathsNoKill = 10; // only deaths with no new boss-HP low since the previous death count
    private const int IonaStallMinutes = 3;
    private const int IonaTotalMaxMinutes = 60;
    private const int IonaReportMinutes = 2;
    private static bool ionaGivenUp = false;
    private static System.Diagnostics.Stopwatch? ionaTotal = null;
    private int ionaZoneMoves = 0;
    private readonly System.Diagnostics.Stopwatch ionaListenerLogGate = System.Diagnostics.Stopwatch.StartNew();
    private bool ionaListenerLogged = false;
    // King's Echo setup and skill engine adapted from CoreLoneWolf (UltrasLW, https://github.com/l0newolf12/UltrasLW); no UltrasLW install needed.
    // Potions are used only if owned; nothing is bought.
    private const string IonaPhiltre = "Felicitous Philtre";

    private void IonaUsePotion(string name, string aura, bool combat)
    {
        try
        {
            if (Bot.ShouldExit)
                return;
            if (!combat && Bot.Self.HasActiveAura(aura))
                return;
            if (!Bot.Inventory.Contains(name))
            {
                try { Core.Unbank(name); } catch { }
                if (!Bot.Inventory.Contains(name))
                {
                    Core.Logger($"Queen Iona: {name} not owned, skipping it.");
                    return;
                }
            }
            Bot.Inventory.EquipUsableItem(name);
            Bot.Wait.ForItemEquip(name);
            if (!Bot.Inventory.IsEquipped(name))
            {
                Core.Logger($"Queen Iona: {name} could not be equipped, skipping it.");
                return;
            }
            Bot.Sleep(500);
            Bot.Skills.UseSkill(5);
            Bot.Sleep(1000);
            Core.Logger($"Queen Iona: {name} {(Bot.Self.HasActiveAura(aura) ? "applied" : "used (aura not verified)")}.");
        }
        catch (Exception ex)
        {
            Core.Logger($"Queen Iona: potion {name} failed, continuing: {ex.Message}");
        }
    }

    private void IonaMaintainPhiltre()
    {
        if (!Bot.Player.Alive || !Bot.Inventory.IsEquipped(IonaPhiltre) || !Bot.Skills.CanUseSkill(5))
            return;
        var aura = Bot.Self.GetAura(IonaPhiltre);
        if (aura != null && aura.ExpiresAt - DateTimeOffset.Now > TimeSpan.FromSeconds(5))
            return;
        Bot.Skills.UseSkill(5);
    }

    private int ionaKeIndex = 0;

    // King's Echo skill engine (survival skill on, {1, 2} rotation).
    private void IonaKingsEchoSkillEngine()
    {
        if (!Bot.Player.Alive)
        {
            ionaKeIndex = 0;
            return;
        }
        if (!Bot.Player.HasTarget || Bot.Player.Target?.HP <= 0)
            return;

        float residualEnergy = Bot.Self.GetAura("Residual Energy")?.Value ?? 0;
        if ((residualEnergy >= 24 || Bot.Player.Mana < 12) && Bot.Skills.CanUseSkill(4) && Bot.Skills.UseSkill(4))
            return;

        double healthPercentage = Bot.Player.MaxHealth > 0 ? (double)Bot.Player.Health / Bot.Player.MaxHealth * 100 : 0;
        double manaPercentage = Bot.Player.MaxMana > 0 ? (double)Bot.Player.Mana / Bot.Player.MaxMana * 100 : 0;
        if (healthPercentage < 50 && manaPercentage > 24 && Bot.Skills.CanUseSkill(3) && Bot.Skills.UseSkill(3))
            return;

        int[] rotation = { 1, 2 };
        for (int offset = 0; offset < rotation.Length; offset++)
        {
            int index = (ionaKeIndex + offset) % rotation.Length;
            if (!Bot.Skills.CanUseSkill(rotation[index]))
                continue;
            Bot.Skills.UseSkill(rotation[index]);
            ionaKeIndex = (index + 1) % rotation.Length;
            return;
        }
    }

    private void IonaFightBounded(string item, int quant)
    {
        if (Core.CheckInventory(item, quant))
            return;
        ionaTotal ??= System.Diagnostics.Stopwatch.StartNew();
        if (ionaGivenUp || ionaTotal.Elapsed.TotalMinutes >= IonaTotalMaxMinutes)
        {
            ionaGivenUp = true;
            Core.Logger($"Queen Iona: skipping \"{item}\", gave up on the boss earlier this run.");
            return;
        }

        const string lightning = "Lothian's Lightning";
        const string boss = "Queen Iona";
        int questId;
        if (Core.IsMember)
            questId = 9853;
        else if (Core.CheckInventory("Queen Iona Bank Companion"))
            questId = 9854;
        else if (Bot.Quests.IsDailyComplete(9852))
        {
            ionaGivenUp = true;
            Core.Logger($"Queen Iona: daily quest 9852 already done and no Bank Companion; gave up on Queen Iona for \"{item}\". Skipping Iona items for this run.");
            return;
        }
        else
        {
            Core.EnsureAccept(9852);
            questId = 9852;
        }

        var attempt = System.Diagnostics.Stopwatch.StartNew();
        var sinceKill = System.Diagnostics.Stopwatch.StartNew();
        var sinceProgress = System.Diagnostics.Stopwatch.StartNew();
        var sinceReport = System.Diagnostics.Stopwatch.StartNew();
        int kills = 0;
        int deaths = 0;
        int deathsSinceKill = 0;
        int stalls = 0;
        int lastHP = -1; // -1 none seen, 0 dead/gone
        int bossHP = 0;
        int bossMax = 0;
        int lowestHP = int.MaxValue;
        int lowestAtLastDeath = int.MaxValue;
        var lastKill = System.Diagnostics.Stopwatch.StartNew();
        bool anyKill = false;
        bool dead = false;
        bool isVHL = false;
        string reason = "";
        string className = "?";
        int LightningCount() => Bot.Inventory.GetQuantity(lightning) + Bot.TempInv.GetQuantity(lightning);
        int lastLightning = LightningCount();
        int ItemCount() => Bot.Inventory.GetQuantity(item) + Bot.TempInv.GetQuantity(item);
        string Stats(string why) =>
            $"Queen Iona: {why}. class {className}, room {Bot.Map?.FullName}, kills {kills}, deaths {deaths}, zone moves {ionaZoneMoves}, "
            + $"boss HP {bossHP}/{bossMax} (lowest {(lowestHP == int.MaxValue ? 0 : lowestHP)}), {item} {ItemCount()}/{quant}, "
            + $"{attempt.Elapsed.TotalMinutes:F1} min (Iona total {ionaTotal!.Elapsed.TotalMinutes:F1}/{IonaTotalMaxMinutes}).";
        void Kill()
        {
            // One boss death can show up both as a Lightning drop and as the boss vanishing: count it once.
            if (anyKill && lastKill.Elapsed.TotalSeconds < 20)
                return;
            anyKill = true;
            lastKill.Restart();
            lowestAtLastDeath = int.MaxValue;
            kills++;
            deathsSinceKill = 0;
            stalls = 0;
            lowestHP = int.MaxValue;
            sinceKill.Restart();
            sinceProgress.Restart();
        }
        bool JoinFight()
        {
            Core.Join("queeniona-100000", "r2", "Left");
            QI.Core.ChooseBestCell(boss);
            Bot.Player.SetSpawnPoint();
            return Bot.Map != null && Bot.Map.Name != null && Bot.Map.Name.StartsWith("queeniona", StringComparison.OrdinalIgnoreCase);
        }

        bool subscribed = false;
        bool useKE = false;
        try
        {
            Adv.GearStore(EnhAfter: true);
            // King's Echo preset: Lucky, Vainglory, Examen, Ravenous (fallbacks Elysium, Valiance, Health Vamp) + Fate Tonic, Potent Battle Elixir, Felicitous Philtre.
            useKE = Core.CheckInventory("King's Echo");
            if (useKE)
            {
                Core.Equip("King's Echo");
                Adv.EnhanceEquipped(
                    type: EnhancementType.Lucky,
                    cSpecial: Adv.uVainglory() ? CapeSpecial.Vainglory : CapeSpecial.None,
                    hSpecial: Adv.uExamen() ? HelmSpecial.Examen : HelmSpecial.None,
                    wSpecial: Adv.uRavenous() ? WeaponSpecial.Ravenous
                        : Adv.uElysium() ? WeaponSpecial.Elysium
                        : Adv.uValiance() ? WeaponSpecial.Valiance
                        : WeaponSpecial.Health_Vamp
                );
                IonaUsePotion("Fate Tonic", "Fate", false);
                IonaUsePotion("Potent Battle Elixir", "Potent Battle Elixir", false);
                IonaUsePotion(IonaPhiltre, IonaPhiltre, true);
            }
            else
            {
                Core.Logger("Queen Iona: King's Echo not owned, falling back to ClassType.Solo.");
                Core.EquipClass(ClassType.Solo);
                Adv.SmartEnhance(Bot.Player.CurrentClass?.Name);
                QI.Ultra.UseAlchemyPotions(QI.Ultra.GetBestTonicPotion(), QI.Ultra.GetBestElixirPotion());
            }
            Bot.Skills.Stop();
            className = Bot.Player.CurrentClass?.Name ?? "?";
            Core.AddDrop(item, lightning);
            Core.FarmingLogger(item, quant);
            Core.RegisterQuests(questId);
            if (!JoinFight())
            {
                reason = "could not join queeniona";
                goto done;
            }
            isVHL = className == "Void Highlord" || className == "Void Highlord (IoDA)";
            if (!isVHL && !useKE)
                QI.Core.EnableSkills();
            Bot.Events.ExtensionPacketReceived += IonaListener;
            subscribed = true;

            int skillIndex = 0;
            int[] skillList = { 1, 4, 2 };

            while (!Bot.ShouldExit && !Core.CheckInventory(item, quant))
            {
                // 1. Kill by Lightning count.
                int lc = LightningCount();
                if (lc > lastLightning)
                {
                    Kill();
                    Core.Logger($"Queen Iona: {lc} {lightning}.");
                }
                lastLightning = lc;
                if (Core.CheckInventory(item, quant))
                    break;

                // 2. Budgets.
                if (ionaTotal.Elapsed.TotalMinutes >= IonaTotalMaxMinutes)
                {
                    reason = $"{IonaTotalMaxMinutes} min total Iona budget used up";
                    break;
                }
                if (sinceKill.Elapsed.TotalMinutes >= IonaNoKillMinutes)
                {
                    reason = $"no kill for {IonaNoKillMinutes} min";
                    break;
                }
                if (deathsSinceKill >= IonaMaxDeathsNoKill)
                {
                    reason = $"{deathsSinceKill} deaths without a kill";
                    break;
                }

                // 3. Periodic stats.
                if (sinceReport.Elapsed.TotalMinutes >= IonaReportMinutes)
                {
                    sinceReport.Restart();
                    Core.Logger(Stats("status"));
                }

                // 4. Dead: counted once per death; dead time is neither progress nor a stall.
                if (!Bot.Player.Alive)
                {
                    if (!dead)
                    {
                        dead = true;
                        deaths++;
                        // A death while her HP is still going down (new low since the previous death) is not counted.
                        if (lowestHP >= lowestAtLastDeath)
                            deathsSinceKill++;
                        lowestAtLastDeath = lowestHP;
                    }
                    Bot.Wait.ForTrue(() => Bot.Player.Alive, 20);
                    lastHP = -1;
                    sinceProgress.Restart();
                    continue;
                }
                dead = false;

                // 5. Stall: the first one rejoins via whitemap, the second one gives up.
                if (sinceProgress.Elapsed.TotalMinutes >= IonaStallMinutes)
                {
                    stalls++;
                    Core.Logger(Stats($"no progress for {IonaStallMinutes} min (stall {stalls}), cell {Bot.Player.Cell}, HasTarget {Bot.Player.HasTarget}"));
                    if (stalls >= 2)
                    {
                        reason = "stalled twice";
                        break;
                    }
                    Core.Join("whitemap");
                    if (!JoinFight())
                    {
                        reason = "could not rejoin queeniona";
                        break;
                    }
                    lastHP = -1;
                    sinceProgress.Restart();
                    continue;
                }

                // 6. Boss lookup map-wide (CurrentMonsters is current-cell only).
                Skua.Core.Models.Monsters.Monster? target = Bot.Monsters.MapMonsters.FirstOrDefault(m =>
                    m != null && string.Equals(m.Name, boss, StringComparison.OrdinalIgnoreCase));
                if (target == null || target.HP <= 0)
                {
                    if (lastHP > 0) // seen with HP and now gone/at 0: a kill
                        Kill();
                    lastHP = 0;
                }
                else
                {
                    bossHP = target.HP;
                    bossMax = Math.Max(bossMax, target.MaxHP);
                    lowestHP = Math.Min(lowestHP, target.HP);
                    if (lastHP > 0 && target.HP < lastHP)
                    {
                        sinceProgress.Restart();
                        stalls = 0;
                    }
                    lastHP = target.HP;
                }

                // 7. Stock per-tick body.
                if (Bot.Player.Cell != "r2")
                {
                    Bot.Map.Jump("r2", "Left", autoCorrect: false);
                    Bot.Wait.ForCellChange("r2");
                }

                if (!Core.IsMember && item == lightning && !Core.CheckInventory("Queen Iona Bank Companion") && !Bot.Quests.IsDailyComplete(9852) && Bot.TempInv.Contains(87681))
                {
                    Core.Jump("Enter", "Spawn");
                    Core.EnsureComplete(9852);
                    if (Core.CheckInventory("Queen Iona Bank Companion"))
                        continue;
                    reason = "daily complete, come back tomorrow";
                    break;
                }

                if (!Bot.Player.HasTarget)
                    Bot.Combat.Attack("*");

                if (useKE)
                {
                    try
                    {
                        IonaMaintainPhiltre();
                        IonaKingsEchoSkillEngine();
                    }
                    catch (Exception ex)
                    {
                        Core.Logger($"Queen Iona: King's Echo tick failed: {ex.Message}");
                    }
                }

                if (isVHL)
                {
                    if (Bot.Player.Health <= 2500 && Bot.Skills.CanUseSkill(2))
                        Bot.Skills.UseSkill(2);

                    if (Bot.Player.HasTarget
                        && Bot.Player.Target?.HP > 0
                        && !Bot.Self.Auras.Any(a => a?.Name == "Shackled")
                        && Bot.Skills.CanUseSkill(skillList[skillIndex]))
                    {
                        Bot.Skills.UseSkill(skillList[skillIndex]);
                        skillIndex = (skillIndex + 1) % skillList.Length;
                    }
                }

                Bot.Sleep(200);
            }
            if (reason == "")
                reason = Core.CheckInventory(item, quant) ? "item complete" : "bot is stopping";
        }
        catch (Exception ex)
        {
            reason = "exception: " + ex.Message;
        }
        finally
        {
            if (subscribed)
                Bot.Events.ExtensionPacketReceived -= IonaListener;
            QI.Core.DisableSkills();
            Core.CancelRegisteredQuests();
            Adv.GearStore(true);
            Core.EquipClass(ClassType.Solo);
        }

        done:
        Core.Logger(Stats(reason == "" ? "ended" : reason));
        if (!Core.CheckInventory(item, quant) && !Bot.ShouldExit && reason != "bot is stopping")
        {
            ionaGivenUp = true;
            Core.Logger($"Gave up on Queen Iona for \"{item}\": {reason}. Skipping Iona items for this run.");
        }
    }

    // Adapted from QueenIona.QueenIonaListener without Bot.Config; body wrapped in try/catch (async void must never throw).
    private async void IonaListener(dynamic packet)
    {
        try
        {
            if (packet?["params"]?.type?.ToString() != "json")
                return;

            if (!Bot.Player.Alive)
                return;

            dynamic data = packet["params"].dataObj;
            if (data?.cmd?.ToString() != "event")
                return;

            string? zoneSet = data?.args?.zoneSet?.ToString();
            if (string.IsNullOrEmpty(zoneSet))
                return;

            string? chargeAura = null;
            // Bounded: give up waiting for a charge aura after 10 s (never polls forever after the fight ends).
            DateTime auraDeadline = DateTime.Now.AddSeconds(10);
            while (!Bot.ShouldExit && DateTime.Now < auraDeadline)
            {
                if (!Bot.Player.Alive)
                    return;

                chargeAura = Bot.Self?.Auras?.FirstOrDefault(a => a != null &&
                              (a?.Name == "Positive Charge" || a?.Name == "Negative Charge" ||
                               a?.Name == "Positive Charge?" || a?.Name == "Negative Charge?"))?.Name;

                if (!string.IsNullOrEmpty(chargeAura!))
                    break;

                await Task.Delay(100);
            }

            if (string.IsNullOrEmpty(chargeAura))
                return;

            (int x, int y) zoneA = (373, 447);
            (int x, int y) zoneB = (569, 442);

            bool inverted = chargeAura!.EndsWith("?");
            (int x, int y) target;

            if (!inverted)
            {
                target = chargeAura == "Positive Charge"
                    ? (zoneSet!.Equals("A", StringComparison.OrdinalIgnoreCase) ? zoneB : zoneA)
                    : (zoneSet!.Equals("A", StringComparison.OrdinalIgnoreCase) ? zoneA : zoneB);
            }
            else
            {
                target = chargeAura == "Positive Charge?"
                    ? (zoneSet!.Equals("A", StringComparison.OrdinalIgnoreCase) ? zoneA : zoneB)
                    : (zoneSet!.Equals("A", StringComparison.OrdinalIgnoreCase) ? zoneB : zoneA);
            }

            await Task.Run(() => Bot.Player.WalkTo(target.x, target.y));
            ionaZoneMoves++;
        }
        catch (Exception ex)
        {
            if (!ionaListenerLogged || ionaListenerLogGate.Elapsed.TotalMinutes >= 1)
            {
                ionaListenerLogged = true;
                ionaListenerLogGate.Restart();
                Core.Logger($"[Iona] listener error: {ex.Message}", "Listener");
            }
        }
    }

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.BankingBlackList.AddRange(
            new[]
            {
                "Lothian's Lightning",
                "Skye's Lightning",
                "Dark Thunder Master Locks",
                "Dark Lightning Gloria",
                "Skye Nobility Sash",
                "Priestess Eire's Cletiné",
                "Skye Warden of the East",
                "Skye Warden of the West",
                "Skye Warden of the South",
                "Queen Iona's Royal Attire",
            }
        );
        Core.SetOptions();

        BuyAllMerge();
        Core.SetOptions(false);
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        AOR.TerminaTemple(coldThunder: true);
        //Only edit the map and shopID here
        Adv.StartBuyAllMerge("queeniona", 2475, findIngredients, buyOnlyThis, buyMode: buyMode);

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

                case "Lothian's Lightning":
                case "Dark Thunder Master Locks":
                case "Dark Lightning Gloria":
                case "Skye Nobility Sash":
                    Core.FarmingLogger(req.Name, quant);
                    IonaFightBounded(req.Name, quant);
                    break;

                case "Skye's Lightning":
                    Core.FarmingLogger(req.Name, quant);
                    Core.RegisterQuests(9834);
                    AOR.ColdThunderBoss(req.Name, quant, false);
                    Bot.Wait.ForPickup(req.Name);
                    break;

                case "Priestess Eire's Cletiné":
                    Core.FarmingLogger(req.Name, quant);
                    AOR.ColdThunderBoss(req.Name, quant, false);
                    break;

                case "Skye Warden of the East":
                    Core.FarmingLogger(req.Name, quant);
                    FGGM.BuyAllMerge(req.Name);
                    break;

                case "Skye Warden of the West":
                    Core.FarmingLogger(req.Name, quant);
                    LLM.BuyAllMerge(req.Name);
                    break;

                case "Skye Warden of the South":
                    Core.FarmingLogger(req.Name, quant);
                    LTHLM.BuyAllMerge(req.Name);
                    break;

                case "Queen Iona's Royal Attire":
                    Core.FarmingLogger(req.Name, quant);
                    CTM.BuyAllMerge(req.Name);
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "86834",
            "Dark Thunder Master",
            "Mode: [select] only\nShould the bot buy \"Dark Thunder Master\" ?",
            false
        ),
        new Option<bool>(
            "86837",
            "Dark Thunder Master Long Locks",
            "Mode: [select] only\nShould the bot buy \"Dark Thunder Master Long Locks\" ?",
            false
        ),
        new Option<bool>(
            "86841",
            "Dark Lightning Gloria and Scarf",
            "Mode: [select] only\nShould the bot buy \"Dark Lightning Gloria and Scarf\" ?",
            false
        ),
        new Option<bool>(
            "87926",
            "Crownslayer Bananach",
            "Mode: [select] only\nShould the bot buy \"Crownslayer Bananach\" ?",
            false
        ),
        new Option<bool>(
            "86844",
            "Galvanic Tyrant",
            "Mode: [select] only\nShould the bot buy \"Galvanic Tyrant\" ?",
            false
        ),
        new Option<bool>(
            "86845",
            "Galvanic Tyrants",
            "Mode: [select] only\nShould the bot buy \"Galvanic Tyrants\" ?",
            false
        ),
        new Option<bool>(
            "87950",
            "StormKing's Storm Bolt",
            "Mode: [select] only\nShould the bot buy \"StormKing's Storm Bolt\" ?",
            false
        ),
        new Option<bool>(
            "87713",
            "Sovereign of Storms",
            "Mode: [select] only\nShould the bot buy \"Sovereign of Storms\" ?",
            false
        ),
    };
}
