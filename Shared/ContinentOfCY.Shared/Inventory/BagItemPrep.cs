namespace ContinentOfCY.Shared.Inventory
{
    internal static class BagItemPrep
    {
        public static void Ready(BagItem item)
        {
            item.ItemLevel = ItemLevel.Clamp(item.ItemLevel);
            item.OptionKeys = Cap(item);
            item.Skill = item.Skill ?? string.Empty;
        }

        private static string[] Cap(BagItem item)
        {
            var keys = item.OptionKeys ?? new string[0];
            var cap = CapFor(item.Key);
            return keys.Length <= cap ? keys : Take(keys, cap);
        }

        private static int CapFor(string key)
        {
            return ItemCatalog.TryPool(key, out var pool) ? pool.MaxOptions : 0;
        }

        private static string[] Take(string[] keys, int cap)
        {
            var copy = new string[cap];
            for (var i = 0; i < cap; i++)
            {
                copy[i] = keys[i];
            }

            return copy;
        }
    }
}
