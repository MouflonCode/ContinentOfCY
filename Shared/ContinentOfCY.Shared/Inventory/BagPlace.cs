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

            bag.Insert(BagItemCopy.Fresh(bag, def, count, new BagSpot(x, y)), def);
            return true;
        }

        public static bool Run(InventoryBag bag, ItemDef def, BagItem source)
        {
            BagItemPrep.Ready(source);
            if (!FitsCount(def, source.Count) || !BagFit.Fits(bag.Cells, def, source.X, source.Y, 0))
            {
                return false;
            }

            bag.Insert(BagItemCopy.Clone(bag, source, def), def);
            return true;
        }

        private static bool FitsCount(ItemDef def, int count)
        {
            return count >= 1 && count <= def.MaxStack;
        }
    }
}
