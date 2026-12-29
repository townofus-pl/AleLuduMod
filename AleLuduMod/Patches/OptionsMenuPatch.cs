using HarmonyLib;
using Reactor.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace AleLuduMod.Patches;

[HarmonyPatch(typeof(OptionsMenuBehaviour))]
public static class OptionsMenuPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(OptionsMenuBehaviour.Start))]
    public static void CreateButtons(OptionsMenuBehaviour __instance)
    {
        var temp = GameObject.Find("Remap Controls")?.GetComponent<PassiveButton>();
        if (temp == null)
        {
            Error("Failed to find Remap Controls button. Cannot create Force 4 Columns toggle button.");
            return;
        }
        var red = Color.red.ToTextColor();
        var green = Color.green.ToTextColor();

        var toggleButton = Object.Instantiate(temp, __instance.transform);
        toggleButton.gameObject.name = "AleLuduToggleButton";
        toggleButton.transform.localScale = new Vector3(1f, 1.2f, 1f);
        var rollover = toggleButton.GetComponent<ButtonRolloverHandler>();
        rollover.OverColor = Color.white;
        var text = toggleButton.GetComponentInChildren<TextMeshPro>();
        text.GetComponent<TextTranslatorTMP>()?.DestroyImmediate();
        text.text = $"Force 4 Columns: <b>{(AleLuduModConfig.Force4Columns.Value ? $"{green}On" : $"{red}Off")}</b>";
        text.transform.localScale = new Vector3(1f, 1 / 1.2f, 1f);
        var aspect = toggleButton.gameObject.AddComponent<AspectPosition>();
        aspect.Alignment = AspectPosition.EdgeAlignments.LeftBottom;
        aspect.DistanceFromEdge = new Vector3(1.3f, 0.58f);
        aspect.AdjustPosition();

        toggleButton.OnClick = new Button.ButtonClickedEvent();
        toggleButton.OnClick.AddListener((UnityAction)(() =>
        {
            AleLuduModConfig.Force4Columns.Value = !AleLuduModConfig.Force4Columns.Value;
            toggleButton.GetComponentInChildren<TextMeshPro>().text = $"Force 4 Columns: <b>{(AleLuduModConfig.Force4Columns.Value ? $"{green}On" : $"{red}Off")}</b>";
            toggleButton.GetComponent<ButtonRolloverHandler>().OverColor = Color.white;
        }));
    }
}