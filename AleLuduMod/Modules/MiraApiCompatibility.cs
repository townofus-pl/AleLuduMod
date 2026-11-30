using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using System;
using System.Linq;
using System.Reflection;

namespace AleLuduMod.Modules;

public static class MiraApiCompatibility
{
    public const string MiraApiGuid = "mira.api";
    public static bool MiraApiLoaded { get; private set; }
    private static BasePlugin MiraApiPlugin { get; set; }
    private static Assembly MiraApiAssembly { get; set; }
    private static Type[] MiraApiTypes { get; set; }

    public static void Initialize() => InitMiraApi();

    private static void InitMiraApi()
    {
        if (!IL2CPPChainloader.Instance.Plugins.TryGetValue(MiraApiGuid, out var value)) return;

        MiraApiPlugin = (value.Instance as BasePlugin)!;
        MiraApiAssembly = MiraApiPlugin.GetType().Assembly;

        MiraApiTypes = AccessTools.GetTypesFromAssembly(MiraApiAssembly);

        var playerMenu = MiraApiTypes.FirstOrDefault(t => t.Name == "CustomPlayerMenu");
        if (playerMenu == null)
        {
            Error("Couldn't find type CustomPlayerMenu in MiraAPI");
            return;
        }

        var menuBegin = playerMenu.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
            .Where(method => method.Name == "Begin");

        Message($"Found {menuBegin.Count()} CustomPlayerMenu.Begin methods in MiraAPI");

        if (menuBegin.Count() == 0)
        {
            Error("Could not find any compatible CustomPlayerMenu.Begin method");
            return;
        }

        var harmony = new Harmony("aleludu.miraapi.patch");
        foreach (var type in menuBegin)
        {
            harmony.Patch(type, null, new HarmonyMethod(AccessTools.Method(typeof(ShapeshifterMinigamePatch), nameof(ShapeshifterMinigamePatch.BeginPostfix))));
        }

        MiraApiLoaded = true;
        Message("MiraAPI was detected and patched");
    }
}