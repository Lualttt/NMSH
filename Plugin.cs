using BepInEx;
using BepInEx.IL2CPP;
using UnityEngine;
using HarmonyLib;
using MilkShake;

namespace NMSH
{
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class Plugin : BasePlugin
    {
        public override void Load()
        {
            Harmony.CreateAndPatchAll(typeof(Plugin));

            Log.LogInfo($"Plugin {PluginInfo.PLUGIN_GUID} is loaded!");
        }

        [HarmonyPatch(typeof(CameraShaker), nameof(CameraShaker.ShakeWithPresetAndRatio))]
        [HarmonyPrefix]
        public static bool NoMoreShaking(ShakePreset param_1, float param_2)
        {
          if (param_1 != CameraShaker.Instance.gunPreset)
              return false;

          return true;
        }
    }

}
