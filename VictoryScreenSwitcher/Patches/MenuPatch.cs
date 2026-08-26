using System;
using MuseDashMirror.Attributes;
using MuseDashMirror.Attributes.EventAttributes.PatchEvents;
using MuseDashMirror.EventArguments;
using UnityEngine;
using UnityEngine.UI;

namespace VictoryScreenSwitcher.Patches;

internal static partial class MenuPatch
{
    private static ToggleGroup _victoryToggleGroup;

    private static bool IsDJMAXToggled
    {
        get => Save.Settings.IsDJMAXToggled;
        set => Save.Settings.IsDJMAXToggled = value;
    }

    private static bool IsArknightsToggled
    {
        get => Save.Settings.IsArknightsToggled;
        set => Save.Settings.IsArknightsToggled = value;
    }

    private static ToggleGroup VictoryToggleGroup
    {
        get
        {
            if (_victoryToggleGroup != null)
                return _victoryToggleGroup;

            var gameObject = new GameObject("VictorySceneSwitcher");
            _victoryToggleGroup = gameObject.AddComponent<ToggleGroup>();
            _victoryToggleGroup.allowSwitchOff = true;
            return _victoryToggleGroup;
        }
    }

    //nameof(VictoryToggleGroup)
    [PnlMenuToggle(
        "DJMAX screen toggle",
        "DJMax Screen",
        nameof(IsDJMAXToggled),
        nameof(VictoryToggleGroup))]
    internal static GameObject DJMAXToggle { get; set; }

    [PnlMenuToggle(
        "Arknights screen toggle",
        "Arknights Screen",
        nameof(IsArknightsToggled),
        nameof(VictoryToggleGroup))]
    internal static GameObject ArknightsToggle { get; set; }

    [MenuSelectPatch]
    private static void DisableToggle(object sender, MenuSelectEventArgs e)
    {
        // MenuSelect may fire before PnlMenu creates the custom toggles.
        var showToggles = e != null && e.ListIndex == 0 && e.Index == 0 && e.IsOn;

        if (DJMAXToggle != null)
            DJMAXToggle.SetActive(showToggles);

        if (ArknightsToggle != null)
            ArknightsToggle.SetActive(showToggles);
    }
    
    // [SwitchLanguagesPatch]
    // internal static void SwitchLanguagesPostfix(object sender, SwitchLanguagesEventArgs e)
    // {
    //     UpdateToggleLabels();
    // }

    // MuseDashMirror 3.4.1 validates the attributed overload with
    // SwitchLanguagesEventArgs, while the generated subscription uses EventHandler.
    // private static void SwitchLanguagesPostfix(object sender, EventArgs e)
    // {
    //     UpdateToggleLabels();
    // }

    private static void UpdateToggleLabels()
    {
        if (DJMAXToggle != null)
            DJMAXToggle.transform.Find("Txt").GetComponent<Text>().text = "DJMax Screen";

        if (ArknightsToggle != null)
            ArknightsToggle.transform.Find("Txt").GetComponent<Text>().text = "Arknights Screen";
    }
}
