namespace ContinentOfCY.Shared.Inventory
{
    internal static class BagMove
    {
        public static bool Run(InventoryBag bag, int instanceId, int x, int y)
        {
            if (!Ready(bag, instanceId, out var item, out var def))
            {
                return false;
            }

            if (TryMerge(bag, item, x, y))
            {
                return true;
            }

            return Relocate(bag, item, def, new BagSpot(x, y));
        }

        public static bool Can(InventoryBag bag, int instanceId, int x, int y)
        {
            if (!Ready(bag, instanceId, out var item, out var def))
            {
                return false;
            }

            var spot = new BagSpot(x, y);
            return CanMergeAt(bag, item, spot) || BagFit.Fits(bag.Cells, def, spot.X, spot.Y, item.InstanceId);
        }

        private static bool Ready(InventoryBag bag, int instanceId, out BagItem item, out ItemDef def)
        {
            def = null!;
            return bag.TryGet(instanceId, out item) && ItemCatalog.TryGet(item.ItemId, out def);
        }

        private static bool TryMerge(InventoryBag bag, BagItem item, int x, int y)
        {
            return CanMergeAt(bag, item, new BagSpot(x, y)) && MergeAt(bag, item, x, y);
        }

        private static bool MergeAt(InventoryBag bag, BagItem item, int x, int y)
        {
            bag.TryGetAt(x, y, out var other);
            return Merge(bag, item, other);
        }

        private static bool Merge(InventoryBag bag, BagItem item, BagItem other)
        {
            if (!CanMerge(item, other))
            {
                return false;
            }

            var def = Def(item);
            var take = BagCount.Take(item.Count, BagCount.Room(def, other));
            other.Count += take;
            item.Count -= take;
            ClearEmpty(bag, item, def);
            return take > 0;
        }

        private static bool CanMergeAt(InventoryBag bag, BagItem item, BagSpot spot)
        {
            return ItemCatalog.Stackable(item.ItemId)
                && bag.TryGetAt(spot.X, spot.Y, out var other)
                && CanMerge(item, other);
        }

        private static bool CanMerge(BagItem item, BagItem other)
        {
            return item.InstanceId != other.InstanceId
                && other.ItemId == item.ItemId
                && BagCount.Room(Def(item), other) > 0;
        }

        private static void ClearEmpty(InventoryBag bag, BagItem item, ItemDef def)
        {
            if (item.Count > 0)
            {
                return;
            }

            bag.Remove(item, def);
        }

        private static bool Relocate(InventoryBag bag, BagItem item, ItemDef def, BagSpot spot)
        {
            if (!BagFit.Fits(bag.Cells, def, spot.X, spot.Y, item.InstanceId))
            {
                return false;
            }

            bag.Relocate(item, def, spot);
            return true;
        }

        private static ItemDef Def(BagItem item)
        {
            ItemCatalog.TryGet(item.ItemId, out var def);
            return def;
        }
    }
}
