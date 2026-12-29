namespace ContinentOfCY.Shared.Inventory
{
    public readonly struct ItemEquipDrop
    {
        public ItemEquipDrop(int x, int y, bool atCell)
        {
            X = x;
            Y = y;
            AtCell = atCell;
        }

        public int X { get; }
        public int Y { get; }
        public bool AtCell { get; }

        public static ItemEquipDrop FirstFit => new ItemEquipDrop(0, 0, false);

        public static ItemEquipDrop At(int x, int y)
        {
            return new ItemEquipDrop(x, y, true);
        }
    }
}
