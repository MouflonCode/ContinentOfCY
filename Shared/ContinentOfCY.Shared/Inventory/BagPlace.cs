namespace ContinentOfCY.Shared.Inventory
{
    internal static class BagPlace
    {
        public static bool Run(InventoryBag bag, ItemDef def, int count, int x, int y)
        {
            if (!FitsCount(def, count) || !BagFit.Fits(bag.Cells, def, x, y, 0))
            {
                return false;
            }

            bag.Insert(NewItem(bag, def, count, x, y), def);
            return true;
        }

        private static bool FitsCount(ItemDef def, int count)
        {
            return count >= 1 && count <= def.MaxStack;
        }

        private static BagItem NewItem(InventoryBag bag, ItemDef def, int count, int x, int y)
        {
            return new BagItem
            {
                InstanceId = bag.NextId(),
                ItemId = def.Id,
                Count = count,
                X = x,
                Y = y
            };
        }
    }
}
