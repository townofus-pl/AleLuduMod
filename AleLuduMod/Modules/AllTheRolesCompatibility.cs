using BepInEx.Unity.IL2CPP;

namespace AleLuduMod.Modules;

public static class AllTheRolesCompatibility
{
    public const string AllTheRolesGuid = "com.zeo.alltheroles";
    public static bool AllTheRolesIsLoaded { get; private set; }

    public static void Initialize() => InitAllTheRoles();

    private static void InitAllTheRoles()
    {
        if (!IL2CPPChainloader.Instance.Plugins.TryGetValue(AllTheRolesGuid, out var value)) return;

        AllTheRolesIsLoaded = true;
        Message("All The Roles has successfully loaded!");
    }
}