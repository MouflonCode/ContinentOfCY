namespace ContinentOfCY.Shared.Inventory
{
    internal static class BagCount
    {
        public static int Clamp(ItemDef def, int count)
        {
            if (count < 1)
            {
                return 0;
            }

            return count > def.MaxStack ? def.MaxStack : count;
        }

        public static int Room(ItemDef def, BagItem item)
        {
            return def.MaxStack - item.Count;
        }

        public static int Take(int want, int room)
        {
            return want < room ? want : room;
        }
    }
}
