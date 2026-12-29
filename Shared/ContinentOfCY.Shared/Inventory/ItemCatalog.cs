namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemCatalog
    {
        public static int Count => ItemCatalogStore.Items.Count;

        public static void Load(string itemsJson, string optionPoolsJson)
        {
            var items = ItemCatalogLoad.ReadItems(itemsJson);
            var pools = ItemCatalogLoad.ReadPools(optionPoolsJson);
            ItemCatalogStore.Items = items;
            ItemCatalogStore.Pools = pools;
        }

        public static bool IsKnown(string key)
        {
            return TryGet(key, out _);
        }

        public static bool TryGet(string key, out ItemDef item)
        {
            if (key != null && ItemCatalogStore.Items.TryGetValue(key, out item!))
            {
                return true;
            }

            item = null!;
            return false;
        }

        public static int MaxStack(string key)
        {
            return TryGet(key, out var item) ? item.MaxStack : 0;
        }

        public static bool Stackable(string key)
        {
            return TryGet(key, out var item) && item.Stackable;
        }

        public static bool TryPool(string key, out ItemOptionPool pool)
        {
            pool = null!;
            if (!TryGet(key, out var item))
            {
                return false;
            }

            return ItemOptionPools.TryGet(ItemOptionPools.KeyFor(item), out pool);
        }
    }
}
