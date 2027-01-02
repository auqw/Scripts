/*
name: Possibility
description: Completes the quest chain in /possibility.
tags: possibility, story, quests, possibility
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreStory.cs
using Skua.Core.Interfaces;

public class Possibility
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
        if (Core.isCompletedBefore(11011))
            return;

        Story.PreLoad(this);

        string[] UseableMonsters =
        [
            "Calladus, Dragon Master", // UseableMonsters[0]
        ];

        // 11011 | Distortion One: The Dragon Master
        if (!Story.QuestProgression(11011))
        {
            Story.KillQuest(11011, "possibility", UseableMonsters[0]); // Seeker’s Remnant x1
        }
    }
}
