using System;
using System.IO;
using MelonLoader;
using MuseDashMirror;
using MuseDashMirror.Attributes.EventAttributes.PatchEvents;
using MuseDashMirror.EventArguments;
// using MuseDashMirror.CommonPatches;
using Tomlet;
using static VictoryScreenSwitcher.Patches.MenuPatch;

namespace VictoryScreenSwitcher;

partial class Main : MelonMod
{
    public override void OnInitializeMelon()
    {
        Save.Load();
        PatchEvents.MenuSelectPatch += DisableToggle;
        PatchEvents.PnlMenuPatch += MenuPatchPostfix;
        PatchEvents.SwitchLanguagesPatch += SwitchLanguagesPostfix;
        LoggerInstance.Msg($"{nameof(VictoryScreenSwitcher)} is loaded!");
    }
    
    private void DisableToggle(object sender, MenuSelectEventArgs e)
    {
        // MenuSelect may fire before PnlMenu creates the custom toggles.
        var showToggles = e != null && e.ListIndex == 0 && e.Index == 0 && e.IsOn;

        if (DJMAXToggle != null)
            DJMAXToggle.SetActive(showToggles);

        if (ArknightsToggle != null)
            ArknightsToggle.SetActive(showToggles);
    }

    public override void OnDeinitializeMelon()
    {
        File.WriteAllText(Save.ConfigPath, TomletMain.TomlStringFrom(Save.Settings));
    }

    // private void DisableToggle(int listIndex, int index, bool isOn)
    // {
    //     if (listIndex == 0 && index == 0 && isOn)
    //     {
    //         DJMAXToggle.SetActive(true);
    //         ArknightsToggle.SetActive(true);
    //     }
    //     else
    //     {
    //         DJMAXToggle.SetActive(false);
    //         ArknightsToggle.SetActive(false);
    //     }
    // }
}
