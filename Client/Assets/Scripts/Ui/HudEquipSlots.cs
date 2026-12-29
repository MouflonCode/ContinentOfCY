using ContinentOfCY.Shared.Equipment;
using ContinentOfCY.Shared.Inventory;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class HudEquipSlots
{
    private readonly VisualElement[] _slots = new VisualElement[EquipmentSlot.Count];
    private EquipmentWear _wear;
    private InventoryBag _bag;

    public HudEquipSlots(VisualElement root)
    {
        _slots[EquipmentSlot.Head] = root.Q("equip-head");
        _slots[EquipmentSlot.Armor] = root.Q("equip-armor");
        _slots[EquipmentSlot.Gloves] = root.Q("equip-gloves");
        _slots[EquipmentSlot.Boots] = root.Q("equip-boots");
        _slots[EquipmentSlot.MainHand] = root.Q("equip-mainhand");
        _slots[EquipmentSlot.OffHand] = root.Q("equip-offhand");
    }

    public EquipmentWear Wear => _wear;
    public InventoryBag Bag => _bag;

    public void Bind(InventoryBag bag, EquipmentWear wear)
    {
        _bag = bag;
        _wear = wear;
        Paint();
    }

    public void Paint()
    {
        ClearMarks();
        for (byte slot = 0; slot < EquipmentSlot.Count; slot++)
        {
            HudEquipPaint.Slot(_slots[slot], _wear, slot);
        }
    }

    public bool TrySlot(Vector2 panel, out byte slot)
    {
        for (byte i = 0; i < EquipmentSlot.Count; i++)
        {
            if (Contains(_slots[i], panel))
            {
                slot = i;
                return true;
            }
        }

        slot = 0;
        return false;
    }

    public bool TryWorn(Vector2 panel, out byte slot, out BagItem item)
    {
        item = null;
        if (!TrySlot(panel, out slot) || _wear == null)
        {
            return false;
        }

        item = _wear.Get(slot);
        return item != null;
    }

    public VisualElement View(byte slot)
    {
        return EquipmentSlot.IsKnown(slot) ? _slots[slot] : null;
    }

    public void Preview(byte slot, bool fits)
    {
        ClearMarks();
        HudEquipPaint.Mark(View(slot), fits);
    }

    public void ClearMarks()
    {
        for (byte slot = 0; slot < EquipmentSlot.Count; slot++)
        {
            HudEquipPaint.Mark(_slots[slot], null);
        }
    }

    public static string SlotName(byte slot)
    {
        if (slot == EquipmentSlot.Head)
        {
            return "Helm";
        }

        if (slot == EquipmentSlot.Armor)
        {
            return "Armor";
        }

        if (slot == EquipmentSlot.Gloves)
        {
            return "Gloves";
        }

        if (slot == EquipmentSlot.Boots)
        {
            return "Boots";
        }

        return slot == EquipmentSlot.MainHand ? "Weapon" : "Shield";
    }

    private static bool Contains(VisualElement slot, Vector2 panel)
    {
        return slot != null && slot.worldBound.Contains(panel);
    }
}
