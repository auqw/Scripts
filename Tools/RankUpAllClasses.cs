/*
name: RankUpAllClasses
description: rank up all classes
tags: rank, up, class, rank class, rank up class, rank up all class, class rank, class points
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreFarms.cs
//cs_include Scripts/CoreAdvanced.cs
using Skua.Core.Interfaces;
using Skua.Core.Models.Items;
using Skua.Core.Options;

public class RankUpAll
{
    public IScriptInterface Bot => IScriptInterface.Instance;
    public CoreBots Core => CoreBots.Instance;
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

    public string OptionsStorage = "RankUpAll";
    public bool DontPreconfigure = true;
    public List<IOption> Options = new()
    {
        new Option<bool>(
            "inclBank",
            "Include Bank",
            "If True, will also rank up all unranked classes in the bank",
            false
        ),
        CoreBots.Instance.SkipOptions,
    };

    public void ScriptMain(IScriptInterface bot)
    {
        Core.SetOptions();

        RankUpAllClasses(Bot.Config!.Get<bool>("inclBank"));

        Core.SetOptions(false);
    }

    public void RankUpAllClasses(bool includeBank = false)
    {
        InventoryItem? initialClass = Bot
            .Inventory.Items.FirstOrDefault(c => c.Category == ItemCategory.Class && c.Equipped);
        if (initialClass == null)
        {
            Core.Logger("Could not identify the equipped class item.");
            return;
        }

        int initialClassId = initialClass.ID;
        HashSet<string> excludedClassNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "Hobo Highlord",
            "No Class",
            "Obsidian No Class",
            "Hollowborn No-Class",
        };

        bool IsRankableClass(InventoryItem item) =>
            item.Category == ItemCategory.Class
            && item.ID != initialClassId
            && item.Quantity < 302500
            && !excludedClassNames.Contains(item.Name)
            && (Core.IsMember || !item.Upgrade);

        List<InventoryItem> selectedClasses = Bot
            .Inventory.Items.Where(IsRankableClass)
            .ToList();
        HashSet<int> bankClassIds = new();
        if (includeBank)
        {
            List<InventoryItem> bankClasses = Bot
                .Bank.Items.Where(IsRankableClass)
                .ToList();

            selectedClasses.AddRange(bankClasses);
            bankClassIds.UnionWith(bankClasses.Select(item => item.ID));
        }

        Core.Logger(
            "Classes to Rank: "
                + string.Join(", ", selectedClasses.Select(item => $"{item.Name} [ID {item.ID}]"))
        );

        HashSet<int> rankedClassIds = new();
        foreach (InventoryItem classItem in selectedClasses)
        {
            if (!rankedClassIds.Add(classItem.ID))
                continue;

            Adv.RankUpClass(classItem.ID, false);

            Core.Equip(initialClassId);

            if (bankClassIds.Contains(classItem.ID))
                Core.ToBank(classItem.ID);
        }
    }
}
