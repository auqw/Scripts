/*
name: KillYoshinoBoss
description: null
tags: null
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreAdvanced.cs
//cs_include Scripts/CoreFarms.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;

public class KillYoshinoBoss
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

    // Yoshino's Quest chain: Yoshino - Level 1..12 (one-time quests, a new level unlocks each day)
    private static readonly int[] YoshinoQuests = { 10998, 10999, 11000, 11001, 11002, 11003, 11004, 11005, 11006, 11007, 11008, 11009 };

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.SetOptions();

        Yoshino();
        Core.SetOptions(false);
    }

    public void Yoshino()
    {
        bool didAny = false;
        foreach (int quest in YoshinoQuests)
        {
            // These are one-time quests (the game answers "One Time Quest Only" to a repeat), so
            // IsAvailable is not enough: skip every level this character has already finished.
            if (Bot.Quests.HasBeenCompleted(quest) || !Bot.Quests.IsAvailable(quest))
                continue;

            Core.Logger($"KillYoshinoBoss: doing quest {quest}.");
            Core.EquipClass(ClassType.Solo);

            // Core.EnsureAccept returns true even when the server rejects the quest (for example
            // "One Time Quest Only"), so confirm that the quest really entered progress.
            if (!Core.EnsureAccept(quest) || !Bot.Quests.IsInProgress(quest))
            {
                Core.Logger($"KillYoshinoBoss: could not accept quest {quest}.");
                continue;
            }
            Core.KillMonster("yoshino", "r2", "Right", "*", "Limited Event Monster Proof");
            Core.JumpWait();
            Farm.ToggleBoost(BoostType.Gold);
            Core.Sleep();
            Core.EnsureComplete(quest);
            Farm.ToggleBoost(BoostType.Gold, false);
            didAny = true;
            break; // Only one level per run; the next one unlocks after the daily reset.
        }

        if (!didAny)
            Core.Logger("KillYoshinoBoss: no Yoshino quest available right now (all levels done or the event has ended).");
    }
}
