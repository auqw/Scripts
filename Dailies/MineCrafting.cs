/*
name: Mine Crafting Daily
description: Automatically does the MineCrafting quest for you and picks what metals are needed.
tags: daily, mine, crafting, metal, barium, copper, silver, aluminum, gold, iron, platinum, BLOD
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreDailies.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/Good/BLoD/CoreBLOD.cs
//cs_include Scripts/Story/BattleUnder.cs
using Skua.Core.Interfaces;

public class MineCrafting
{
    private static IScriptInterface Bot => IScriptInterface.Instance;
    private static CoreBots Core => CoreBots.Instance;
    private static CoreDailies Daily
    {
        get => _Daily ??= new CoreDailies();
        set => _Daily = value;
    }
    private static CoreDailies _Daily;
    private static CoreBLOD BLOD
    {
        get => _BLOD ??= new CoreBLOD();
        set => _BLOD = value;
    }
    private static CoreBLOD _BLOD;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.SetOptions();

        DoMinecrafting();

        Core.SetOptions(false);
    }

    public void DoMinecrafting()
    {
        BLOD.UnlockMineCrafting();

        if (Daily.CheckDailyv2(2091))
        {
            if (!Core.CheckInventory("Blinding Light of Destiny", toInv: false))
            {
                Core.Logger("Blinding Light of Destiny not owned yet getting metals");
                Daily.MineCrafting(new[] { "Barium", "Copper", "Silver" }, 1, ToBank: true);
            }
            else if (!Core.CheckInventory("Necrotic Sword of Doom", toInv: false))
            {
                Core.Logger("NSoD not owned yet getting metals");
                Daily.MineCrafting(new[] { "Barium" }, 4, ToBank: true);
            }
            else
            {
                Core.Logger("BLoD & NSoD owned, getting extra metals.");
                Daily.MineCrafting(
                    new[] { "Aluminum", "Barium", "Gold", "Iron", "Copper", "Silver", "Platinum" },
                    1,
                    ToBank: true
                );
            }
        }
        Core.Logger("Finished MineCrafting, Checking HardCore Metals(mem)");
        // 2090 unlocks Hard Core Metals, 2098 is the daily itself
        if (!Core.IsMember || !Core.isCompletedBefore(2090) || !Daily.CheckDailyv2(2098))
        {
            Core.Logger(
                !Core.IsMember
                    ? "Membership required for SDK + HardCoreMetals stopping."
                    : !Core.isCompletedBefore(2090)
                        ? "Hard Core Metals is not unlocked yet, skipping."
                        : "Daily already complete, try tomarrow."
            );
            return;
        }

        if (!Core.CheckInventory("Sepulchure's DoomKnight Armor", toInv: false))
        {
            Dictionary<string, int> hardcoreMetals = new()
            {
                { "Rhodium", 2 },
                { "Beryllium", 1 },
                { "Chromium", 2 },
            };

            foreach (var metal in hardcoreMetals)
            {
                if (Core.CheckInventory(metal.Key, metal.Value, toInv: false))
                    continue;

                if (!Daily.CheckDailyv2(2098, false, false, metal.Key))
                    return;

                Daily.HardCoreMetals(new[] { metal.Key }, metal.Value, true);
            }
        }
        else
        {
            string[] metals = { "Arsenic", "Beryllium", "Chromium", "Palladium", "Rhodium", "Thorium", "Mercury" };

            if (!Core.CheckInventory(metals, 1, toInv: false))
                Daily.HardCoreMetals(metals, 1, ToBank: true);
        }
    }
}
