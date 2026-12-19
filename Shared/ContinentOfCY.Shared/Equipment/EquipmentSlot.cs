namespace ContinentOfCY.Shared.Equipment
{
    public static class EquipmentSlot
    {
        public const byte Head = 0;
        public const byte Armor = 1;
        public const byte Gloves = 2;
        public const byte Boots = 3;
        public const byte MainHand = 4;
        public const byte OffHand = 5;
        public const int Count = 6;

        public static bool IsKnown(byte slot)
        {
            return slot < Count;
        }
    }
}
