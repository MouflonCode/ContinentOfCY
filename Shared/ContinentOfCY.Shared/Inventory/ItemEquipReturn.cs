using System.Collections.Generic;

namespace ContinentOfCY.Shared.Inventory
{
    internal static class ItemEquipReturn
    {
        public static bool All(InventoryBag bag, List<BagItem> taken)
        {
            return From(bag, taken, 0);
        }

        public static bool From(InventoryBag bag, List<BagItem> taken, int start)
        {
            for (var i = start; i < taken.Count; i++)
            {
                if (!bag.TryReturn(taken[i]))
                {
                    TakeBack(bag, taken, start, i);
                    return false;
                }
            }

            return true;
        }

        public static void TakeBack(InventoryBag bag, List<BagItem> taken, int start, int end)
        {
            for (var i = start; i < end; i++)
            {
                bag.TryTake(taken[i].InstanceId, out _);
            }
        }
    }
}
