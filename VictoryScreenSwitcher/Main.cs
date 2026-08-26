using System.IO;
using MelonLoader;
using Tomlet;

namespace VictoryScreenSwitcher;

partial class Main : MelonMod
{
    public override void OnInitializeMelon()
    {
        Save.Load();
        LoggerInstance.Msg($"{nameof(VictoryScreenSwitcher)} is loaded!");
    }

    public override void OnDeinitializeMelon()
    {
        File.WriteAllText(Save.ConfigPath, TomletMain.TomlStringFrom(Save.Settings));
    }
}
