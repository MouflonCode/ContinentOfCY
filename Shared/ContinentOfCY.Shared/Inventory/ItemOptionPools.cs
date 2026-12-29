namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemOptionPools
    {
        public static bool TryGet(string key, out ItemOptionPool pool)
        {
            if (key != null && ItemCatalogStore.Pools.TryGetValue(key, out pool!))
            {
                return true;
            }

            pool = null!;
            return false;
        }

        public static string KeyFor(ItemDef item)
        {
            if (item.Kind == ItemKind.Weapon)
            {
                return item.WeaponType;
            }

            return ItemKindNames.Name(item.Kind);
        }

        public static bool Rolls(ItemDef item)
        {
            return ItemKind.IsGear(item.Kind) && item.Kind != ItemKind.Quiver;
        }
    }
}
