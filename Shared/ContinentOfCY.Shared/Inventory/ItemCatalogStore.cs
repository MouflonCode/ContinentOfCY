using System.Collections.Generic;

namespace ContinentOfCY.Shared.Inventory
{
    internal static class ItemCatalogStore
    {
        public static Dictionary<string, ItemDef> Items = new Dictionary<string, ItemDef>();
        public static Dictionary<string, ItemOptionPool> Pools = new Dictionary<string, ItemOptionPool>();
    }
}
