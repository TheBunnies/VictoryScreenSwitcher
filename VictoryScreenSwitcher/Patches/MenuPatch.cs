// using Assets.Scripts.UI.Panels;

using System;
using Il2CppAssets.Scripts.UI.Panels;
using MelonLoader;
using MuseDashMirror.Attributes;
using MuseDashMirror.EventArguments;
using UnityEngine;
using UnityEngine.UI;
// using static MuseDashMirror.UICreate.ToggleCreate;
using static MuseDashMirror.UIComponents.ToggleUtils;
namespace VictoryScreenSwitcher.Patches;

internal static class MenuPatch
{
    // [PnlMenuToggle("DJMax Screen", "DJMax Screen toggle", "hello")]
    internal static GameObject DJMAXToggle { get; set; }
    // [PnlMenuToggle("Arknights Screen", "Arknights Screen toggle", "hello")]
    internal static GameObject ArknightsToggle { get; set; }
    
    internal static void SwitchLanguagesPostfix(object sender, EventArgs e)
    {
        DJMAXToggle.transform.Find("Txt").GetComponent<Text>().text = "DJMax Screen";
        ArknightsToggle.transform.Find("Txt").GetComponent<Text>().text = "Arknights Screen";
    }
    
    // internal static void S1witchLanguagesPostfix()
    // {
    //     DJMAXToggle.transform.Find("Txt").GetComponent<Text>().text = "DJMax Screen";
    //     ArknightsToggle.transform.Find("Txt").GetComponent<Text>().text = "Arknights Screen";
    // }
    

    internal static void MenuPatchPostfix(object sender, PnlMenuEventArgs e)
    {
        var gameObject = new GameObject("VictorySceneSwitcher");
        gameObject.transform.SetParent(e.PnlMenu.transform);
        var toggleGroup = gameObject.AddComponent<ToggleGroup>();
        toggleGroup.allowSwitchOff = true;
        
        GameObject vSelect = null;
        
        MelonLogger.Msg($"this is {e.PnlMenu.transform.parent?.parent.name}");
        
        foreach (var @object in e.PnlMenu.transform.parent.parent.Find("Forward"))
        {
            var transform = @object.Cast<Transform>();
            if (transform.name == "PnlVolume")
            {
                vSelect = transform.gameObject;
            }
        }
        
        
        if (DJMAXToggle == null && vSelect != null)
        {
            DJMAXToggle = CreatePnlMenuToggle(
                "DJMax Screen",
                "DJMAX screen toggle",
                Save.Settings.IsDJMAXToggled,
                new Action<bool>(value => Save.Settings.IsDJMAXToggled = value));
            DJMAXToggle.TryGetComponent(out Toggle ToggleComponent);
            ToggleComponent.group = toggleGroup;
        }
        
        if (ArknightsToggle == null && vSelect != null)
        {
            ArknightsToggle = CreatePnlMenuToggle(
                "Arknights Screen",
                "Arknights screen toggle",
                Save.Settings.IsArknightsToggled,
                new Action<bool>(value => Save.Settings.IsArknightsToggled = value));
            
            ArknightsToggle.TryGetComponent(out Toggle ToggleComponent);
            ToggleComponent.group = toggleGroup;
        }
    }

    // internal static unsafe void M1enuPatchPostfix(PnlMenu __instance)
    // {
    //     var gameObject = new GameObject("VictorySceneSwitcher");
    //     gameObject.transform.SetParent(__instance.transform);
    //     gameObject.AddComponent<ToggleGroup>();
    //     gameObject.GetComponent<ToggleGroup>().allowSwitchOff = true;
    //
    //     GameObject vSelect = null;
    //     foreach (var @object in __instance.transform.parent.parent.Find("Forward"))
    //     {
    //         var transform = @object.Cast<Transform>();
    //         if (transform.name == "PnlVolume") vSelect = transform.gameObject;
    //     }
    //
    //     fixed (bool* isDJMAXToggled = &Save.Settings.IsDJMAXToggled)
    //     {
    //         if (DJMAXToggle == null && vSelect != null)
    //             DJMAXToggle = CreatePnlMenuToggle("DJMAX screen toggle", isDJMAXToggled, "DJMax Screen", gameObject,
    //                 gameObject.GetComponent<ToggleGroup>());
    //     }
    //
    //     fixed (bool* isArknightsToggled = &Save.Settings.IsArknightsToggled)
    //     {
    //         if (ArknightsToggle == null && vSelect != null)
    //             ArknightsToggle = CreatePnlMenuToggle("Arknights screen toggle", isArknightsToggled, "Arknights Screen",
    //                 gameObject, gameObject.GetComponent<ToggleGroup>());
    //     }
    // }
}
