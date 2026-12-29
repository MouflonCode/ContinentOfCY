namespace ContinentOfCY.Shared.Inventory
{
    internal static class BagHold
    {
        public static bool TryTake(InventoryBag bag, int instanceId, out BagItem item)
        {
            if (!Ready(bag, instanceId, out item, out var def))
            {
                return false;
            }

            bag.Remove(item, def);
            item.X = 0;
            item.Y = 0;
            return true;
        }

        public static bool TryReturn(InventoryBag bag, BagItem item)
        {
            if (!CanReturn(bag, item, out var def) || !BagScan.FirstFit(bag.Cells, def, out var x, out var y))
            {
                return false;
            }

            return Place(bag, item, def, new BagSpot(x, y));
        }

        public static bool TryReturnAt(InventoryBag bag, BagItem item, int x, int y)
        {
            var spot = new BagSpot(x, y);
            if (!CanReturnAt(bag, item, spot, out var def))
            {
                return false;
            }

            return Place(bag, item, def, spot);
        }

        public static bool CanReturnAt(InventoryBag bag, BagItem item, int x, int y)
        {
            return CanReturnAt(bag, item, new BagSpot(x, y), out _);
        }

        private static bool CanReturnAt(InventoryBag bag, BagItem item, BagSpot spot, out ItemDef def)
        {
            return CanReturn(bag, item, out def) && BagFit.Fits(bag.Cells, def, spot.X, spot.Y, 0);
        }

        private static bool Ready(InventoryBag bag, int instanceId, out BagItem item, out ItemDef def)
        {
            def = null!;
            return bag.TryGet(instanceId, out item) && ItemCatalog.TryGet(item.Key, out def);
        }

        private static bool CanReturn(InventoryBag bag, BagItem item, out ItemDef def)
        {
            def = null!;
            return item != null
                && !bag.TryGet(item.InstanceId, out _)
                && ItemCatalog.TryGet(item.Key, out def);
        }

        private static bool Place(InventoryBag bag, BagItem item, ItemDef def, BagSpot spot)
        {
            item.X = spot.X;
            item.Y = spot.Y;
            bag.Insert(item, def);
            return true;
        }
    }
}
