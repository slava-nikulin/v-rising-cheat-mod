using System;
using HarmonyLib;
using ProjectM;
using SlavaTweaks.Services;

namespace SlavaTweaks.Patches;

[HarmonyPatch(typeof(ServerBootstrapSystem), nameof(ServerBootstrapSystem.OnUpdate))]
internal static class MovementSpeedServerTickPatch
{
    [HarmonyPostfix]
    private static void Postfix(ServerBootstrapSystem __instance)
    {
        try
        {
            MovementSpeedService.Tick(__instance);
        }
        catch (Exception ex)
        {
            Plugin.Logger?.LogError($"[MovementSpeed] Tick failed: {ex}");
        }
    }
}
