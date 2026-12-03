using HarmonyLib;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace AleLuduMod.Patches.Misc;

[HarmonyPatch]
internal static class EnterCodeManagerPatch
{
    private static GameObject enterCodeSelectServer = null!;
    private static MainMenuManager mainMenuMgr = null!;

    [HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Awake))]
    [HarmonyPostfix]
    public static void MainMenuStart(MainMenuManager __instance) => mainMenuMgr = __instance;

    [HarmonyPatch(typeof(EnterCodeManager), nameof(EnterCodeManager.OnEnable))]
    [HarmonyPostfix]
    public static void EnterCodeOnEnable(EnterCodeManager __instance)
    {
        if (!AleLuduModConfig.EnterCodeSelectRegions.Value) return;

        if (SyzyfowyTouCompatibility.SyzyfowyTouIsLoaded || TheOtherRolesCompatibility.TheOtherRolesIsLoaded) return;

        var mainmenu = mainMenuMgr;
        if (mainmenu == null) return;
        ServerDropdown dropdown = null!;
        if (!enterCodeSelectServer)
        {
            var obj = UnityEngine.Object.Instantiate(mainmenu.createGameScreen.serverButton.transform.parent.gameObject, __instance.enterCodeField.transform.parent);
            obj.name = "EnterCodeSelectServer";
            obj.transform.localPosition = new(2.8596f, 1.234f);
            dropdown = UnityEngine.Object.Instantiate(mainmenu.createGameScreen.serverDropdown, obj.transform);
            enterCodeSelectServer = obj;
            if (!enterCodeSelectServer) return;
        }
        else
        {
            dropdown = enterCodeSelectServer.GetComponentInChildren<ServerDropdown>();
        }
        if (!dropdown) return;
        mainmenu.entercodeField.transform.parent.localPosition = new(-1.1106f, 0.12f);
        List<TextMeshPro> tmps = [];
        enterCodeSelectServer!.transform.Find("BlackSquare").transform.localPosition = new(0.554f, 0.658f, -1f);
        GameObject serverButton = enterCodeSelectServer!.transform.Find("ServerBox").gameObject;
        serverButton.transform.localPosition = new(-0.97f, 0f);
        tmps.Add(serverButton.transform.Find("Inactive/ClassicText").GetComponent<TextMeshPro>());
        tmps.Add(serverButton.transform.Find("Highlight/ClassicText").GetComponent<TextMeshPro>());
        void UpdateServer(string text)
        {
            tmps.Do(t => t.text = text);
        }
        string SetCurrentServer()
        {
            IRegionInfo currentRegion = ServerManager.Instance.CurrentRegion;
            return TranslationController.Instance.GetStringWithDefault(currentRegion.TranslateName, currentRegion.Name, []);
        }
        void OpenServerDropdown()
        {
            dropdown?.gameObject.SetActive(true);
            serverButton.SetActive(false);
        }
        void CloseServerDropdown()
        {
            serverButton.SetActive(true);
        }
        UpdateServer(SetCurrentServer());
        dropdown.transform.localPosition = new(0.5348f, -1.2209f, -15f);
        dropdown.transform.localScale = Vector2.one;
        dropdown.Initialize(new Action<string>(s => UpdateServer(s)), new Action(() => CloseServerDropdown()));
        var button = enterCodeSelectServer.transform.Find("ServerBox").GetComponent<PassiveButton>();
        button.OnClick = new();
        button.OnClick.AddListener((Action)(() => OpenServerDropdown()));
        dropdown.transform.GetChild(0).GetComponent<PassiveButton>().enabled = false;
    }
}