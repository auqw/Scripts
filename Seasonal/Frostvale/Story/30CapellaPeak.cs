/*
name: CapellaPeak
description: Completes the quest chain in /capellapeak.
tags: capellapeak, story, quests, capellapeak
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/Seasonal/Frostvale/Story/CoreFrostvale.cs
using Skua.Core.Interfaces;

public class CapellaPeak
{
    private IScriptInterface Bot => IScriptInterface.Instance;
    private CoreBots Core => CoreBots.Instance;
    private static CoreStory Story { get => _Story ??= new CoreStory(); set => _Story = value; }
    private static CoreStory _Story;
	private static CoreFrostvale Frost{ get => _Frost ??= new CoreFrostvale(); set => _Frost = value; }
    private static CoreFrostvale _Frost;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.SetOptions();
        Frost.CapellaPeak();
        Core.SetOptions(false);
    }
}
