using System.Collections.Generic;

namespace ContinentOfCY.Shared.Inventory
{
    internal sealed class ItemEquipHold
    {
        public ItemEquipHold(InventoryBag bag, EquipmentWear wear)
        {
            Bag = bag;
            Wear = wear;
        }

        public InventoryBag Bag { get; }
        public EquipmentWear Wear { get; }
        public List<byte> Slots { get; } = new List<byte>();
        public List<BagItem> Taken { get; } = new List<BagItem>();

        public void Take()
        {
            Taken.Clear();
            for (var i = 0; i < Slots.Count; i++)
            {
                Taken.Add(Wear.Take(Slots[i]));
            }
        }

        public void Put()
        {
            for (var i = 0; i < Taken.Count; i++)
            {
                Wear.Put(Slots[i], Taken[i]);
            }
        }
    }
}
