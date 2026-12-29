using ContinentOfCY.Shared.Inventory;

public static class HudBagTipText
{
    public static string Detail(BagItem item, ItemDef def)
    {
        if (def.Stackable)
        {
            return KindName(def.Kind) + "  ·  " + item.Count;
        }

        return KindName(def.Kind) + "  ·  " + def.Width + " x " + def.Height;
    }

    public static string KindName(byte kind)
    {
        if (kind == ItemKind.Weapon)
        {
            return "Weapon";
        }

        if (kind == ItemKind.Armor)
        {
            return "Armor";
        }

        if (kind == ItemKind.Shield)
        {
            return "Shield";
        }

        if (kind == ItemKind.Potion)
        {
            return "Potion";
        }

        if (kind == ItemKind.Jewel)
        {
            return "Jewel";
        }

        return "Arrows";
    }
}
