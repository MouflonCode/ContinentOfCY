namespace ContinentOfCY.Shared.Inventory
{
    internal static class BagAdd
    {
        public static int Run(InventoryBag bag, int itemId, int count)
        {
            if (!ItemCatalog.TryGet(itemId, out var def) || count < 1)
            {
                return count < 0 ? 0 : count;
            }

            var left = FillStacks(bag, def, count);
            return PlaceRest(bag, def, left);
        }

        private static int FillStacks(InventoryBag bag, ItemDef def, int left)
        {
            if (!def.Stackable)
            {
                return left;
            }

            for (var i = 0; i < bag.Count && left > 0; i++)
            {
                left -= Pour(def, bag[i], left);
            }

            return left;
        }

        private static int Pour(ItemDef def, BagItem item, int left)
        {
            if (item.ItemId != def.Id)
            {
                return 0;
            }

            var take = BagCount.Take(left, BagCount.Room(def, item));
            item.Count += take;
            return take;
        }

        private static int PlaceRest(InventoryBag bag, ItemDef def, int left)
        {
            while (left > 0)
            {
                var take = BagCount.Clamp(def, left);
                if (!PlaceOne(bag, def, take))
                {
                    return left;
                }

                left -= take;
            }

            return 0;
        }

        private static bool PlaceOne(InventoryBag bag, ItemDef def, int count)
        {
            if (!BagScan.FirstFit(bag.Cells, def, out var x, out var y))
            {
                return false;
            }

            return BagPlace.Run(bag, def, count, x, y);
        }
    }
}
