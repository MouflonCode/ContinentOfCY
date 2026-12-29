namespace ContinentOfCY.Shared.Inventory
{
    internal sealed class BagCells
    {
        private readonly int[] _occupants = new int[InventoryLimits.SlotCount];

        public int At(int x, int y)
        {
            return Inside(x, y) ? _occupants[Index(x, y)] : 0;
        }

        public void Stamp(BagItem item, ItemDef def)
        {
            Paint(item, def, item.InstanceId);
        }

        public void Clear(BagItem item, ItemDef def)
        {
            Paint(item, def, 0);
        }

        public static bool Inside(int x, int y)
        {
            return x >= 0 && y >= 0 && x < InventoryLimits.Columns && y < InventoryLimits.Rows;
        }

        private void Paint(BagItem item, ItemDef def, int occupant)
        {
            for (var row = 0; row < def.Height; row++)
            {
                PaintRow(item.X, item.Y + row, def.Width, occupant);
            }
        }

        private void PaintRow(int x, int y, int width, int occupant)
        {
            for (var column = 0; column < width; column++)
            {
                _occupants[Index(x + column, y)] = occupant;
            }
        }

        private static int Index(int x, int y)
        {
            return x + y * InventoryLimits.Columns;
        }
    }
}
