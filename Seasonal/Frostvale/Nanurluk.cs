/*
name: Nanurluk
description: Completes the quest chain in /nanurluk.
tags: nanurluk, story, quests, nanurluk
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreStory.cs
using Skua.Core.Interfaces;

public class Nanurluk
{
    private IScriptInterface Bot => IScriptInterface.Instance;
    private CoreBots Core => CoreBots.Instance;
    private static CoreStory Story { get => _Story ??= new CoreStory(); set => _Story = value; }
    private static CoreStory _Story;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.SetOptions();
        Storyline();
        Core.SetOptions(false);
    }

    public void Storyline()
    {
        if (Core.isCompletedBefore(10973)||!Core.isSeasonalMapActive("nanurluk"))
            return;

        Story.PreLoad(this);

        string[] UseableMonsters =
        [
            "Nanurluk", // UseableMonsters[0]
            "Ursice Ranger", // UseableMonsters[1]
            "Ursice Warrior", // UseableMonsters[2]
        ];

        // 10971 | Bear’s Necessities
        if (!Story.QuestProgression(10971))
        {
            Story.KillQuest(10971, "nanurluk", UseableMonsters[2]); // Picanick Basket x12
        }

        // 10972 | Flare Bear Scare
        if (!Story.QuestProgression(10972))
        {
            Story.KillQuest(10972, "nanurluk", UseableMonsters[1]); // Bear Flare x6
        }

        // 10973 | Nab the Nanurluk!
        if (!Story.QuestProgression(10973))
        {
            Story.KillQuest(10973, "nanurluk", UseableMonsters[0]); // Nanurluk Claw x1
        }
    }
}
