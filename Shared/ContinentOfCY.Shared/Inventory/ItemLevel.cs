namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemLevel
    {
        public const int Min = 0;
        public const int Max = 15;

        public static int Clamp(int itemLevel)
        {
            if (itemLevel < Min)
            {
                return Min;
            }

            return itemLevel > Max ? Max : itemLevel;
        }
    }
}
