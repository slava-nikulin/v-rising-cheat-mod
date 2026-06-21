using System;
using System.Diagnostics;
using HarmonyLib;
using ProjectM;
using SlavaTweaks.Services;
using Unity.Collections;
using Unity.Entities;

namespace SlavaTweaks.Patches;

[HarmonyPatch(typeof(ServerBootstrapSystem), nameof(ServerBootstrapSystem.OnUpdate))]
public static class BloodQualityServerTickPatch
{
    private static long _nextScanTimestamp;
    private static bool _wasEnabled;

    public static void Postfix(ServerBootstrapSystem __instance)
    {
        try
        {
            if (!BloodQualityService.Enabled)
            {
                _wasEnabled = false;
                return;
            }

            long now = Stopwatch.GetTimestamp();

            if (!_wasEnabled)
            {
                _wasEnabled = true;
                _nextScanTimestamp = 0;
            }

            if (now < _nextScanTimestamp)
            {
                return;
            }

            _nextScanTimestamp = now + (long)(BloodQualityService.ScanIntervalSeconds * Stopwatch.Frequency);
            ForceBloodQuality(__instance.EntityManager);
        }
        catch (Exception ex)
        {
            Plugin.Logger?.LogError($"[BloodQuality] Server tick scan failed: {ex}");
        }
    }

    private static void ForceBloodQuality(EntityManager entityManager)
    {
        EntityQuery query = entityManager.CreateEntityQuery(ComponentType.ReadWrite<BloodConsumeSource>());

        try
        {
            NativeArray<Entity> entities = query.ToEntityArray(Allocator.Temp);

            try
            {
                for (int i = 0; i < entities.Length; i++)
                {
                    Entity entity = entities[i];
                    BloodConsumeSource source = entityManager.GetComponentData<BloodConsumeSource>(entity);

                    if (source.CanBeConsumed && source.BloodQuality != 100f)
                    {
                        source.BloodQuality = 100f;
                        entityManager.SetComponentData(entity, source);
                    }
                }
            }
            finally
            {
                entities.Dispose();
            }
        }
        finally
        {
            query.Dispose();
        }
    }
}
