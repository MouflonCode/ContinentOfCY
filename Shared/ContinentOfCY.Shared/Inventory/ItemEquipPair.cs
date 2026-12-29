using ContinentOfCY.Shared.Equipment;

namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemEquipPair
    {
        public static bool OffReady(EquipmentWear wear, ItemDef incoming)
        {
            var main = Def(wear, EquipmentSlot.MainHand);
            if (Blocked(main))
            {
                return false;
            }

            if (NeedsBow(incoming))
            {
                return HoldsBow(main);
            }

            return main == null || !ItemEquipSlot.Bow(main);
        }

        public static bool MainReady(EquipmentWear wear, ItemDef incoming)
        {
            var off = Def(wear, EquipmentSlot.OffHand);
            if (off == null)
            {
                return true;
            }

            if (incoming.TwoHanded)
            {
                return false;
            }

            return ItemEquipSlot.Bow(incoming) ? off.Kind == ItemKind.Quiver : off.Kind != ItemKind.Quiver;
        }

        public static bool ClearsOffHand(EquipmentWear wear, ItemDef incoming)
        {
            return wear.Has(EquipmentSlot.OffHand) && !MainReady(wear, incoming);
        }

        public static bool ClearsQuiver(EquipmentWear wear, byte slot)
        {
            return slot == EquipmentSlot.MainHand
                && ItemEquipSlot.Bow(Def(wear, EquipmentSlot.MainHand))
                && HoldsQuiver(wear);
        }

        public static ItemDef Def(EquipmentWear wear, byte slot)
        {
            var item = wear.Get(slot);
            if (item == null || !ItemCatalog.TryGet(item.Key, out var def))
            {
                return null!;
            }

            return def;
        }

        private static bool Blocked(ItemDef main)
        {
            return main != null && main.TwoHanded;
        }

        private static bool NeedsBow(ItemDef incoming)
        {
            return incoming.Kind == ItemKind.Quiver || incoming.NeedsEquippedBow;
        }

        private static bool HoldsBow(ItemDef main)
        {
            return main != null && main.PairsWithQuiver && !main.TwoHanded;
        }

        private static bool HoldsQuiver(EquipmentWear wear)
        {
            var off = Def(wear, EquipmentSlot.OffHand);
            return off != null && off.Kind == ItemKind.Quiver;
        }
    }
}
