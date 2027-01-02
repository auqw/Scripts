/*
name: Possibility Story
description: This script will complete the storyline in /possibility
tags: possibility, calladus, dragon master, distortion one, new year, seasonal, story
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/CoreStory.cs
//cs_include Scripts/Seasonal/NewYear/CoreNewYear.cs
using Skua.Core.Interfaces;

public class Possibility
{
    private IScriptInterface Bot => IScriptInterface.Instance;
    private CoreBots Core => CoreBots.Instance;
    private static CoreNewYear NY
    {
        get => _NY ??= new CoreNewYear();
        set => _NY = value;
    }
    private static CoreNewYear _NY;

    public void ScriptMain(IScriptInterface Bot)
    {
        Core.SetOptions();

        NY.Possibility();

        Core.SetOptions(false);
    }
}
