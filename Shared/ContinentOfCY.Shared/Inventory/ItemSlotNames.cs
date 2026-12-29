using ContinentOfCY.Shared.Equipment;

namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemSlotNames
    {
        public static byte Parse(string name)
        {
            if (name == "none") return ItemEquip.None;
            if (name == "head") return EquipmentSlot.Head;
            if (name == "armor") return EquipmentSlot.Armor;
            if (name == "gloves") return EquipmentSlot.Gloves;
            if (name == "boots") return EquipmentSlot.Boots;
            if (name == "mainHand") return EquipmentSlot.MainHand;
            if (name == "offHand") return EquipmentSlot.OffHand;
            throw JsonText.Fail("Unknown item slot " + name + ".");
        }
    }
}
