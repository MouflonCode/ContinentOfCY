namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemEquipMove
    {
        public static bool CanEquip(InventoryBag bag, EquipmentWear wear, int instanceId, byte slot)
        {
            return ItemEquipStart.Read(bag, wear, instanceId, slot) != null;
        }

        public static bool TryEquip(InventoryBag bag, EquipmentWear wear, int instanceId, byte slot)
        {
            var start = ItemEquipStart.Read(bag, wear, instanceId, slot);
            return start != null && CommitEquip(start);
        }

        public static bool CanUnequipAt(InventoryBag bag, EquipmentWear wear, byte slot, ItemEquipDrop drop)
        {
            var item = wear != null ? wear.Get(slot) : null;
            return bag != null && item != null && bag.CanReturnAt(item, drop.X, drop.Y);
        }

        public static bool TryUnequip(InventoryBag bag, EquipmentWear wear, byte slot)
        {
            return CommitUnequip(bag, wear, slot, ItemEquipDrop.FirstFit);
        }

        public static bool TryUnequipAt(InventoryBag bag, EquipmentWear wear, byte slot, ItemEquipDrop drop)
        {
            return CommitUnequip(bag, wear, slot, drop);
        }

        private static bool CommitEquip(ItemEquipStart start)
        {
            var origin = new BagSpot(start.Item.X, start.Item.Y);
            if (!start.Bag.TryTake(start.Item.InstanceId, out var item))
            {
                return false;
            }

            return ItemEquipSwap.Place(start, item, origin);
        }

        private static bool CommitUnequip(InventoryBag bag, EquipmentWear wear, byte slot, ItemEquipDrop drop)
        {
            return ReadyUnequip(bag, wear, slot) && ItemEquipSwap.Clear(bag, wear, slot, drop);
        }

        private static bool ReadyUnequip(InventoryBag bag, EquipmentWear wear, byte slot)
        {
            return bag != null && wear != null && wear.Has(slot);
        }
    }
}
