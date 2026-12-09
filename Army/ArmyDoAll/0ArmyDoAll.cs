/*
name: ArmyDoAll
description: Takes a squad of up to four accounts in lockstep from level 1 to the end of the aqwtracker.com checklist, reusing existing scripts. Runs dailies by critical path; ultras need four accounts. Free by default: AC purchases are opt-in per account.
tags: army, doall, farmerjoe, progression, checklist, aqwtracker, endgame, dailies, ultras, squad
version: 0.1.0
*/
//cs_include Scripts/CoreBots.cs
//cs_include Scripts/Army/ArmyDoAll/CoreArmyDoAll.cs
using Skua.Core.Interfaces;
using Skua.Core.Options;

public class ArmyDoAll
{
    private IScriptInterface Bot => IScriptInterface.Instance;
    private CoreBots Core => CoreBots.Instance;

    public bool DontPreconfigure = true;
    // Options are per account: each client keeps its own AC choices.
    public string OptionsStorage = "ArmyDoAll-" + (IScriptInterface.Instance?.Player?.Username ?? "default").ToLowerInvariant();
    public List<IOption> Options = CoreArmyDoAll.BuildOptions();

    public void ScriptMain(IScriptInterface bot)
    {
        Core.SetOptions();

        new CoreArmyDoAll().Run();

        Core.SetOptions(false);
    }
}
