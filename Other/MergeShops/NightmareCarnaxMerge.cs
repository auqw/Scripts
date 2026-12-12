/*
name: NightmareCarnaxMerge
description: This bot will farm the items belonging to the selected mode for the Nightmare Carnax Merge [2170] in /darkcarnax. Requires UltrasLW: clone https://github.com/l0newolf12/UltrasLW into your Skua Scripts/UltrasLW folder.
tags: nightmare, carnax, merge, darkcarnax, devotee, disciple, guardians, queen, temple, ultraslw
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/CoreDailies.cs
//cs_include Scripts/Nation/CoreNation.cs
//cs_include Scripts/Story/DarkCarnax.cs
//cs_include Scripts/Evil/NSoD/CoreNSOD.cs
//cs_include Scripts/Good/BLOD/CoreBLOD.cs
//cs_include Scripts/Evil/SDKA/CoreSDKA.cs
//cs_include Scripts/Story/BattleUnder.cs
//cs_include Scripts/Other/Classes/Necromancer.cs
//cs_include Scripts/Nation/Various/Archfiend.cs
//cs_include Scripts/Good/BLoD/2UltimateBlindingLightofDestiny.cs
// Requires UltrasLW (https://github.com/l0newolf12/UltrasLW) cloned into Scripts/UltrasLW; without it this script will not compile.
//cs_include Scripts/UltrasLW/CoreLoneWolf.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class NightmareCarnaxMerge
{
    private IScriptInterface Bot => IScriptInterface.Instance;
    private CoreBots Core => CoreBots.Instance;
    private static CoreFarms Farm
    {
        get => _Farm ??= new CoreFarms();
        set => _Farm = value;
    }
    private static CoreFarms _Farm;
    private static CoreStory Story
    {
        get => _Story ??= new CoreStory();
        set => _Story = value;
    }
    private static CoreStory _Story;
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

    private static DarkCarnaxStory DarkCarnax
    {
        get => _DarkCarnax ??= new DarkCarnaxStory();
        set => _DarkCarnax = value;
    }
    private static DarkCarnaxStory _DarkCarnax;
    private static CoreNSOD NSOD
    {
        get => _NSOD ??= new CoreNSOD();
        set => _NSOD = value;
    }
    private static CoreNSOD _NSOD;
    private static ArchFiend AF
    {
        get => _AF ??= new ArchFiend();
        set => _AF = value;
    }
    private static ArchFiend _AF;
    private static UltimateBLoD uBLOD
    {
        get => _uBLOD ??= new UltimateBLoD();
        set => _uBLOD = value;
    }
    private static UltimateBLoD _uBLOD;

    public bool DontPreconfigure = true;
    public List<IOption> Generic = sAdv.MergeOptions;
    public string[] MultiOptions = { "Generic", "Select" };
    public string OptionsStorage = sAdv.OptionsStorage;

    // [Can Change] This should only be changed by the author.
    //              If true, it will not stop the script if the default case triggers and the user chose to only get mats
    private bool dontStopMissingIng = false;

    // The stock Energized Aura chain could hang without a log line: it changed class and accepted quests on battleunderb
    // while still in combat, and CoreBots._equipClass loops with no limit while in combat. This version of the chain
    // leaves combat before every class change and sub-farm, writes progress lines, and every long farm is guarded
    // (progress line every 2 min, rejoin after 10 min without progress, relog after 60 min). Nothing is skipped.
    private static CoreLoneWolf LW
    {
        get => _LW ??= new CoreLoneWolf();
        set => _LW = value;
    }
    private static CoreLoneWolf _LW;
    private static CoreDailies Daily
    {
        get => _Daily ??= new CoreDailies();
        set => _Daily = value;
    }
    private static CoreDailies _Daily;
    private static Necromancer Necro
    {
        get => _Necro ??= new Necromancer();
        set => _Necro = value;
    }
    private static Necromancer _Necro;

    const int FarmReportMinutes = 2;
    const int FarmRejoinMinutes = 10;
    const int FarmRelogMinutes = 60;
    const int FarmMinRejoinsBeforeRelog = 3;
    const int VisceraDeathsBeforeRejoin = 5;
    const int DoomKnightArmorId = 14474;
    const int ShadowfallShopId = 793;
    const string GuardiansName = "Nightmare Carnax's Guardians";
    const string CarnaxBoss = "Nightmare Carnax";

    // Same helper as FlockMerge: clear aggro and target, join an empty map and wait (at most 15 s) for combat to end.
    private void LeaveCombat()
    {
        Bot.Options.AttackWithoutTarget = false;
        Bot.Options.AggroAllMonsters = false;
        Bot.Options.AggroMonsters = false;
        if (Bot.Player.HasTarget)
            Bot.Combat.CancelTarget();
        Core.Join("whitemap");
        var waited = System.Diagnostics.Stopwatch.StartNew();
        while (!Bot.ShouldExit && Bot.Player.InCombat && waited.Elapsed < TimeSpan.FromSeconds(15))
            Core.Sleep(500);
        if (Bot.Player.InCombat)
            Core.Logger($"NightmareCarnax: still in combat 15 s after leaving {Bot.Map.Name}.");
    }

    // Stock EquipClass loops without limit while the player is in combat, so leave combat first.
    private void SafeEquipClass(ClassType t)
    {
        if (Bot.Player.InCombat)
            LeaveCombat();
        Core.EquipClass(t);
    }

    // CoreBots.FindMonster counts every "monster not found" in a private field and never resets it; on the 5th miss it
    // stops the script. Reset it so long runs are not ended by misses accumulated over many hours.
    private static bool mobFindResetLogged = false;
    private void ResetMobFind()
    {
        try
        {
            var field = typeof(CoreBots).GetField("MobFindRetry", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field == null)
            {
                if (!mobFindResetLogged)
                    Core.Logger("NightmareCarnax: MobFindRetry field not found, cannot reset it.");
                mobFindResetLogged = true;
                return;
            }
            field.SetValue(Core, 0);
        }
        catch (Exception ex)
        {
            if (!mobFindResetLogged)
                Core.Logger($"NightmareCarnax: could not reset MobFindRetry: {ex.Message}");
            mobFindResetLogged = true;
        }
    }

    // Shared stall policy for the long farms: a progress line every FarmReportMinutes, a rejoin after FarmRejoinMinutes
    // without progress, and after FarmRelogMinutes (and at least FarmMinRejoinsBeforeRelog rejoins) a relog with a log line.
    // Stock never stopped in these farms either, so the guard logs and keeps farming instead of stopping the script.
    private class FarmGuard
    {
        private readonly string name;
        private readonly Func<string> status;
        private readonly System.Diagnostics.Stopwatch total = System.Diagnostics.Stopwatch.StartNew();
        private readonly System.Diagnostics.Stopwatch sinceProgress = System.Diagnostics.Stopwatch.StartNew();
        private readonly System.Diagnostics.Stopwatch sinceReport = System.Diagnostics.Stopwatch.StartNew();
        private int rejoins = 0;
        private int relogs = 0;

        public FarmGuard(string name, Func<string> status)
        {
            this.name = name;
            this.status = status;
        }

        private void Log(string message) => CoreBots.Instance.Logger(message, name);

        public void Progress()
        {
            sinceProgress.Restart();
            rejoins = 0;
        }

        public void ForceRejoin(Action rejoin, string why)
        {
            rejoins++;
            Log($"{name}: {why}, rejoining (#{rejoins}).");
            rejoin();
        }

        public void Tick(Action rejoin)
        {
            if (sinceReport.Elapsed.TotalMinutes >= FarmReportMinutes)
            {
                Log($"{name}: {status()} | {total.Elapsed.TotalMinutes:F1} min, no progress {sinceProgress.Elapsed.TotalMinutes:F1} min, rejoins {rejoins}, relogs {relogs}");
                sinceReport.Restart();
            }

            double idle = sinceProgress.Elapsed.TotalMinutes;
            if (idle >= FarmRelogMinutes && rejoins >= FarmMinRejoinsBeforeRelog)
            {
                Log($"{name}: no progress for {FarmRelogMinutes} min, relogging ({status()}).");
                CoreBots.Instance.Relogin($"{name}: no progress for {FarmRelogMinutes} min");
                relogs++;
                Progress();
                rejoin();
                Log($"{name}: relog #{relogs} done, continuing the farm.");
            }
            else if (idle >= FarmRejoinMinutes * (rejoins + 1))
            {
                Log($"{name}: no progress for {idle:F0} min, rejoining (#{rejoins + 1}).");
                rejoins++;
                rejoin();
            }
        }
    }

    private void NcLog(string step, string item, int need) =>
        Core.Logger($"Energized Aura chain: {step} ({item} {Bot.Inventory.GetQuantity(item)}/{need})");

    // Buys the item from Shadowfall and waits until it lands in the inventory.
    private void NcBuyAndWait(string item, int quant = 1)
    {
        LeaveCombat();
        Core.BuyItem("shadowfall", ShadowfallShopId, item, quant);
        Bot.Wait.ForPickup(item);
    }

    private void NcEnergizedAura()
    {
        if (Core.CheckInventory("Energized Aura"))
        {
            Core.FarmingLogger("Energized Aura");
            return;
        }

        NcLog("Energized Aura", "Energized Aura", 1);
        Core.AddDrop("Energized Aura");
        NcFindAura();
        NcTimeLordNecro(1);
        NcVoidAuras(150);
        NcBuyAndWait("Energized Aura");
    }

    private void NcFindBlade()
    {
        if (Core.CheckInventory("Unenhanced Doom Blade"))
        {
            Core.FarmingLogger("Unenhanced Doom Blade");
            return;
        }

        NcLog("Unenhanced Doom Blade", "Unenhanced Doom Blade", 1);
        Core.AddDrop("Unenhanced Doom Blade");
        LeaveCombat();
        Core.EnsureAccept(4433);
        LeaveCombat();
        NSOD.BladeEssence(1);
        NcBariumOfDoom(1);
        NcVoidAuras(10);
        LeaveCombat();
        Core.EnsureComplete(4433);
        Bot.Wait.ForPickup("Unenhanced Doom Blade");
    }

    private void NcFindHilt()
    {
        if (Core.CheckInventory("Unenhanced Hilt"))
        {
            Core.FarmingLogger("Unenhanced Hilt");
            return;
        }

        NcLog("Unenhanced Hilt", "Unenhanced Hilt", 1);
        Core.AddDrop("Unenhanced Hilt", "Bone Dust");
        LeaveCombat();
        Core.EnsureAccept(4434);
        LeaveCombat();
        NSOD.CavernCelestite(800);
        LeaveCombat();
        Farm.BattleUnderB("Undead Energy", 5000);
        LeaveCombat();
        NSOD.PrimarchHilt(1);
        NcBonesVoidRealm(50);
        NcVoidAuras(10);
        LeaveCombat();
        Core.EnsureComplete(4434);
        Bot.Wait.ForPickup("Unenhanced Hilt");
    }

    private void NcFindAura()
    {
        if (Core.CheckInventory("Unenhanced Aura"))
        {
            Core.FarmingLogger("Unenhanced Aura");
            return;
        }

        NcLog("Unenhanced Aura", "Unenhanced Aura", 1);
        Core.AddDrop("Unenhanced Aura");
        LeaveCombat();
        Adv.GearStore(EnhAfter: true);
        LeaveCombat();
        Necro.GetNecromancer(true);
        LeaveCombat();
        Adv.GearStore(true, EnhAfter: true);

        int questId = Core.CheckInventory(8012) ? 4435 : 4436;
        LeaveCombat();
        Core.EnsureAccept(questId);
        NcFindBlade();
        NcFindHilt();
        NcTimeLordNecro(1);
        LeaveCombat();
        NSOD.CHourglass(2);
        LeaveCombat();
        NSOD.ScrollDarkArts(1);
        NcVoidAuras(10);
        LeaveCombat();
        Core.EnsureComplete(questId);
        Bot.Wait.ForPickup("Unenhanced Aura");
    }

    private void NcBariumOfDoom(int quant)
    {
        if (Core.CheckInventory("Barium of Doom", quant))
            return;

        NcLog("Barium of Doom", "Barium of Doom", quant);
        NcVoidAuras(quant * 50);
        if (!Core.CheckInventory("Barium"))
        {
            LeaveCombat();
            Daily.MineCrafting(new[] { "Barium" }, 1);
        }
        NcBuyAndWait("Barium of Doom");
    }

    private void NcBonesVoidRealm(int quant)
    {
        if (Core.CheckInventory("Bones from the Void Realm", quant))
            return;

        NcLog("Bones from the Void Realm", "Bones from the Void Realm", quant);
        Core.FarmingLogger("Bones from the Void Realm", quant);
        Core.AddDrop("Undead Energy");
        LeaveCombat();
        Farm.BattleUnderB("Bone Dust", quant * 50);
        NcVoidAuras(quant * 50);
        NcBuyAndWait("Bones from the Void Realm", quant);
    }

    private void NcTimeLordNecro(int quant)
    {
        if (Core.CheckInventory("Time Lord's Necronomicon", quant))
            return;

        NcLog("Time Lord's Necronomicon", "Time Lord's Necronomicon", quant);
        Core.FarmingLogger("Time Lord's Necronomicon", quant);
        LeaveCombat();
        NSOD.CHourglass(quant * 10);
        LeaveCombat();
        NSOD.ScrollDarkArts(quant);
        NcVoidAuras(quant * 100);
        NcBuyAndWait("Time Lord's Necronomicon", quant);
    }

    // Void Aura to the requested total. Commanding Shadow Essences (quest 4439, 5-7 Void Aura per turn-in) needs the
    // DoomKnight Armor; without it fall back to the stock member / non-member routes.
    private void NcVoidAuras(int quant)
    {
        if (Core.CheckInventory("Void Aura", quant))
            return;

        NcLog("Void Aura", "Void Aura", quant);
        Core.AddDrop("Void Aura");
        Core.FarmingLogger("Void Aura", quant);

        if (!Core.CheckInventory(DoomKnightArmorId))
        {
            LeaveCombat();
            if (Core.IsMember)
            {
                Core.Logger("Void Aura: DoomKnight Armor not owned, using Gathering Unstable Essences.");
                NSOD.GatheringUnstableEssences(quant);
            }
            else
            {
                Core.Logger("Void Aura: DoomKnight Armor not owned, using Retrieve Void Auras.");
                NSOD.RetrieveVoidAuras(quant);
            }
            return;
        }

        int turnIns = 0;
        int totalGain = 0;
        var elapsed = System.Diagnostics.Stopwatch.StartNew();
        int Have() => Bot.Inventory.GetQuantity("Void Aura");
        var g = new FarmGuard("Void Aura", () => $"Void Aura {Have()}/{quant}, turn-ins {turnIns}");
        try
        {
            while (!Bot.ShouldExit && !Core.CheckInventory("Void Aura", quant))
            {
                ResetMobFind();
                if (Bot.Map.Name != "shadowrealmpast")
                {
                    LeaveCombat();
                    Core.Join("shadowrealmpast", "Enter", "Spawn");
                }
                Core.EnsureAccept(4439);
                SafeEquipClass(ClassType.Solo);
                Core.HuntMonsterMapID("shadowrealmpast", 11, "Malignant Essence", 3, false);
                SafeEquipClass(ClassType.Farm);
                Core.KillMonster("shadowrealmpast", "Enter", "Spawn", "*", "Empowered Essence", 50, false);
                int before = Have();
                Core.EnsureComplete(4439);
                Bot.Wait.ForPickup("Void Aura");
                int now = Have();
                if (now > before)
                {
                    turnIns++;
                    totalGain += now - before;
                    g.Progress();
                    double avgMin = elapsed.Elapsed.TotalMinutes / turnIns;
                    double eta = (quant - now) / ((double)totalGain / turnIns) * avgMin;
                    Core.Logger($"Void Aura {now}/{quant} (+{now - before}), turn-in #{turnIns}, {avgMin:F1} min/turn-in, ETA {Math.Max(0, eta):F0} min");
                }
                g.Tick(() =>
                {
                    LeaveCombat();
                    Core.Join("shadowrealmpast", "Enter", "Spawn");
                });
            }
        }
        finally
        {
            Bot.Options.AggroAllMonsters = false;
            Bot.Options.AggroMonsters = false;
            Core.AbandonQuest(4439);
        }
    }

    // Synthetic Viscera: the player fights Nightmare Carnax (5,000,000 HP) solo on CoreLoneWolf's Dragon of Time setup
    // (Solo class if Dragon of Time is not owned). Bounded by FarmGuard: stats every 2 min, rejoin after 10 min
    // or 5 deaths without progress, relog after 60 min. Owned potions only, nothing is bought.
    private readonly System.Collections.Generic.Queue<string> visceraZones = new();
    private readonly object visceraZoneLock = new();
    private bool visceraUseDoT = false;

    private void VisceraOnRunToArea(string zone)
    {
        try
        {
            if (string.Equals(zone, "A", StringComparison.OrdinalIgnoreCase) || string.Equals(zone, "B", StringComparison.OrdinalIgnoreCase))
            {
                lock (visceraZoneLock)
                    visceraZones.Enqueue(zone.ToUpperInvariant());
            }
        }
        catch { }
    }

    // Class, enhancements, potions, join the boss room and start the skill engine. Re-run on every rejoin.
    private void VisceraPrep()
    {
        LeaveCombat();
        Bot.Skills.Stop();
        if (Core.CheckInventory("Dragon of Time"))
        {
            Core.Equip("Dragon of Time");
            visceraUseDoT = Bot.Player.CurrentClass?.Name == "Dragon of Time";
        }
        else
            visceraUseDoT = false;

        if (!visceraUseDoT)
        {
            Core.Logger("Dragon of Time not available; using the Solo class.");
            Core.EquipClass(ClassType.Solo);
        }
        else
        {
            Adv.EnhanceEquipped(
                EnhancementType.Wizard,
                Adv.uVainglory() ? CapeSpecial.Vainglory : CapeSpecial.None,
                HelmSpecial.None,
                Adv.uElysium() ? WeaponSpecial.Elysium : WeaponSpecial.None
            );
        }

        var p = LW.DragonOfTime();
        foreach (string potion in new[] { p.Tonic, p.Elixir, p.CombatPotion })
        {
            if (!string.IsNullOrEmpty(potion) && Core.CheckInventory(potion, toInv: false))
                Core.Unbank(potion);
        }

        Core.Join("darkcarnax", "Enter", "Spawn");
        if (visceraUseDoT)
            LW.UsePotions(p.Tonic, p.Elixir, p.CombatPotion);
        Core.Jump("Boss", "Right");
        if (visceraUseDoT)
            LW.StartSkillEngine(p.Skills, "solo", false, "NightmareCarnaxMerge", p.SkillMode);
    }

    private void VisceraFight(int quant)
    {
        if (Core.CheckInventory("Synthetic Viscera", quant))
            return;

        Core.AddDrop("Synthetic Viscera");
        Core.FarmingLogger("Synthetic Viscera", quant);
        Core.RegisterQuests(8872);
        Bot.Options.AttackWithoutTarget = true;
        lock (visceraZoneLock)
            visceraZones.Clear();
        Bot.Events.RunToArea -= VisceraOnRunToArea;
        Bot.Events.RunToArea += VisceraOnRunToArea;
        Adv.GearStore();

        int kills = 0;
        int deaths = 0;
        int deathsSinceProgress = 0;
        int zoneMoves = 0;
        bool seen = false;
        int Viscera() => Bot.Inventory.GetQuantity("Synthetic Viscera");
        int Motes() => Bot.TempInv.GetQuantity("Nightmare Mote");
        int lastViscera = Viscera();
        int lastMotes = Motes();
        var mobReset = System.Diagnostics.Stopwatch.StartNew();
        var g = new FarmGuard(
            "Synthetic Viscera",
            () => $"Viscera {Viscera()}/{quant}, Motes {Motes()}, kills {kills}, deaths {deaths}, zone moves {zoneMoves}, class {Bot.Player.CurrentClass?.Name ?? "?"}"
        );
        Action rejoin = () =>
        {
            if (_LW != null)
                LW.StopSkillEngine();
            VisceraPrep();
        };

        try
        {
            VisceraPrep();
            while (!Bot.ShouldExit && !Core.CheckInventory("Synthetic Viscera", quant))
            {
                if (mobReset.Elapsed.TotalSeconds >= 30)
                {
                    ResetMobFind();
                    mobReset.Restart();
                }

                // Zone dodge: the boss calls out zone A or B, move to the safe side (only while alive).
                while (true)
                {
                    string zone;
                    lock (visceraZoneLock)
                    {
                        if (visceraZones.Count == 0)
                            break;
                        zone = visceraZones.Dequeue();
                    }
                    if (!Bot.Player.Alive)
                        continue;
                    int y = Bot.Random.Next(380, 475);
                    int x = zone == "A" ? Bot.Random.Next(600, 931) : Bot.Random.Next(25, 326);
                    Bot.Player.WalkTo(x, y);
                    zoneMoves++;
                }

                if (!Bot.Player.Alive)
                {
                    deaths++;
                    deathsSinceProgress++;
                    Bot.Wait.ForTrue(() => Bot.Player.Alive, 20);
                    if (Bot.Player.Alive)
                        Core.Jump("Boss", "Right");
                    if (deathsSinceProgress >= VisceraDeathsBeforeRejoin)
                    {
                        g.ForceRejoin(rejoin, $"{VisceraDeathsBeforeRejoin} deaths without progress");
                        deathsSinceProgress = 0;
                    }
                    g.Tick(rejoin);
                    Bot.Sleep(100);
                    continue;
                }

                if (Bot.Player.Cell != "Boss")
                    Core.Jump("Boss", "Right");

                if (Core.IsMonsterAlive(CarnaxBoss))
                {
                    seen = true;
                    if (!Bot.Player.HasTarget || Bot.Player.Target?.Name != CarnaxBoss)
                        Bot.Combat.Attack(CarnaxBoss);
                }
                else if (seen)
                {
                    kills++;
                    seen = false;
                    deathsSinceProgress = 0;
                    g.Progress();
                    Core.Logger($"Nightmare Carnax kill #{kills}: Viscera {Viscera()}/{quant}, Motes {Motes()}.");
                }

                int v = Viscera();
                int m = Motes();
                if (v > lastViscera || m > lastMotes)
                {
                    g.Progress();
                    deathsSinceProgress = 0;
                }
                lastViscera = v;
                lastMotes = m;

                g.Tick(rejoin);
                Bot.Sleep(100);
            }
        }
        finally
        {
            if (_LW != null)
                LW.StopSkillEngine();
            Bot.Events.RunToArea -= VisceraOnRunToArea;
            Core.CancelRegisteredQuests();
            Bot.Options.AttackWithoutTarget = false;
            Core.Jump("Enter", "Spawn");
            if (Bot.Player.InCombat)
                LeaveCombat();
            Adv.GearStore(true);
            SafeEquipClass(ClassType.Solo);
        }
    }

    // Perfect Orochi Scales (max stack 888): Heads of Orochi in shadowfortress r12. Own kill loop instead of
    // Core.KillMonster with an item (unbounded, and its monster misses feed the MobFindRetry counter).
    private void OrochiFarm(int quant)
    {
        const string scales = "Perfect Orochi Scales";
        if (Core.CheckInventory(scales, quant))
            return;

        Core.AddDrop(scales);
        Core.FarmingLogger(scales, quant);
        int kills = 0;
        int Have() => Bot.Inventory.GetQuantity(scales);
        int startHave = Have();
        int lastHave = startHave;
        var elapsed = System.Diagnostics.Stopwatch.StartNew();
        var mobReset = System.Diagnostics.Stopwatch.StartNew();
        var g = new FarmGuard(scales, () => $"Perfect Orochi Scales {Have()}/{quant}, kills {kills}");
        Action rejoin = () =>
        {
            LeaveCombat();
            SafeEquipClass(ClassType.Farm);
            Core.Join("shadowfortress", "r12", "Bottom");
        };

        try
        {
            rejoin();
            while (!Bot.ShouldExit && !Core.CheckInventory(scales, quant))
            {
                if (mobReset.Elapsed.TotalSeconds >= 30)
                {
                    ResetMobFind();
                    mobReset.Restart();
                }

                if (!Bot.Player.Alive)
                {
                    Bot.Wait.ForTrue(() => Bot.Player.Alive, 20);
                    if (Bot.Player.Alive)
                        Core.Jump("r12", "Bottom");
                }
                else
                {
                    if (Bot.Player.Cell != "r12")
                        Core.Jump("r12", "Bottom");
                    if (Bot.Monsters.CurrentAvailableMonsters.Any())
                    {
                        Bot.Kill.Monster("*");
                        kills++;
                        g.Progress();
                    }
                }

                int now = Have();
                if (now > lastHave)
                {
                    g.Progress();
                    double hours = Math.Max(elapsed.Elapsed.TotalHours, 1.0 / 3600);
                    double rate = (now - startHave) / hours;
                    double eta = rate > 0 ? (quant - now) / rate : double.PositiveInfinity;
                    Core.Logger($"Perfect Orochi Scales {now}/{quant} (+{now - lastHave}), kills {kills}, {rate:F1}/h, ETA {eta:F0} h");
                }
                lastHave = now;

                g.Tick(rejoin);
                Bot.Sleep(200);
            }
        }
        finally
        {
            Bot.Options.AggroAllMonsters = false;
            LeaveCombat();
        }
    }

    private mergeOptionsEnum ResolveMergeMode(mergeOptionsEnum? buyMode)
    {
        if (buyMode != null)
            return buyMode.Value;
        try
        {
            return Bot.Config!.Get<mergeOptionsEnum>("Generic", "mode");
        }
        catch
        {
            return mergeOptionsEnum.acOnly;
        }
    }

    private bool GuardiansWanted(string? buyOnlyThis, mergeOptionsEnum? buyMode)
    {
        if (buyOnlyThis == GuardiansName)
            return true;
        if (buyOnlyThis != null)
            return false;
        switch (ResolveMergeMode(buyMode))
        {
            case mergeOptionsEnum.all:
            case mergeOptionsEnum.acOnly:
                return true;
            case mergeOptionsEnum.select:
                return Bot.Config!.Get<bool>("Select", "72805");
            default:
                Core.Logger("NightmareCarnax: mode is mergeMats, the Guardians phase is skipped.");
                return false;
        }
    }

    // In-scope shop items that are still not owned (inventory, bank or house).
    private System.Collections.Generic.List<string> MissingItems(mergeOptionsEnum mode)
    {
        var missing = new System.Collections.Generic.List<string>();
        try
        {
            foreach (var i in Core.GetShopItems("darkcarnax", 2170))
            {
                if (i.Name.ToLower().EndsWith("insignia") || Core.CheckInventory(i.ID, toInv: false))
                    continue;
                if (i.Upgrade && !Core.IsMember)
                    continue;
                bool inScope = mode switch
                {
                    mergeOptionsEnum.acOnly => i.Coins,
                    mergeOptionsEnum.select => Bot.Config!.Get<bool>("Select", $"{i.ID}"),
                    mergeOptionsEnum.mergeMats => false,
                    _ => true,
                };
                if (inScope && !missing.Contains(i.Name))
                    missing.Add(i.Name);
            }
        }
        catch (Exception ex)
        {
            Core.Logger($"NightmareCarnax: could not list missing items: {ex.Message}");
            return new System.Collections.Generic.List<string>();
        }
        return missing;
    }

    // The Guardians need Energized Aura, Purified Undead Dragon Essence, Abyssal Contract and 350 Synthetic Viscera.
    // Everything except the Orochi Scales (inside the buy, last) is farmed here first.
    private void GuardiansPrefarm()
    {
        Core.Logger("Guardians phase: pre-farming Energized Aura, Purified Undead Dragon Essence, Abyssal Contract and Synthetic Viscera; Perfect Orochi Scales come last.");
        NcEnergizedAura();
        LeaveCombat();
        uBLOD.PurifiedUndeadDragonEssence();
        if (!Core.CheckInventory("Abyssal Contract"))
        {
            LeaveCombat();
            AF.AbyssalContract();
        }
        VisceraFight(350);
    }

    public void ScriptMain(IScriptInterface bot)
    {
        Core.BankingBlackList.AddRange(
            new[]
            {
                "Synthetic Viscera",
                "Carnax Essence",
                "Perfect Orochi Scales",
                "Energized Aura",
                "Abyssal Contract",
                "Purified Undead Dragon Essence",
                "Overwhelmed Axe",
            }
        );
        Core.SetOptions();

        BuyAllMerge();

        Core.SetOptions(false);
    }

    public void BuyAllMerge(string? buyOnlyThis = null, mergeOptionsEnum? buyMode = null)
    {
        DarkCarnax.Storyline(true);
        //Only edit the map and shopID here
        // Phases: (1) everything except the Guardians, (2) the same again if the upgrades consumed bases, (3) the Guardians
        // after their other ingredients are pre-farmed (Orochi Scales last), (4) a final pass without blacklist, (5) a summary.
        // Nothing is skipped and nothing here stops the script.
        if (buyOnlyThis != GuardiansName)
            Adv.StartBuyAllMerge("darkcarnax", 2170, findIngredients, buyOnlyThis, itemBlackList: new[] { GuardiansName }, buyMode: buyMode);
        if (buyOnlyThis == null || buyOnlyThis == GuardiansName)
        {
            mergeOptionsEnum ncMode = buyOnlyThis == null ? ResolveMergeMode(buyMode) : mergeOptionsEnum.all;
            if (buyOnlyThis == null && MissingItems(ncMode).Any(n => n != GuardiansName))
            {
                Core.Logger("NightmareCarnax: items still missing after the first pass, running it again.");
                Adv.StartBuyAllMerge("darkcarnax", 2170, findIngredients, null, itemBlackList: new[] { GuardiansName }, buyMode: ncMode);
            }
            if (GuardiansWanted(buyOnlyThis, buyMode) && !Core.CheckInventory(GuardiansName, toInv: false))
            {
                GuardiansPrefarm();
                Adv.StartBuyAllMerge("darkcarnax", 2170, findIngredients, GuardiansName);
            }
            if (buyOnlyThis == null)
            {
                var ncLeft = MissingItems(ncMode);
                if (ncLeft.Count > 0)
                {
                    Core.Logger($"NightmareCarnax: final pass for: {string.Join(", ", ncLeft)}");
                    Adv.StartBuyAllMerge("darkcarnax", 2170, findIngredients, null, buyMode: ncMode);
                    ncLeft = MissingItems(ncMode);
                }
                Core.Logger(
                    ncLeft.Count == 0
                        ? "NightmareCarnax: all in-scope items owned."
                        : $"NightmareCarnax: still missing after all passes: {string.Join(", ", ncLeft)}"
                );
            }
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

                case "Synthetic Viscera":
                    VisceraFight(quant);
                    break;

                case "Carnax Essence":
                    LeaveCombat();
                    Core.EquipClass(ClassType.Solo);
                    Core.HuntMonster("aqlesson", "Carnax", req.Name, quant, false);
                    break;

                case "Perfect Orochi Scales":
                    OrochiFarm(quant);
                    break;

                case "Energized Aura":
                    NcEnergizedAura();
                    break;

                case "Abyssal Contract":
                    LeaveCombat();
                    AF.AbyssalContract();
                    break;

                case "Purified Undead Dragon Essence":
                    LeaveCombat();
                    uBLOD.PurifiedUndeadDragonEssence();
                    break;

                case "Overwhelmed Axe":
                    LeaveCombat();
                    uBLOD.OverwhelmedAxe();
                    break;
            }
        }
    }

    public List<IOption> Select = new()
    {
        new Option<bool>(
            "70901",
            "Disciple of Carnax",
            "Mode: [select] only\nShould the bot buy \"Disciple of Carnax\" ?",
            false
        ),
        new Option<bool>(
            "70902",
            "Devotee of Carnax",
            "Mode: [select] only\nShould the bot buy \"Devotee of Carnax\" ?",
            false
        ),
        new Option<bool>(
            "70903",
            "Carnax Devotee's Morph",
            "Mode: [select] only\nShould the bot buy \"Carnax Devotee's Morph\" ?",
            false
        ),
        new Option<bool>(
            "70904",
            "Carnax Devotee's Helm",
            "Mode: [select] only\nShould the bot buy \"Carnax Devotee's Helm\" ?",
            false
        ),
        new Option<bool>(
            "70905",
            "Carnax Disciple's Hood",
            "Mode: [select] only\nShould the bot buy \"Carnax Disciple's Hood\" ?",
            false
        ),
        new Option<bool>(
            "70906",
            "Carnax Disciple's Horned Hood",
            "Mode: [select] only\nShould the bot buy \"Carnax Disciple's Horned Hood\" ?",
            false
        ),
        new Option<bool>(
            "70907",
            "Temple of Carnax",
            "Mode: [select] only\nShould the bot buy \"Temple of Carnax\" ?",
            false
        ),
        new Option<bool>(
            "70908",
            "Dragon Guardians of Carnax",
            "Mode: [select] only\nShould the bot buy \"Dragon Guardians of Carnax\" ?",
            false
        ),
        new Option<bool>(
            "70909",
            "Summoning Portal of Carnax",
            "Mode: [select] only\nShould the bot buy \"Summoning Portal of Carnax\" ?",
            false
        ),
        new Option<bool>(
            "70910",
            "Carnax Devotee's BattleAxe",
            "Mode: [select] only\nShould the bot buy \"Carnax Devotee's BattleAxe\" ?",
            false
        ),
        new Option<bool>(
            "70911",
            "Carnax Disciple's Dagger",
            "Mode: [select] only\nShould the bot buy \"Carnax Disciple's Dagger\" ?",
            false
        ),
        new Option<bool>(
            "70912",
            "Carnax Disciple's Daggers",
            "Mode: [select] only\nShould the bot buy \"Carnax Disciple's Daggers\" ?",
            false
        ),
        new Option<bool>(
            "70913",
            "Carnax Devotee's Claws",
            "Mode: [select] only\nShould the bot buy \"Carnax Devotee's Claws\" ?",
            false
        ),
        new Option<bool>(
            "72688",
            "Nightmare Queen",
            "Mode: [select] only\nShould the bot buy \"Nightmare Queen\" ?",
            false
        ),
        new Option<bool>(
            "72689",
            "Nightmare Queen's Face",
            "Mode: [select] only\nShould the bot buy \"Nightmare Queen's Face\" ?",
            false
        ),
        new Option<bool>(
            "72690",
            "Nightmare Queen's Morph",
            "Mode: [select] only\nShould the bot buy \"Nightmare Queen's Morph\" ?",
            false
        ),
        new Option<bool>(
            "72691",
            "Nightmare Queen's Tiara",
            "Mode: [select] only\nShould the bot buy \"Nightmare Queen's Tiara\" ?",
            false
        ),
        new Option<bool>(
            "72692",
            "Nightmare Queen's Spikes",
            "Mode: [select] only\nShould the bot buy \"Nightmare Queen's Spikes\" ?",
            false
        ),
        new Option<bool>(
            "72693",
            "Nightmare Queen's Sword",
            "Mode: [select] only\nShould the bot buy \"Nightmare Queen's Sword\" ?",
            false
        ),
        new Option<bool>(
            "72694",
            "Nightmare Queen's Gauntlet",
            "Mode: [select] only\nShould the bot buy \"Nightmare Queen's Gauntlet\" ?",
            false
        ),
        new Option<bool>(
            "72799",
            "Nightmare Carnax Disciple",
            "Mode: [select] only\nShould the bot buy \"Nightmare Carnax Disciple\" ?",
            false
        ),
        new Option<bool>(
            "72800",
            "Nightmare Carnax Devotee",
            "Mode: [select] only\nShould the bot buy \"Nightmare Carnax Devotee\" ?",
            false
        ),
        new Option<bool>(
            "72802",
            "Nightmare Carnax's Horned Hood",
            "Mode: [select] only\nShould the bot buy \"Nightmare Carnax's Horned Hood\" ?",
            false
        ),
        new Option<bool>(
            "72803",
            "Nightmare Carnax's Morph",
            "Mode: [select] only\nShould the bot buy \"Nightmare Carnax's Morph\" ?",
            false
        ),
        new Option<bool>(
            "72804",
            "Nightmare Carnax's Temple",
            "Mode: [select] only\nShould the bot buy \"Nightmare Carnax's Temple\" ?",
            false
        ),
        new Option<bool>(
            "72805",
            "Nightmare Carnax's Guardians",
            "Mode: [select] only\nShould the bot buy \"Nightmare Carnax's Guardians\" ?",
            false
        ),
        new Option<bool>(
            "72806",
            "Nightmare Carnax's BattleAxe",
            "Mode: [select] only\nShould the bot buy \"Nightmare Carnax's BattleAxe\" ?",
            false
        ),
        new Option<bool>(
            "72807",
            "Nightmare Carnax's Dagger",
            "Mode: [select] only\nShould the bot buy \"Nightmare Carnax's Dagger\" ?",
            false
        ),
        new Option<bool>(
            "72808",
            "Nightmare Carnax's Daggers",
            "Mode: [select] only\nShould the bot buy \"Nightmare Carnax's Daggers\" ?",
            false
        ),
        new Option<bool>(
            "72809",
            "Nightmare Carnax's Claws",
            "Mode: [select] only\nShould the bot buy \"Nightmare Carnax's Claws\" ?",
            false
        ),
    };
}
