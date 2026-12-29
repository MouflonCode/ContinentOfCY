using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Equipment;

namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemEquipStance
    {
        public static byte FromWear(EquipmentWear wear)
        {
            if (wear == null)
            {
                return WeaponStance.Unarmed;
            }

            if (Bow(wear.Key(EquipmentSlot.MainHand)))
            {
                return WeaponStance.Bow;
            }

            return Armed(wear) ? WeaponStance.Melee : WeaponStance.Unarmed;
        }

        private static bool Armed(EquipmentWear wear)
        {
            return Weapon(wear.Key(EquipmentSlot.MainHand)) || Weapon(wear.Key(EquipmentSlot.OffHand));
        }

        private static bool Bow(string key)
        {
            return ItemCatalog.TryGet(key, out var def) && ItemEquipSlot.Bow(def);
        }

        private static bool Weapon(string key)
        {
            return ItemCatalog.TryGet(key, out var def) && def.Kind == ItemKind.Weapon;
        }
    }
}
