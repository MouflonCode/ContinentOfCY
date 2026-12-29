namespace ContinentOfCY.Shared.Inventory
{
    internal static class BagScan
    {
        public static bool FirstFit(BagCells cells, ItemDef def, out int x, out int y)
        {
            for (y = 0; y < InventoryLimits.Rows; y++)
            {
                if (RowFit(cells, def, y, out x))
                {
                    return true;
                }
            }

            x = 0;
            y = 0;
            return false;
        }

        private static bool RowFit(BagCells cells, ItemDef def, int y, out int x)
        {
            for (x = 0; x < InventoryLimits.Columns; x++)
            {
                if (BagFit.Fits(cells, def, x, y, 0))
                {
                    return true;
                }
            }

            x = 0;
            return false;
        }
    }
}
