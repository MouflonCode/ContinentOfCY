namespace ContinentOfCY.Shared.Inventory
{
    internal sealed class ItemEquipStart
    {
        public ItemEquipStart(InventoryBag bag, EquipmentWear wear, BagItem item, ItemDef def, byte slot)
        {
            Bag = bag;
            Wear = wear;
            Item = item;
            Def = def;
            Slot = slot;
        }

        public InventoryBag Bag { get; }
        public EquipmentWear Wear { get; }
        public BagItem Item { get; }
        public ItemDef Def { get; }
        public byte Slot { get; }

        public static ItemEquipStart Read(InventoryBag bag, EquipmentWear wear, int instanceId, byte slot)
        {
            var item = Find(bag, wear, instanceId);
            var def = DefOf(item);
            if (def == null || !Fits(wear, def, slot))
            {
                return null!;
            }

            return new ItemEquipStart(bag, wear, item, def, slot);
        }

        private static BagItem Find(InventoryBag bag, EquipmentWear wear, int instanceId)
        {
            if (!Present(bag, wear) || !bag.TryGet(instanceId, out var item))
            {
                return null!;
            }

            return item;
        }

        private static ItemDef DefOf(BagItem item)
        {
            if (item == null || !ItemCatalog.TryGet(item.Key, out var def))
            {
                return null!;
            }

            return def;
        }

        private static bool Present(InventoryBag bag, EquipmentWear wear)
        {
            return bag != null && wear != null;
        }

        private static bool Fits(EquipmentWear wear, ItemDef def, byte slot)
        {
            return ItemEquipSlot.Allows(def, slot) && OffhandOpen(wear, def, slot);
        }

        private static bool OffhandOpen(EquipmentWear wear, ItemDef def, byte slot)
        {
            return slot != ContinentOfCY.Shared.Equipment.EquipmentSlot.OffHand
                || ItemEquipPair.OffReady(wear, def);
        }
    }
}
