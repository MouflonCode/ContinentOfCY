using ContinentOfCY.Shared.Equipment;

namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemEquipSlot
    {
        public static bool Allows(ItemDef def, byte slot)
        {
            if (!Wearable(def))
            {
                return false;
            }

            if (ArmorSlot(slot))
            {
                return def.Kind == ItemKind.Armor && def.EquipSlot == slot;
            }

            if (slot == EquipmentSlot.MainHand)
            {
                return def.Kind == ItemKind.Weapon;
            }

            return slot == EquipmentSlot.OffHand && ShieldSlot(def);
        }

        public static bool DualSword(ItemDef def)
        {
            return def != null
                && def.Kind == ItemKind.Weapon
                && def.Hands == ItemHands.One
                && def.WeaponType == WeaponType.Sword;
        }

        public static bool Bow(ItemDef def)
        {
            return def != null && def.WeaponType == WeaponType.Bow;
        }

        private static bool ShieldSlot(ItemDef def)
        {
            return def.Kind == ItemKind.Shield
                || def.Kind == ItemKind.Quiver
                || DualSword(def);
        }

        private static bool Wearable(ItemDef def)
        {
            return def != null && ItemKind.IsGear(def.Kind) && !def.Stackable;
        }

        private static bool ArmorSlot(byte slot)
        {
            return slot == EquipmentSlot.Head
                || slot == EquipmentSlot.Armor
                || slot == EquipmentSlot.Gloves
                || slot == EquipmentSlot.Boots;
        }
    }
}
