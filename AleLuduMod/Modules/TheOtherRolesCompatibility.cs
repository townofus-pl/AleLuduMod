using BepInEx.Unity.IL2CPP;

namespace AleLuduMod.Modules;

public static class TheOtherRolesCompatibility
{
    public const string TheOtherRolesGuid = "me.eisbison.theotherroles";
    public static bool TheOtherRolesIsLoaded { get; private set; }

    public static void Initialize() => InitTheOtherRoles();

    private static void InitTheOtherRoles()
    {
        if (!IL2CPPChainloader.Instance.Plugins.TryGetValue(TheOtherRolesGuid, out var value)) return;

        TheOtherRolesIsLoaded = true;
        Message("The Other Roles has successfully loaded!");
    }
}