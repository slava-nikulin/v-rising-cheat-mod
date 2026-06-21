using System;
using System.Collections.Generic;
using HarmonyLib;
using ProjectM;
using ProjectM.Network;
using SlavaTweaks.Services;
using Unity.Entities;

namespace SlavaTweaks.Patches;

[HarmonyPatch(typeof(InventoryUtilitiesServer), nameof(InventoryUtilitiesServer.SplitItemStacks))]
public static class SplitInventoryUtilitiesPatch
{
    private static int _calls;
    private static int _clones;

    public static void Prefix(
        EntityManager entityManager,
        Entity inventoryOwner,
        int slotIndex,
        ref SplitSnapshot __state)
    {
        if (!SplitCloneService.Enabled)
        {
            return;
        }

        _calls++;

        InventorySnapshot[] inventories = CaptureInventories(entityManager, inventoryOwner);
        SourceSlot source = FindSourceSlot(inventories, slotIndex);

        __state = new SplitSnapshot
        {
            InventoryOwner = inventoryOwner,
            SlotIndex = slotIndex,
            Inventories = inventories,
            Source = source
        };

        if (source == null)
        {
            Plugin.Logger?.LogWarning(
                $"[SplitClone] PREFIX #{_calls}: source slot not found. " +
                $"owner={FormatEntity(inventoryOwner)}, slotIndex={slotIndex}, inventories={inventories.Length}"
            );
            return;
        }

        // Plugin.Logger?.LogInfo(
        //     $"[SplitClone] PREFIX #{_calls}: owner={FormatEntity(inventoryOwner)}, " +
        //     $"inventory={FormatEntity(source.InventoryEntity)}, slot={source.SlotIndex}, " +
        //     $"itemType={source.Item.ItemType}, amount={source.Item.Amount}"
        // );
    }

    public static void Postfix(
        bool __result,
        EntityManager entityManager,
        Entity inventoryOwner,
        int slotIndex,
        SplitSnapshot __state)
    {
        if (!SplitCloneService.Enabled)
        {
            return;
        }

        if (!__result)
        {
            // Plugin.Logger?.LogInfo(
            //     $"[SplitClone] POSTFIX: original SplitItemStacks returned false. " +
            //     $"owner={FormatEntity(inventoryOwner)}, slotIndex={slotIndex}"
            // );
            return;
        }

        if (__state?.Source == null)
        {
            Plugin.Logger?.LogWarning("[SplitClone] POSTFIX: no source snapshot.");
            return;
        }

        SourceSlot source = __state.Source;
        int originalAmount = source.Item.Amount;

        if (!TryRestoreSourceAmount(entityManager, source, originalAmount))
        {
            Plugin.Logger?.LogWarning(
                $"[SplitClone] Failed to restore source amount. " +
                $"inventory={FormatEntity(source.InventoryEntity)}, slot={source.SlotIndex}"
            );
            return;
        }

        bool cloneAdjusted = TrySetNewStackAmount(entityManager, __state, originalAmount);

        _clones++;

        // Plugin.Logger?.LogInfo(
        //     $"[SplitClone] CLONE #{_clones}: source restored to {originalAmount}; " +
        //     $"newStackAdjusted={cloneAdjusted}; owner={FormatEntity(inventoryOwner)}, slotIndex={slotIndex}"
        // );
    }

    private static InventorySnapshot[] CaptureInventories(EntityManager entityManager, Entity owner)
    {
        List<InventorySnapshot> result = new();
        HashSet<string> seen = new();

        TryAddInventorySnapshot(entityManager, owner, result, seen);

        if (SafeExists(entityManager, owner) && entityManager.HasBuffer<InventoryInstanceElement>(owner))
        {
            DynamicBuffer<InventoryInstanceElement> instances = entityManager.GetBuffer<InventoryInstanceElement>(owner);

            for (int i = 0; i < instances.Length; i++)
            {
                Entity externalInventory = instances[i].ExternalInventoryEntity.GetEntityOnServer();
                TryAddInventorySnapshot(entityManager, externalInventory, result, seen);
            }
        }

        return result.ToArray();
    }

    private static void TryAddInventorySnapshot(
        EntityManager entityManager,
        Entity inventoryEntity,
        List<InventorySnapshot> result,
        HashSet<string> seen)
    {
        if (!SafeExists(entityManager, inventoryEntity))
        {
            return;
        }

        if (!entityManager.HasBuffer<InventoryBuffer>(inventoryEntity))
        {
            return;
        }

        string key = FormatEntity(inventoryEntity);
        if (!seen.Add(key))
        {
            return;
        }

        DynamicBuffer<InventoryBuffer> buffer = entityManager.GetBuffer<InventoryBuffer>(inventoryEntity);
        InventoryBuffer[] items = new InventoryBuffer[buffer.Length];

        for (int i = 0; i < buffer.Length; i++)
        {
            items[i] = buffer[i];
        }

        result.Add(new InventorySnapshot
        {
            InventoryEntity = inventoryEntity,
            Items = items
        });
    }

    private static SourceSlot FindSourceSlot(InventorySnapshot[] inventories, int slotIndex)
    {
        foreach (InventorySnapshot inventory in inventories)
        {
            if (slotIndex < 0 || slotIndex >= inventory.Items.Length)
            {
                continue;
            }

            InventoryBuffer item = inventory.Items[slotIndex];

            if (IsEmpty(item))
            {
                continue;
            }

            if (item.Amount <= 1)
            {
                continue;
            }

            return new SourceSlot
            {
                InventoryEntity = inventory.InventoryEntity,
                SlotIndex = slotIndex,
                Item = item
            };
        }

        return null;
    }

    private static bool TryRestoreSourceAmount(EntityManager entityManager, SourceSlot source, int originalAmount)
    {
        if (!SafeExists(entityManager, source.InventoryEntity))
        {
            return false;
        }

        if (!entityManager.HasBuffer<InventoryBuffer>(source.InventoryEntity))
        {
            return false;
        }

        DynamicBuffer<InventoryBuffer> buffer = entityManager.GetBuffer<InventoryBuffer>(source.InventoryEntity);

        if (source.SlotIndex < 0 || source.SlotIndex >= buffer.Length)
        {
            return false;
        }

        InventoryBuffer current = buffer[source.SlotIndex];

        if (IsEmpty(current))
        {
            return false;
        }

        if (!SameItemType(current, source.Item))
        {
            Plugin.Logger?.LogWarning(
                $"[SplitClone] Source slot item type changed. " +
                $"before={source.Item.ItemType}, after={current.ItemType}"
            );
            return false;
        }

        current.Amount = originalAmount;
        buffer[source.SlotIndex] = current;

        return true;
    }

    private static bool TrySetNewStackAmount(EntityManager entityManager, SplitSnapshot snapshot, int originalAmount)
    {
        SourceSlot source = snapshot.Source;

        foreach (InventorySnapshot beforeInventory in snapshot.Inventories)
        {
            if (!SafeExists(entityManager, beforeInventory.InventoryEntity))
            {
                continue;
            }

            if (!entityManager.HasBuffer<InventoryBuffer>(beforeInventory.InventoryEntity))
            {
                continue;
            }

            DynamicBuffer<InventoryBuffer> afterBuffer = entityManager.GetBuffer<InventoryBuffer>(beforeInventory.InventoryEntity);
            int limit = Math.Min(beforeInventory.Items.Length, afterBuffer.Length);

            for (int i = 0; i < limit; i++)
            {
                bool isSourceSlot =
                    beforeInventory.InventoryEntity.Equals(source.InventoryEntity) &&
                    i == source.SlotIndex;

                if (isSourceSlot)
                {
                    continue;
                }

                InventoryBuffer before = beforeInventory.Items[i];
                InventoryBuffer after = afterBuffer[i];

                if (!IsEmpty(before))
                {
                    continue;
                }

                if (IsEmpty(after))
                {
                    continue;
                }

                if (!SameItemType(after, source.Item))
                {
                    continue;
                }

                after.Amount = originalAmount;
                afterBuffer[i] = after;

                // Plugin.Logger?.LogInfo(
                //     $"[SplitClone] New stack adjusted: inventory={FormatEntity(beforeInventory.InventoryEntity)}, " +
                //     $"slot={i}, amount={originalAmount}, itemType={after.ItemType}"
                // );

                return true;
            }
        }

        Plugin.Logger?.LogWarning(
            $"[SplitClone] New stack was not found. Source was restored, but cloned stack amount was not adjusted. " +
            $"itemType={source.Item.ItemType}, originalAmount={originalAmount}"
        );

        return false;
    }

    private static bool IsEmpty(InventoryBuffer item)
    {
        return item.Amount <= 0;
    }

    private static bool SameItemType(InventoryBuffer a, InventoryBuffer b)
    {
        return EqualityComparer<Stunlock.Core.PrefabGUID>.Default.Equals(a.ItemType, b.ItemType);
    }

    private static bool SafeExists(EntityManager entityManager, Entity entity)
    {
        try
        {
            return entity != Entity.Null && entityManager.Exists(entity);
        }
        catch
        {
            return false;
        }
    }

    private static string FormatEntity(Entity entity)
    {
        return $"{entity.Index}:{entity.Version}";
    }

    public sealed class SplitSnapshot
    {
        public Entity InventoryOwner;
        public int SlotIndex;
        public InventorySnapshot[] Inventories;
        public SourceSlot Source;
    }

    public sealed class InventorySnapshot
    {
        public Entity InventoryEntity;
        public InventoryBuffer[] Items;
    }

    public sealed class SourceSlot
    {
        public Entity InventoryEntity;
        public int SlotIndex;
        public InventoryBuffer Item;
    }
}