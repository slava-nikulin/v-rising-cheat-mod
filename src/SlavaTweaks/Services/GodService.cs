using System.Collections.Generic;
using Unity.Entities;

namespace SlavaTweaks.Services;

public static class GodService
{
    private static readonly HashSet<EntityKey> Enabled = new();

    public static bool IsEnabled(Entity entity)
    {
        return Enabled.Contains(EntityKey.From(entity));
    }

    public static bool Set(Entity entity, bool enabled)
    {
        EntityKey key = EntityKey.From(entity);

        if (enabled)
        {
            Enabled.Add(key);
            return true;
        }

        Enabled.Remove(key);
        return false;
    }

    public static bool Toggle(Entity entity)
    {
        EntityKey key = EntityKey.From(entity);

        if (Enabled.Contains(key))
        {
            Enabled.Remove(key);
            return false;
        }

        Enabled.Add(key);
        return true;
    }

    private readonly record struct EntityKey(int Index, int Version)
    {
        public static EntityKey From(Entity entity)
        {
            return new EntityKey(entity.Index, entity.Version);
        }
    }
}