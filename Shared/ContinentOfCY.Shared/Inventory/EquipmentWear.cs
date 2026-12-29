using ContinentOfCY.Shared.Equipment;

namespace ContinentOfCY.Shared.Inventory
{
    public sealed class EquipmentWear
    {
        private readonly BagItem[] _items = new BagItem[EquipmentSlot.Count];

        public BagItem Get(byte slot)
        {
            return EquipmentSlot.IsKnown(slot) ? _items[slot] : null!;
        }

        public string Key(byte slot)
        {
            var item = Get(slot);
            return item == null ? string.Empty : item.Key;
        }

        public bool Has(byte slot)
        {
            return Get(slot) != null;
        }

        internal void Put(byte slot, BagItem item)
        {
            if (EquipmentSlot.IsKnown(slot))
            {
                _items[slot] = item;
            }
        }

        internal BagItem Take(byte slot)
        {
            var item = Get(slot);
            Put(slot, null!);
            return item;
        }
    }
}
