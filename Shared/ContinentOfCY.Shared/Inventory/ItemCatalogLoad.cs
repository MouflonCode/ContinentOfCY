using System.Collections.Generic;

namespace ContinentOfCY.Shared.Inventory
{
    internal static class ItemCatalogLoad
    {
        public static Dictionary<string, ItemDef> ReadItems(string json)
        {
            var root = JsonNeed.Object(JsonParser.Parse(json), "items.json");
            var items = new Dictionary<string, ItemDef>();
            foreach (var pair in root.Fields)
            {
                AddItem(items, pair.Key, pair.Value);
            }

            if (items.Count == 0)
            {
                throw JsonText.Fail("items.json is a bad object.");
            }

            return items;
        }

        public static Dictionary<string, ItemOptionPool> ReadPools(string json)
        {
            var root = JsonNeed.Object(JsonParser.Parse(json), "item_option_pools.json");
            var pools = new Dictionary<string, ItemOptionPool>();
            foreach (var pair in root.Fields)
            {
                AddPool(pools, pair.Key, pair.Value);
            }

            if (pools.Count == 0)
            {
                throw JsonText.Fail("item_option_pools.json is a bad object.");
            }

            return pools;
        }

        private static void AddItem(Dictionary<string, ItemDef> items, string key, JsonNode node)
        {
            if (string.IsNullOrEmpty(key) || items.ContainsKey(key))
            {
                throw JsonText.Fail("JSON object has a duplicate key.");
            }

            items[key] = ItemDefRead.Read(key, node);
        }

        private static void AddPool(Dictionary<string, ItemOptionPool> pools, string key, JsonNode node)
        {
            if (string.IsNullOrEmpty(key) || pools.ContainsKey(key))
            {
                throw JsonText.Fail("JSON object has a duplicate key.");
            }

            pools[key] = ItemOptionPoolRead.Read(key, node);
        }
    }
}
