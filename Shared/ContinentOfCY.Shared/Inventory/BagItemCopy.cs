namespace ContinentOfCY.Shared.Inventory
{
    internal static class BagItemCopy
    {
        public static BagItem Fresh(InventoryBag bag, ItemDef def, int count, BagSpot spot)
        {
            return new BagItem
            {
                InstanceId = bag.NextId(),
                Key = def.Key,
                Count = count,
                X = spot.X,
                Y = spot.Y,
                ItemLevel = ItemLevel.Min
            };
        }

        public static BagItem Clone(InventoryBag bag, BagItem source, ItemDef def)
        {
            return new BagItem
            {
                InstanceId = bag.NextId(),
                Key = def.Key,
                Count = source.Count,
                X = source.X,
                Y = source.Y,
                ItemLevel = ItemLevel.Clamp(source.ItemLevel),
                OptionKeys = CopyKeys(source.OptionKeys),
                Skill = source.Skill ?? string.Empty
            };
        }

        private static string[] CopyKeys(string[] keys)
        {
            if (keys == null || keys.Length == 0)
            {
                return new string[0];
            }

            var copy = new string[keys.Length];
            for (var i = 0; i < keys.Length; i++)
            {
                copy[i] = keys[i];
            }

            return copy;
        }
    }
}
