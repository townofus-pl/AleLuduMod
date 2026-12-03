using BepInEx.Configuration;

namespace AleLuduMod;

public static class AleLuduModConfig
{
    public static ConfigEntry<bool> Force4Columns { get; set; }
    public static ConfigEntry<bool> EnterCodeSelectRegions { get; set; }

    public static void Bind(ConfigFile config)
    {
        Force4Columns = config.Bind("UI/Visual", "Force 4 Columns", false, "Always display 4 columns in Meeting, Vitals & Shapeshifter Menu");
        EnterCodeSelectRegions = config.Bind("UI/Visual", "Enter Code Select Regions", false, "Enable the server selection dropdown in the Enter Code screen");
    }
}