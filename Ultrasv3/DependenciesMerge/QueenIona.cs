/*
name: QueenIona
description: Queen Iona solo
tags: Ultra, queen, iona, queen iona
*/

//cs_include Scripts/Ultrasv3/Entwined Eclipse/CoreEngine.cs
//cs_include Scripts/Ultrasv3/Entwined Eclipse/CoreUltra.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs



using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class QueenIona
{
    private CoreBots C => CoreBots.Instance;
    public IScriptInterface Bot => IScriptInterface.Instance;
    private static CoreAdvanced Adv
    {
        get => _Adv ??= new CoreAdvanced();
        set => _Adv = value;
    }
    private static CoreAdvanced _Adv;
    private static CoreStory Story
    {
        get => _Story ??= new CoreStory();
        set => _Story = value;
    }
    private static CoreStory _Story;
    public CoreEngine Core = new();
    public CoreUltra Ultra = new();
    public bool DontPreconfigure = true;
    public string OptionsStorage = "QueenIona";
    public List<IOption> Options = new()
    {
        new Option<bool>("ZoneDebuglog", "Zone Logs",  "En/Disable the Logging of zones in chat/logs.", true),
        new Option<bool>("DoEnh", "Do Enhancements",  "Auto-Enhance Gear properly for the fight", true),
        CoreBots.Instance.SkipOptions,
    };

    bool IsVHL = false;
    bool HasQuestItem => C.CheckInventory("Queen Iona Bank Companion");

    const string Lightning = "Lothian's Lightning";
    const int DailyQuest = 9852;

    // Members (9853) and owners of the pet (9854) can repeat the fight; everyone else only has the daily.
    bool DailyOnly => !C.IsMember && !HasQuestItem;

    // Give up after this many deaths, or this long, without a single kill.
    const int MaxDeaths = 10;
    const int MaxMinutes = 30;
    bool gaveUp = false;
    bool dailyLogged = false;
    int kills = 0;

    void OnBossKilled(int mapId) => kills++;

    // Logged once per run, merge scripts can call Fight again for every item in the shop.
    void LogWaitingOnDaily(int quant)
    {
        if (dailyLogged)
            return;
        dailyLogged = true;

        C.Logger(
            $"{Lightning} ({Bot.Inventory.GetQuantity(Lightning)}/{quant}): daily quest [{DailyQuest}] is already done, "
            + "and this account has neither membership nor the \"Queen Iona Bank Companion\" pet. "
            + "Skipping it for now, run the script again after the daily reset."
        );
    }


    public void ScriptMain(IScriptInterface bot)
    {
        if (
            Bot.Config != null
            && Bot.Config.Options.Contains(C.SkipOptions)
            && !Bot.Config.Get<bool>(C.SkipOptions)
        )
            Bot.Config.Configure();

        Core.Boot();
        Fight();
        C.SetOptions(false);
    }

    void Prep(bool AnotherScript = false)
    {
        Bot.Skills.Stop();
        if (Bot.Player!.Alive && Bot.Player!.CurrentClass?.Name == "Void Highlord"
                    || Bot.Player!.CurrentClass?.Name == "Void Highlord (IoDA)")
            IsVHL = true;

        if (AnotherScript || Bot.Config!.Get<bool>("DoEnh"))
        {
            Adv.GearStore(EnhAfter: true);
            Adv.SmartEnhance(Bot.Player!.CurrentClass!.Name);
        }
        Ultra.UseAlchemyPotions(Ultra.GetBestTonicPotion(), Ultra.GetBestElixirPotion());
    }

    public void Fight(string item = "Lothian's Lightning", int quant = 100, bool AnotherScript = false)
    {
        if (item == null || C.CheckInventory(item, quant))
            return;

        // Already failed to kill her this run (and logged it), don't try again for the next item.
        if (gaveUp)
            return;

        if (item == Lightning && DailyOnly)
        {
            C.EnsureLoad(DailyQuest);
            if (Bot.Quests.IsDailyComplete(DailyQuest))
            {
                LogWaitingOnDaily(quant);
                return;
            }
        }

        // Use the Solo class from CBO (keeps the current class if none is set).
        // Must run before Prep, which stops the skill timer, detects VHL and enhances the worn class.
        C.EquipClass(ClassType.Solo);
        C.Logger($"Fighting Queen Iona with: {Bot.Player!.CurrentClass?.Name} (CBO Solo: {C.SoloClass})");

        Prep(AnotherScript);
        Bot.Events.ExtensionPacketReceived += QueenIonaListener;

        string map = "queeniona";
        string boss = "Queen Iona";

        if (!C.IsMember && !Bot.Quests.IsDailyComplete(9852))
            C.EnsureAccept(9852);

        C.AddDrop(item);

        C.FarmingLogger(item, quant);

        // 0 = no repeatable quest available (daily only)
        int questId = C.IsMember ? 9853 : HasQuestItem ? 9854 : 0;
        if (item == "Lothian's Lightning")
        {
            int itemQuantity = Bot.Inventory.GetQuantity(item) + Bot.TempInv.GetQuantity(item);
            if (Bot.House.TryGetItem(item, out InventoryItem? houseItem) && houseItem != null)
                itemQuantity += houseItem.Quantity;

            C.Logger(
                $"Queen Iona farming check: Core member={C.IsMember}, player member={Bot.Player!.IsMember}, " +
                $"quest={questId}, {item} ({itemQuantity}/{quant})."
            );
        }

        if (questId > 0)
            C.RegisterQuests(questId);
        else
        {
            C.CancelRegisteredQuests();
            if (item == Lightning)
                C.Logger("Not a member and no \"Queen Iona Bank Companion\" pet: repeatable quests unavailable, doing the daily only (1 kill).");
        }

        // Always private
        C.Join(map + -100000, "r2", "Left");
        Core.ChooseBestCell(boss);
         
        Bot.Player!.SetSpawnPoint();

        if (!IsVHL)
            Core.EnableSkills();

        int skillIndex = 0;
        int[] skillList = { 1, 4, 2 };
        bool dailyUsed = false;
        int deaths = 0;
        bool wasDead = false;
        kills = 0;
        int lastKills = 0;
        DateTime lastProgress = DateTime.Now;
        Bot.Events.MonsterKilled += OnBossKilled;

        while (!Bot.ShouldExit && !C.CheckInventory(item, quant))
        {
            if (kills != lastKills)
            {
                lastKills = kills;
                deaths = 0;
                lastProgress = DateTime.Now;
                C.Logger($"Queen Iona killed (x{kills}).");
            }

            if (deaths >= MaxDeaths || (DateTime.Now - lastProgress).TotalMinutes >= MaxMinutes)
            {
                gaveUp = true;
                C.Logger(
                    $"Couldn't kill Queen Iona ({deaths} deaths, {(int)(DateTime.Now - lastProgress).TotalMinutes} min without a kill). "
                    + $"Skipping {item}, try a stronger class or better enhancements."
                );
                break;
            }

            // Dead → wait for respawn
            if (!Bot.Player!.Alive)
            {
                // Count and log each death once, not on every loop
                if (!wasDead)
                {
                    wasDead = true;
                    C.Logger($"Died to Queen Iona ({++deaths}/{MaxDeaths}).");
                }
                Bot.Wait.ForTrue(() => Bot.Player!.Alive, 20);
                continue;
            }
            wasDead = false;

            if (Bot.Player!.Cell != "r2")
            {
                Bot.Map.Jump("r2", "Left", autoCorrect: false);
                Bot.Wait.ForCellChange("r2");
            }

            // Daily only: one kill, turn in, then leave so the calling script can move on.
            if (item == Lightning && questId == 0 && Bot.TempInv.Contains(87681))
            {
                C.Jump("Enter", "Spawn");
                C.EnsureComplete(DailyQuest);
                Bot.Wait.ForPickup(item);
                dailyUsed = true;

                if (!Bot.Quests.IsDailyComplete(DailyQuest))
                    C.Logger($"Daily quest [{DailyQuest}] could not be turned in, skipping {Lightning} for now.");
                else if (!C.CheckInventory(item, quant))
                    LogWaitingOnDaily(quant);
                break;
            }

            if (!Bot.Player!.HasTarget)
                Bot.Combat.Attack("*");

            // VHL skill usage
            if (IsVHL)
            {
                if (Bot.Player!.Health <= 2500 && Bot.Skills.CanUseSkill(2))
                    Bot.Skills.UseSkill(2);

                if (Bot.Player!.HasTarget
                    && Bot.Player!.Target?.HP > 0
                    && !Bot.Self.Auras.Any(a => a?.Name == "Shackled")
                    && Bot.Skills.CanUseSkill(skillList[skillIndex]))
                {
                    Bot.Skills.UseSkill(skillList[skillIndex]);
                    skillIndex = (skillIndex + 1) % skillList.Length;
                }
            }

            Bot.Sleep(200);
        }
        Bot.Events.ExtensionPacketReceived -= QueenIonaListener;
        Bot.Events.MonsterKilled -= OnBossKilled;

        // Dead or still fighting: get out before the next farm starts
        if (gaveUp)
        {
            Bot.Wait.ForTrue(() => Bot.Player!.Alive, 60);
            C.JumpWait();
        }

        // Stop this fight's own rotation and quests so they don't run during the next farm.
        Core.DisableSkills();
        C.CancelRegisteredQuests();

        //turn all the stuffs back on from main scripts
        if (!dailyUsed && !gaveUp)
            C.SetOptions(true);

        // Same condition as Prep, which is what stored the gear
        if (AnotherScript || Bot.Config!.Get<bool>("DoEnh"))
            Adv.GearStore(true, true);
    }

    async void QueenIonaListener(dynamic packet)
    {
        if (packet?["params"]?.type?.ToString() != "json")
            return;

        if (!Bot.Player!.Alive)
            return;

        dynamic data = packet["params"].dataObj;
        if (data?.cmd?.ToString() != "event")
            return;

        string? zoneSet = data?.args?.zoneSet?.ToString();
        if (string.IsNullOrEmpty(zoneSet))
            return; // ignore empty packets

        // Wait until a charge appears (normal or inverted)
        string? chargeAura = null;
        while (!Bot.ShouldExit)
        {
            if (!Bot.Player!.Alive)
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

        // Zone coordinates
        (int x, int y) zoneA = (373, 447);
        (int x, int y) zoneB = (569, 442);

        // Determine if the aura is inverted
        bool inverted = chargeAura!.EndsWith("?");

        // Decide target
        (int x, int y) target;

        if (!inverted)
        {
            // Normal charges
            target = chargeAura == "Positive Charge"
                ? (zoneSet.Equals("A", StringComparison.OrdinalIgnoreCase) ? zoneB : zoneA)
                : (zoneSet.Equals("A", StringComparison.OrdinalIgnoreCase) ? zoneA : zoneB);
        }
        else
        {
            // Inverted charges (with ?)
            target = chargeAura == "Positive Charge?"
                ? (zoneSet.Equals("A", StringComparison.OrdinalIgnoreCase) ? zoneA : zoneB)
                : (zoneSet.Equals("A", StringComparison.OrdinalIgnoreCase) ? zoneB : zoneA);
        }

        try
        {
            await Task.Run(() => Bot.Player!.WalkTo(target.x, target.y));
        }
        catch (Exception ex)
        {
            if (Bot.Config!.Get<bool>("ZoneDebuglog"))
                C.Logger($"[Iona] WalkTo failed: {ex.Message}", "Listener");
        }

        if (Bot.Config!.Get<bool>("ZoneDebuglog"))
            C.Logger(
                $"Charge={chargeAura} | Zone={zoneSet} | Moving to {(target == zoneA ? "A" : "B")} | Inverted={inverted}",
                "Listener"
            );
    }
}
