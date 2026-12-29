using System.Collections.Generic;
using ContinentOfCY.Shared.Equipment;

namespace ContinentOfCY.Shared.Inventory
{
    internal static class ItemEquipExtras
    {
        public static void ForEquip(EquipmentWear wear, ItemDef incoming, byte slot, List<byte> extras)
        {
            extras.Clear();
            Add(extras, wear, slot);
            if (slot == EquipmentSlot.MainHand && ItemEquipPair.ClearsOffHand(wear, incoming))
            {
                Add(extras, wear, EquipmentSlot.OffHand);
            }
        }

        public static void ForUnequip(EquipmentWear wear, byte slot, List<byte> extras)
        {
            extras.Clear();
            Add(extras, wear, slot);
            if (ItemEquipPair.ClearsQuiver(wear, slot))
            {
                Add(extras, wear, EquipmentSlot.OffHand);
            }
        }

        private static void Add(List<byte> extras, EquipmentWear wear, byte slot)
        {
            if (wear.Has(slot) && !extras.Contains(slot))
            {
                extras.Add(slot);
            }
        }
    }
}
