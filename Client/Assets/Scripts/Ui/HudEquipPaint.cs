using ContinentOfCY.Shared.Inventory;
using UnityEngine.UIElements;

public static class HudEquipPaint
{
    public static void Slot(VisualElement slot, EquipmentWear wear, byte equipmentSlot)
    {
        if (slot == null)
        {
            return;
        }

        slot.Clear();
        var item = wear != null ? wear.Get(equipmentSlot) : null;
        var filled = item != null && ItemCatalog.TryGet(item.Key, out var def);
        slot.EnableInClassList("filled", filled);
        slot.tooltip = filled ? Tip(item) : "Empty " + HudEquipSlots.SlotName(equipmentSlot);
        if (filled)
        {
            slot.Add(Icon(item));
        }
    }

    public static void Mark(VisualElement slot, bool? fits)
    {
        if (slot == null)
        {
            return;
        }

        slot.EnableInClassList("equip-slot-ok", fits == true);
        slot.EnableInClassList("equip-slot-bad", fits == false);
    }

    private static VisualElement Icon(BagItem item)
    {
        ItemCatalog.TryGet(item.Key, out var def);
        if (ItemPrefabLookup.TryGet(item.Key, out _))
        {
            return InventoryModelBind.Make(item.InstanceId, "equip-slot-item");
        }

        var icon = new VisualElement();
        icon.AddToClassList("equip-slot-item");
        icon.pickingMode = PickingMode.Ignore;
        icon.userData = item.InstanceId;
        var texture = HudBagIcons.TextureFor(def);
        if (texture != null)
        {
            icon.style.backgroundImage = texture;
        }

        return icon;
    }

    private static string Tip(BagItem item)
    {
        return ItemCatalog.TryGet(item.Key, out var def) ? def.Name : item.Key;
    }
}
