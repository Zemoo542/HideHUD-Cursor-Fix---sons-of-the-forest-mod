using System;
using HarmonyLib;
using RedLoader;
using SonsSdk;
using UnityEngine;

namespace HideHUDCursorFix;

public class HideHUDCursorFixMod : SonsMod
{
    private const string LogPrefix = "[HideHUDCursorFix] ";
    private const string HudCanvasPath = "PlayerUI/ScreenSpaceCanvas";
    private const string CursorCanvasPath = "PlayerUI/ScreenSpaceCanvas/SoftwareCursor";

    private static CanvasGroup? _hudGroup;

    protected override void OnSdkInitialized()
    {
        var hudController = AccessTools.TypeByName("HideHUD.HudController");
        if (hudController == null)
        {
            RLog.Error(LogPrefix + "HideHUD is not installed, nothing to patch.");
            return;
        }

        try
        {
            var harmony = new HarmonyLib.Harmony("Zemo.HideHUDCursorFix");
            harmony.Patch(AccessTools.Method(hudController, "IsExcluded"), postfix: new HarmonyMethod(typeof(HideHUDCursorFixMod), nameof(IsExcludedPostfix)));
            harmony.Patch(AccessTools.Method(hudController, "HideAll"), postfix: new HarmonyMethod(typeof(HideHUDCursorFixMod), nameof(HideAllPostfix)));
            harmony.Patch(AccessTools.Method(hudController, "ShowAll"), postfix: new HarmonyMethod(typeof(HideHUDCursorFixMod), nameof(ShowAllPostfix)));
            RLog.Msg(LogPrefix + "HideHUD patched, the inventory cursor stays visible while the HUD is hidden.");
        }
        catch (Exception exception)
        {
            RLog.Error(LogPrefix + "Could not patch HideHUD: " + exception);
        }
    }

    private static void IsExcludedPostfix(string __0, ref bool __result)
    {
        if (__0.EndsWith(HudCanvasPath) || __0.EndsWith(CursorCanvasPath))
        {
            __result = true;
        }
    }

    private static void HideAllPostfix()
    {
        if (_hudGroup == null)
        {
            _hudGroup = CreateHudGroup();
            if (_hudGroup == null)
            {
                return;
            }
        }

        _hudGroup.alpha = 0f;
        _hudGroup.blocksRaycasts = false;
    }

    private static void ShowAllPostfix()
    {
        if (_hudGroup == null)
        {
            return;
        }

        _hudGroup.alpha = 1f;
        _hudGroup.blocksRaycasts = true;
    }

    private static CanvasGroup? CreateHudGroup()
    {
        foreach (var canvas in UnityEngine.Object.FindObjectsOfType<Canvas>())
        {
            var parent = canvas.transform.parent;
            if (canvas.name != "ScreenSpaceCanvas" || parent == null || parent.name != "PlayerUI")
            {
                continue;
            }

            var cursor = canvas.transform.Find("SoftwareCursor");
            if (cursor == null)
            {
                RLog.Warning(LogPrefix + "SoftwareCursor not found under the HUD canvas.");
                return null;
            }

            cursor.gameObject.AddComponent<Canvas>();
            cursor.gameObject.AddComponent<CanvasGroup>().ignoreParentGroups = true;
            return canvas.gameObject.AddComponent<CanvasGroup>();
        }

        return null;
    }
}
