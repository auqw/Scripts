/*
name: Sovereign Of Storms Class
description: This script will farm the Sovereign Of Storms class (without the ultras part).
tags: sos, sovereign, sovereignofstorms, lothian treasury, queen iona, iona, class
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
//cs_include Scripts/Other/MergeShops/LothianTreasuryMerge.cs
//cs_include Scripts/Ultrasv3/Entwined Eclipse/CoreEngine.cs
//cs_include Scripts/Ultrasv3/DependenciesMerge/QueenIona.cs
//cs_include Scripts/Ultrasv3/Entwined Eclipse/CoreUltra.cs
using Skua.Core.Interfaces;

public class SovereignOfStorms
{
    private IScriptInterface Bot => IScriptInterface.Instance;
    private CoreBots Core => CoreBots.Instance;
    private static CoreAdvanced Adv
    {
        get => _Adv ??= new CoreAdvanced();
        set => _Adv = value;
    }
    private static CoreAdvanced _Adv;
    private static LothianTreasuryMerge LTM
    {
        get => _LTM ??= new LothianTreasuryMerge();
        set => _LTM = value;
    }
    private static LothianTreasuryMerge _LTM;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.SetOptions();

        GetSOS();

        Core.SetOptions(false);
    }

    public void GetSOS(bool rankUpClass = true)
    {
        if (Core.CheckInventory("Sovereign of Storms"))
        {
            if (rankUpClass)
                Adv.RankUpClass("Sovereign of Storms");
            return;
        }

        LTM.BuyAllMerge("Sovereign of Storms");

        if (!Core.CheckInventory("Sovereign of Storms"))
        {
            Core.CheckInventory("Lothian's Lightning");
            int lightning = Bot.Inventory.GetQuantity("Lothian's Lightning");
            Core.Logger(
                lightning < 10
                    ? $"Can't buy the class yet: Lothian's Lightning {lightning}/10. Without membership or the \"Queen Iona Bank Companion\" pet it is limited to 1 per day, so run this again after the daily reset."
                    : "Can't buy the class yet, check the log above for what is missing."
            );
            return;
        }

        if (rankUpClass)
            Adv.RankUpClass("Sovereign of Storms");
    }
}
