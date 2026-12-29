using ContinentOfCY.Shared.Equipment;

namespace ContinentOfCY.Shared.Inventory
{
    internal static class ItemEquipSwap
    {
        public static bool Place(ItemEquipStart start, BagItem incoming, BagSpot origin)
        {
            var hold = HoldForEquip(start);
            hold.Take();
            if (!Seat(hold, start))
            {
                hold.Put();
                start.Bag.TryReturnAt(incoming, origin.X, origin.Y);
                return false;
            }

            start.Wear.Put(start.Slot, incoming);
            return true;
        }

        public static bool Clear(InventoryBag bag, EquipmentWear wear, byte slot, ItemEquipDrop drop)
        {
            var hold = HoldForUnequip(bag, wear, slot);
            hold.Take();
            if (ReturnCleared(hold, drop))
            {
                return true;
            }

            hold.Put();
            return false;
        }

        private static ItemEquipHold HoldForEquip(ItemEquipStart start)
        {
            var hold = NewHold(start.Bag, start.Wear);
            ItemEquipExtras.ForEquip(start.Wear, start.Def, start.Slot, hold.Slots);
            return hold;
        }

        private static ItemEquipHold HoldForUnequip(InventoryBag bag, EquipmentWear wear, byte slot)
        {
            var hold = NewHold(bag, wear);
            ItemEquipExtras.ForUnequip(wear, slot, hold.Slots);
            return hold;
        }

        private static ItemEquipHold NewHold(InventoryBag bag, EquipmentWear wear)
        {
            return new ItemEquipHold(bag, wear);
        }

        private static bool Seat(ItemEquipHold hold, ItemEquipStart start)
        {
            if (!ItemEquipReturn.All(hold.Bag, hold.Taken))
            {
                return false;
            }

            return HandsFit(hold.Wear, start) || UndoSeat(hold);
        }

        private static bool UndoSeat(ItemEquipHold hold)
        {
            ItemEquipReturn.TakeBack(hold.Bag, hold.Taken, 0, hold.Taken.Count);
            return false;
        }

        private static bool HandsFit(EquipmentWear wear, ItemEquipStart start)
        {
            return start.Slot == EquipmentSlot.MainHand
                ? ItemEquipPair.MainReady(wear, start.Def)
                : ItemEquipPair.OffReady(wear, start.Def);
        }

        private static bool ReturnCleared(ItemEquipHold hold, ItemEquipDrop drop)
        {
            if (hold.Taken.Count == 0 || !FirstBack(hold, drop))
            {
                return false;
            }

            return RestBack(hold);
        }

        private static bool FirstBack(ItemEquipHold hold, ItemEquipDrop drop)
        {
            var item = hold.Taken[0];
            return drop.AtCell
                ? hold.Bag.TryReturnAt(item, drop.X, drop.Y)
                : hold.Bag.TryReturn(item);
        }

        private static bool RestBack(ItemEquipHold hold)
        {
            if (ItemEquipReturn.From(hold.Bag, hold.Taken, 1))
            {
                return true;
            }

            hold.Bag.TryTake(hold.Taken[0].InstanceId, out _);
            return false;
        }
    }
}
