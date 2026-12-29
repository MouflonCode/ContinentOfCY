using System.Collections.Generic;
using ContinentOfCY.Shared.Equipment;
using ContinentOfCY.Shared.Inventory;

public static class InventoryModelCollect
{
    public static void Fill(HudInventoryView view, Dictionary<int, string> keys)
    {
        keys.Clear();
        if (view == null)
        {
            return;
        }

        AddBag(view.Bag, keys);
        AddWear(view.Wear, keys);
    }

    private static void AddBag(InventoryBag bag, Dictionary<int, string> keys)
    {
        if (bag == null)
        {
            return;
        }

        for (var i = 0; i < bag.Count; i++)
        {
            keys[bag[i].InstanceId] = bag[i].Key;
        }
    }

    private static void AddWear(EquipmentWear wear, Dictionary<int, string> keys)
    {
        if (wear == null)
        {
            return;
        }

        for (byte slot = 0; slot < EquipmentSlot.Count; slot++)
        {
            AddWorn(wear.Get(slot), keys);
        }
    }

    private static void AddWorn(BagItem item, Dictionary<int, string> keys)
    {
        if (item == null)
        {
            return;
        }

        keys[item.InstanceId] = item.Key;
    }
}
