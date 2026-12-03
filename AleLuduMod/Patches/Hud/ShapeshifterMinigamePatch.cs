using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AleLuduMod.Patches.Hud;

internal static class ShapeshifterMinigamePatch
{
    [HarmonyPatch(typeof(ShapeshifterMinigame), nameof(ShapeshifterMinigame.Begin))]
    public static class ShapeshifterMinigame_Begin
    {
        public static void Postfix(ShapeshifterMinigame __instance)
        {
            __instance.gameObject.AddComponent<ShapeshifterMinigameBehaviour>().shapeshifterMinigame = __instance;
        }
    }

    // It is used to patch CustomPlayerMenu.Begin in MiraAPI
    public static void BeginPostfix(dynamic __instance)
    {
        var targets = __instance.potentialVictims as List<ShapeshifterPanel>;
        if (targets == null || targets.Count() < 16 && !AleLuduModConfig.Force4Columns.Value) return;

        var i = 0;

        foreach (var panel in targets)
        {
            panel.gameObject.SetActive(true);

            var row = i / 4;
            var col = i % 4;
            var buttonTransform = panel.transform;
            buttonTransform.localScale *= 0.75f;
            buttonTransform.localPosition = new Vector3(
                -0.8f + 1.95f * col * 1.1f - 2.4f,
                2.15f + -0.65f * row * 0.9255f - 0.65f,
                buttonTransform.localPosition.z
            );
            i++;
        }
    }
}