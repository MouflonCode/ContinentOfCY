namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemLevelScale
    {
        public const int PercentPerPlus = 5;

        public static int Apply(int baseValue, int itemLevel)
        {
            var level = ItemLevel.Clamp(itemLevel);
            return baseValue + baseValue * level * PercentPerPlus / 100;
        }
    }
}
