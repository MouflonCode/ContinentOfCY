using ContinentOfCY.Shared.Equipment;
using UnityEngine.UIElements;

public sealed class HudEquipSlots
{
    private readonly VisualElement _head;
    private readonly VisualElement _armor;
    private readonly VisualElement _gloves;
    private readonly VisualElement _boots;
    private readonly VisualElement _mainHand;
    private readonly VisualElement _offHand;

    public HudEquipSlots(VisualElement root)
    {
        _head = root.Q("equip-head");
        _armor = root.Q("equip-armor");
        _gloves = root.Q("equip-gloves");
        _boots = root.Q("equip-boots");
        _mainHand = root.Q("equip-mainhand");
        _offHand = root.Q("equip-offhand");
    }

    public void Bind(EquipmentLoadout loadout)
    {
        Paint(_head, loadout, EquipmentSlot.Head);
        Paint(_armor, loadout, EquipmentSlot.Armor);
        Paint(_gloves, loadout, EquipmentSlot.Gloves);
        Paint(_boots, loadout, EquipmentSlot.Boots);
        Paint(_mainHand, loadout, EquipmentSlot.MainHand);
        Paint(_offHand, loadout, EquipmentSlot.OffHand);
    }

    private static void Paint(VisualElement slot, EquipmentLoadout loadout, byte equipmentSlot)
    {
        if (slot == null)
        {
            return;
        }

        var filled = loadout != null && loadout.Get(equipmentSlot) != VisualItemId.None;
        slot.EnableInClassList("filled", filled);
        slot.tooltip = Tooltip(equipmentSlot, filled);
    }

    private static string Tooltip(byte slot, bool filled)
    {
        var name = SlotName(slot);
        return filled ? name : "Empty " + name;
    }

    private static string SlotName(byte slot)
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

        if (slot == EquipmentSlot.MainHand)
        {
            return "Weapon";
        }

        return "Shield";
    }
}
