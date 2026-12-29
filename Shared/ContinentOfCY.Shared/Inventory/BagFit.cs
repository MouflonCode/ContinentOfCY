namespace ContinentOfCY.Shared.Inventory
{
    internal static class BagFit
    {
        public static bool Fits(BagCells cells, ItemDef def, int x, int y, int ignoreInstance)
        {
            if (!Covers(def, x, y))
            {
                return false;
            }

            return Empty(cells, def, x, y, ignoreInstance);
        }

        public static bool Covers(ItemDef def, int x, int y)
        {
            return BagCells.Inside(x, y) && BagCells.Inside(x + def.Width - 1, y + def.Height - 1);
        }

        private static bool Empty(BagCells cells, ItemDef def, int x, int y, int ignoreInstance)
        {
            for (var row = 0; row < def.Height; row++)
            {
                if (!EmptyRow(cells, x, y + row, def.Width, ignoreInstance))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool EmptyRow(BagCells cells, int x, int y, int width, int ignoreInstance)
        {
            for (var column = 0; column < width; column++)
            {
                if (Blocked(cells.At(x + column, y), ignoreInstance))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool Blocked(int occupant, int ignoreInstance)
        {
            return occupant != 0 && occupant != ignoreInstance;
        }
    }
}
