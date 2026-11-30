using HarmonyLib;

namespace AleLuduMod.Patches.Hud;

internal static class VitalsMinigamePatch
{
    [HarmonyPatch(typeof(VitalsMinigame), nameof(VitalsMinigame.Begin))]
    public static class VitalsMinigame_Begin
    {
        public static void Postfix(VitalsMinigame __instance)
        {
            __instance.gameObject.AddComponent<VitalsMinigameBehaviour>().vitalsMinigame = __instance;
        }
    }
}