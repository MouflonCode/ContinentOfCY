using ContinentOfCY.Shared.Equipment;
using ContinentOfCY.Shared.Inventory;
using UnityEngine;

public static class ItemVisualDefaults
{
    public static ItemVisualEntry[] Create()
    {
        var placeholders = new[]
        {
            Sword(),
            Bow(),
            Helmet(),
            Armor(),
            Gloves(),
            Boots(),
            Shield()
        };
        var entries = new System.Collections.Generic.List<ItemVisualEntry>(placeholders);
        ItemVisualFromItems.Merge(entries);
        return entries.ToArray();
    }

    private static ItemVisualEntry Sword()
    {
        return Make(ItemKey.PlaceholderSword, EquipmentSlot.MainHand, new Vector3(0.12f, 0.12f, 0.9f), new Color(0.75f, 0.75f, 0.8f));
    }

    private static ItemVisualEntry Bow()
    {
        var entry = Make(ItemKey.PlaceholderBow, EquipmentSlot.MainHand, new Vector3(0.08f, 0.7f, 0.08f), new Color(0.45f, 0.28f, 0.12f));
        entry.TwoHanded = true;
        entry.LocalPosition = new Vector3(0.4f, 0.15f, 0.15f);
        return entry;
    }

    private static ItemVisualEntry Helmet()
    {
        var entry = Make(ItemKey.PlaceholderHelmet, EquipmentSlot.Head, new Vector3(0.62f, 0.28f, 0.62f), new Color(0.55f, 0.55f, 0.6f));
        entry.Mask = VisualMaskFlags.HideHair;
        entry.Shape = PrimitiveType.Sphere;
        entry.LocalPosition = new Vector3(0f, 0.89f, 0f);
        return entry;
    }

    private static ItemVisualEntry Armor()
    {
        var entry = Make(ItemKey.PlaceholderArmor, EquipmentSlot.Armor, new Vector3(0.72f, 0.7f, 0.42f), new Color(0.42f, 0.38f, 0.34f));
        entry.LocalPosition = new Vector3(0f, 0.15f, 0f);
        return entry;
    }

    private static ItemVisualEntry Gloves()
    {
        var entry = Make(ItemKey.PlaceholderGloves, EquipmentSlot.Gloves, new Vector3(0.18f, 0.18f, 0.18f), new Color(0.5f, 0.42f, 0.32f));
        entry.LocalPosition = new Vector3(0.42f, 0.05f, 0.1f);
        return entry;
    }

    private static ItemVisualEntry Boots()
    {
        var entry = Make(ItemKey.PlaceholderBoots, EquipmentSlot.Boots, new Vector3(0.22f, 0.16f, 0.32f), new Color(0.28f, 0.2f, 0.14f));
        entry.LocalPosition = new Vector3(0.16f, -0.85f, 0.08f);
        return entry;
    }

    private static ItemVisualEntry Shield()
    {
        var entry = Make(ItemKey.PlaceholderShield, EquipmentSlot.OffHand, new Vector3(0.08f, 0.55f, 0.4f), new Color(0.55f, 0.42f, 0.22f));
        entry.LocalPosition = new Vector3(-0.45f, 0.15f, 0.15f);
        return entry;
    }

    private static ItemVisualEntry Make(string itemKey, byte slot, Vector3 scale, Color color)
    {
        return new ItemVisualEntry
        {
            ItemKey = itemKey,
            Slot = slot,
            Scale = scale,
            LocalPosition = new Vector3(0.45f, 0.2f, 0.2f),
            Color = color
        };
    }
}
