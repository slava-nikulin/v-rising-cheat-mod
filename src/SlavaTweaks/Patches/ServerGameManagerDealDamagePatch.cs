using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using ProjectM.Scripting;
using SlavaTweaks.Services;
using Unity.Entities;

namespace SlavaTweaks.Patches;

[HarmonyPatch]
public static class ServerGameManagerDealDamagePatch
{
    private static int _callCount;
    private static int _blockCount;

    public static IEnumerable<MethodBase> TargetMethods()
    {
        MethodBase[] methods = AccessTools
            .GetDeclaredMethods(typeof(ServerGameManager))
            .Where(method => method.Name == nameof(ServerGameManager.DealDamage))
            .Cast<MethodBase>()
            .ToArray();

        Plugin.Logger?.LogInfo($"[DamagePatch] Found ServerGameManager.DealDamage overloads: {methods.Length}");

        foreach (MethodBase method in methods)
        {
            Plugin.Logger?.LogInfo($"[DamagePatch] Target: {method}");
        }

        return methods;
    }

    public static bool Prefix(MethodBase __originalMethod, object[] __args)
    {
        _callCount++;

        Entity target = TryReadTarget(__args);
        bool god = GodService.IsEnabled(target);

        if (_callCount <= 30 || god)
        {
            Plugin.Logger?.LogInfo(
                $"[DamagePatch] Call #{_callCount}; method={__originalMethod.Name}; " +
                $"args={__args?.Length ?? 0}; target={FormatEntity(target)}; god={god}"
            );
        }

        if (!god)
        {
            return true;
        }

        _blockCount++;

        Plugin.Logger?.LogWarning(
            $"[DamagePatch] BLOCKED damage #{_blockCount} to {FormatEntity(target)} via {__originalMethod}"
        );

        return false;
    }

    private static Entity TryReadTarget(object[] args)
    {
        // For ServerGameManager.DealDamage(...), args are:
        // args[0] = self
        // args[1] = target
        if (args == null || args.Length < 2)
        {
            return Entity.Null;
        }

        if (args[1] is Entity target)
        {
            return target;
        }

        Plugin.Logger?.LogWarning($"[DamagePatch] args[1] is not Entity. Actual type: {args[1]?.GetType().FullName ?? "null"}");
        return Entity.Null;
    }

    private static string FormatEntity(Entity entity)
    {
        return $"{entity.Index}:{entity.Version}";
    }
}