using System;
using System.Collections.Generic;
using ProjectM;
using Unity.Entities;

namespace SlavaTweaks.Services;

public static class MovementSpeedService
{
    private const float SpeedTolerance = 0.001f;

    private static readonly object StateLock = new();
    private static readonly Dictionary<Entity, SpeedState> Active = new();

    public static SpeedResult SetSpeed(Entity character, float multiplier)
    {
        if (multiplier <= 0f || multiplier > 10f)
        {
            return SpeedResult.Failed("Multiplier must be > 0 and <= 10.");
        }

        try
        {
            if (!TryGetServerEntityManager(out EntityManager entityManager))
            {
                return SpeedResult.Failed("Server ECS world is not available.");
            }

            if (multiplier == 1f)
            {
                return Disable(character, entityManager);
            }

            if (!entityManager.Exists(character))
            {
                return SpeedResult.Failed("Character entity does not exist.");
            }

            if (!entityManager.HasComponent<Movement>(character))
            {
                return SpeedResult.Failed("Movement component not found.");
            }

            Movement movement = entityManager.GetComponentData<Movement>(character);
            SpeedState existing;
            bool isUpdate;

            lock (StateLock)
            {
                isUpdate = Active.TryGetValue(character, out existing);
            }

            float originalSpeed = isUpdate ? existing.OriginalSpeed : movement.Speed._Value;
            float targetSpeed = originalSpeed * multiplier;

            // This is an absolute speed override. While active, game speed buffs and
            // debuffs may be replaced by the configured target value.
            movement.Speed._Value = targetSpeed;
            entityManager.SetComponentData(character, movement);

            lock (StateLock)
            {
                Active[character] = new SpeedState
                {
                    OriginalSpeed = originalSpeed,
                    Multiplier = multiplier,
                    TargetSpeed = targetSpeed
                };
            }

            return SpeedResult.Ok(
                isUpdate
                    ? $"Speed override updated: x{FormatMultiplier(multiplier)}"
                    : $"Speed override enabled: x{FormatMultiplier(multiplier)}"
            );
        }
        catch (Exception ex)
        {
            Plugin.Logger?.LogError($"[MovementSpeed] SetSpeed failed: {ex}");
            return SpeedResult.Failed("Failed to change movement speed. Check the server log.");
        }
    }

    public static void Tick(ServerBootstrapSystem serverBootstrapSystem)
    {
        KeyValuePair<Entity, SpeedState>[] snapshot;

        lock (StateLock)
        {
            if (Active.Count == 0)
            {
                return;
            }

            snapshot = new KeyValuePair<Entity, SpeedState>[Active.Count];
            int index = 0;

            foreach (KeyValuePair<Entity, SpeedState> entry in Active)
            {
                snapshot[index++] = entry;
            }
        }

        EntityManager entityManager = serverBootstrapSystem.EntityManager;

        foreach (KeyValuePair<Entity, SpeedState> entry in snapshot)
        {
            Entity character = entry.Key;
            SpeedState state = entry.Value;

            if (!entityManager.Exists(character) || !entityManager.HasComponent<Movement>(character))
            {
                RemoveIfCurrent(character, state);
                continue;
            }

            Movement movement = entityManager.GetComponentData<Movement>(character);

            if (MathF.Abs(movement.Speed._Value - state.TargetSpeed) <= SpeedTolerance)
            {
                continue;
            }

            movement.Speed._Value = state.TargetSpeed;
            entityManager.SetComponentData(character, movement);
        }
    }

    private static SpeedResult Disable(Entity character, EntityManager entityManager)
    {
        SpeedState state;

        lock (StateLock)
        {
            if (!Active.TryGetValue(character, out state))
            {
                return SpeedResult.Ok("Speed override is already disabled.");
            }
        }

        if (entityManager.Exists(character) && entityManager.HasComponent<Movement>(character))
        {
            Movement movement = entityManager.GetComponentData<Movement>(character);
            movement.Speed._Value = state.OriginalSpeed;
            entityManager.SetComponentData(character, movement);
        }

        lock (StateLock)
        {
            Active.Remove(character);
        }

        return SpeedResult.Ok("Speed override disabled.");
    }

    private static void RemoveIfCurrent(Entity character, SpeedState snapshot)
    {
        lock (StateLock)
        {
            if (Active.TryGetValue(character, out SpeedState current) && SameOverride(current, snapshot))
            {
                Active.Remove(character);
            }
        }
    }

    private static bool SameOverride(SpeedState a, SpeedState b)
    {
        return a.OriginalSpeed == b.OriginalSpeed &&
               a.Multiplier == b.Multiplier &&
               a.TargetSpeed == b.TargetSpeed;
    }

    private static bool TryGetServerEntityManager(out EntityManager entityManager)
    {
        foreach (World world in World.s_AllWorlds)
        {
            if (world.Name == "Server")
            {
                entityManager = world.EntityManager;
                return true;
            }
        }

        entityManager = default;
        return false;
    }

    private static string FormatMultiplier(float multiplier)
    {
        return multiplier.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
    }

    private struct SpeedState
    {
        public float OriginalSpeed;
        public float Multiplier;
        public float TargetSpeed;
    }
}

public sealed class SpeedResult
{
    public bool Success { get; }
    public string Message { get; }

    private SpeedResult(bool success, string message)
    {
        Success = success;
        Message = message;
    }

    public static SpeedResult Ok(string message)
    {
        return new SpeedResult(true, message);
    }

    public static SpeedResult Failed(string message)
    {
        return new SpeedResult(false, message);
    }
}
