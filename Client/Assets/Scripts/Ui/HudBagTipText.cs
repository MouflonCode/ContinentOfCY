using ContinentOfCY.Shared.Inventory;

public static class HudBagTipText
{
    public static string Detail(BagItem item, ItemDef def)
    {
        var text = KindName(def.Kind) + "  ·  " + Size(item, def);
        text += Level(item, def);
        text += Stats(item, def);
        text += HudBagTipOptions.Lines(item);
        return text;
    }

    public static string KindName(byte kind)
    {
        if (kind == ItemKind.Weapon) return "Weapon";
        if (kind == ItemKind.Armor) return "Armor";
        if (kind == ItemKind.Shield) return "Shield";
        if (kind == ItemKind.Potion) return "Potion";
        if (kind == ItemKind.Jewel) return "Jewel";
        if (kind == ItemKind.Quiver) return "Quiver";
        return "Arrows";
    }

    private static string Size(BagItem item, ItemDef def)
    {
        return def.Stackable ? item.Count.ToString() : def.Width + " x " + def.Height;
    }

    private static string Level(BagItem item, ItemDef def)
    {
        return ItemKind.IsGear(def.Kind) ? "\n+" + ItemLevel.Clamp(item.ItemLevel) : string.Empty;
    }

    private static string Stats(BagItem item, ItemDef def)
    {
        if (def.Kind == ItemKind.Weapon)
        {
            return Weapon(item, def);
        }

        return Defense(item, def);
    }

    private static string Weapon(BagItem item, ItemDef def)
    {
        if (WeaponType.UsesMagic(def.WeaponType))
        {
            return "\nSpell Damage " + ItemScaledStats.SpellDamage(def, item.ItemLevel);
        }

        return "\nAttack " + ItemScaledStats.AttackMin(def, item.ItemLevel)
            + "-" + ItemScaledStats.AttackMax(def, item.ItemLevel);
    }

    private static string Defense(BagItem item, ItemDef def)
    {
        if (def.Defense <= 0)
        {
            return string.Empty;
        }

        return "\nDefense " + ItemScaledStats.Defense(def, item.ItemLevel);
    }
}
