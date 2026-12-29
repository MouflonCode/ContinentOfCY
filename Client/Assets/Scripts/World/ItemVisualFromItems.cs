using System.Collections.Generic;
using ContinentOfCY.Shared.Equipment;
using ContinentOfCY.Shared.Inventory;
using UnityEngine;

public static class ItemVisualFromItems
{
    public static void Merge(List<ItemVisualEntry> entries)
    {
        MergeKnown(entries);
        AddMissing(entries);
    }

    private static void MergeKnown(List<ItemVisualEntry> entries)
    {
        for (var i = 0; i < entries.Count; i++)
        {
            ApplyDef(entries[i]);
        }
    }

    private static void AddMissing(List<ItemVisualEntry> entries)
    {
        TryAdd(entries, ItemKey.LongAxe);
        TryAdd(entries, ItemKey.Quiver);
        TryAdd(entries, ItemKey.WoodenShield);
        TryAdd(entries, ItemKey.TraineeBow);
        TryAdd(entries, ItemKey.FistClaw);
        TryAdd(entries, ItemKey.GreatHammer);
        TryAdd(entries, ItemKey.GreatScythe);
        TryAdd(entries, ItemKey.TraineeSpellbook);
        TryAdd(entries, ItemKey.IronShield);
        TryAdd(entries, ItemKey.IronSword);
        TryAdd(entries, ItemKey.HolyCrossStaff);
        TryAdd(entries, ItemKey.TraineeWand);
        TryAdd(entries, ItemKey.SilverSword);
        TryAddLoose(entries, ItemKey.BasicArrow);
        TryAddLoose(entries, ItemKey.HpPotion);
    }

    private static void TryAddLoose(List<ItemVisualEntry> entries, string itemKey)
    {
        if (Has(entries, itemKey) || !ItemCatalog.TryGet(itemKey, out var def))
        {
            return;
        }

        entries.Add(FromDef(def));
    }

    private static void TryAdd(List<ItemVisualEntry> entries, string itemKey)
    {
        if (!CanAdd(entries, itemKey, out var def))
        {
            return;
        }

        entries.Add(FromDef(def));
    }

    private static bool CanAdd(List<ItemVisualEntry> entries, string itemKey, out ItemDef def)
    {
        def = null!;
        if (Has(entries, itemKey))
        {
            return false;
        }

        if (!ItemCatalog.TryGet(itemKey, out def))
        {
            return false;
        }

        return def.EquipSlot != ItemEquip.None;
    }

    private static bool Has(List<ItemVisualEntry> entries, string itemKey)
    {
        for (var i = 0; i < entries.Count; i++)
        {
            if (entries[i] != null && entries[i].ItemKey == itemKey)
            {
                return true;
            }
        }

        return false;
    }

    private static void ApplyDef(ItemVisualEntry entry)
    {
        if (entry == null || !ItemCatalog.TryGet(entry.ItemKey, out var def))
        {
            return;
        }

        entry.Slot = def.EquipSlot == ItemEquip.None ? entry.Slot : def.EquipSlot;
        entry.TwoHanded = def.TwoHanded;
    }

    private static ItemVisualEntry FromDef(ItemDef def)
    {
        return new ItemVisualEntry
        {
            ItemKey = def.Key,
            Slot = def.EquipSlot,
            TwoHanded = def.TwoHanded,
            Scale = Vector3.one,
            LocalPosition = HoldPoint(def.EquipSlot)
        };
    }

    private static Vector3 HoldPoint(byte slot)
    {
        if (slot == EquipmentSlot.OffHand)
        {
            return new Vector3(-0.2f, 0.05f, 0.08f);
        }

        return new Vector3(0.2f, 0.05f, 0.08f);
    }
}
