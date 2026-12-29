using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Reactor;
using Reactor.Networking;
using Reactor.Networking.Attributes;
using Reactor.Utilities;

namespace AleLuduMod;

[BepInAutoPlugin("pl.townofus.aleludu", "AleLuduMod")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
[ReactorModFlags(ModFlags.RequireOnHost)]
[BepInIncompatibility("xyz.crowdedmods.crowdedmod")] // CrowdedMod is incompatible, because it modifies the interface of the Meeting / Vitals / Shapeshifter Menu.
[BepInIncompatibility("dev.allofus.overloaded")] // Overloaded is incompatible, because it modifies the interface of the Meeting / Vitals / Shapeshifter Menu.
public partial class AleLuduModPlugin : BasePlugin
{
    // Implementation for Starlight. Used to skip or disable some patches that are already in Starlight
    public static bool IsMobile => Constants.GetPlatformType() is Platforms.Android or Platforms.IPhone;

    // In Classic, it is recommended to set a number <= 28. Does not apply to HideNSeek.
    public const int MaxPlayers = 127;

    private Harmony Harmony { get; } = new(Id);

    public static bool IsDevBuild => true;

    public override void Load()
    {
        AleLuduModConfig.Bind(Config);

        ReactorCredits.Register("AleLuduMod", Version, IsDevBuild, ReactorCredits.AlwaysShow);

        // Register compatibility with other mods
        IL2CPPChainloader.Instance.Finished += MiraApiCompatibility.Initialize;
        IL2CPPChainloader.Instance.Finished += TheOtherRolesCompatibility.Initialize;
        IL2CPPChainloader.Instance.Finished += StellarRolesCompatibility.Initialize;
        IL2CPPChainloader.Instance.Finished += AllTheRolesCompatibility.Initialize;
        IL2CPPChainloader.Instance.Finished += SyzyfowyTouCompatibility.Initialize;

        Harmony.PatchAll();

        RemoveDefaultServer.RemoveVanillaServer();
    }
}