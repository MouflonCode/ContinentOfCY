using System.Collections.Generic;
using ContinentOfCY.Shared.Inventory;
using UnityEngine;

public static class HudBagIcons
{
    private static readonly Dictionary<string, Texture2D> Cache = new Dictionary<string, Texture2D>();

    public static Texture2D TextureFor(ItemDef item)
    {
        var path = PathFor(item);
        if (Cache.TryGetValue(path, out var cached))
        {
            return cached;
        }

        var texture = Resources.Load<Texture2D>(path);
        Cache[path] = texture;
        return texture;
    }

    public static string PathFor(ItemDef item)
    {
        if (item.Kind == ItemKind.Potion)
        {
            return Potion(item.Id);
        }

        if (item.Kind == ItemKind.Jewel)
        {
            return "Ui/Art/Icons/Stats/stat_gem";
        }

        if (item.Kind == ItemKind.Arrow)
        {
            return "Ui/Art/Icons/Skills/skill_multishot";
        }

        return Gear(item);
    }

    private static string Potion(int itemId)
    {
        return itemId == ItemId.SmallManaPotion
            ? "Ui/Art/Icons/Stats/stat_mana"
            : "Ui/Art/Equipment/Emblems/equip_ghost_flask";
    }

    private static string Gear(ItemDef item)
    {
        if (item.Id == ItemId.PlaceholderHelmet)
        {
            return "Ui/Art/Equipment/Emblems/equip_ghost_helm";
        }

        if (item.Id == ItemId.PlaceholderArmor)
        {
            return "Ui/Art/Equipment/Emblems/equip_ghost_armor";
        }

        if (item.Id == ItemId.PlaceholderGloves)
        {
            return "Ui/Art/Equipment/Emblems/equip_ghost_gloves";
        }

        if (item.Id == ItemId.PlaceholderBoots)
        {
            return "Ui/Art/Equipment/Emblems/equip_ghost_boots";
        }

        if (item.Kind == ItemKind.Shield)
        {
            return "Ui/Art/Equipment/Emblems/equip_ghost_shield";
        }

        return "Ui/Art/Equipment/Emblems/equip_ghost_weapon";
    }
}
