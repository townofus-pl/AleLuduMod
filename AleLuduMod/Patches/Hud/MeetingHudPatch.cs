using HarmonyLib;

namespace AleLuduMod.Patches.Hud;

internal static class MeetingHudPatch
{
    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
    public static class MeetingHud_Start
    {
        public static void Postfix(MeetingHud __instance)
        {
            __instance.gameObject.AddComponent<MeetingHudBehaviour>().meetingHud = __instance;
        }
    }
}