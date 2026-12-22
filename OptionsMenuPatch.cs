using System;
using HarmonyLib;
using MelonLoader;
using UnityEngine;

namespace InvertedMouse
{
    [HarmonyPatch("UI.Common.Options.DevToolSettings", "OnEnable")]
    static class OptionsMenuPatch
    {
        static void Postfix(MonoBehaviour __instance)
        {
            try
            {
                InvertMouseUI.Build(__instance);
            }
            catch (Exception e)
            {
                MelonLogger.Error(e.ToString());
            }
        }
    }
}