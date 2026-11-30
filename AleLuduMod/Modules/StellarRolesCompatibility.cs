using BepInEx.Unity.IL2CPP;

namespace AleLuduMod.Modules;

public static class StellarRolesCompatibility
{
    public const string StellarRolesGuid = "me.fluff.stellarroles";
    public static bool StellarRolesIsLoaded { get; private set; }

    public static void Initialize() => InitStellarRoles();

    private static void InitStellarRoles()
    {
        if (!IL2CPPChainloader.Instance.Plugins.TryGetValue(StellarRolesGuid, out var value)) return;

        StellarRolesIsLoaded = true;
        Message("Stellar Roles has successfully loaded!");
    }
}