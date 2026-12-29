namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemKind
    {
        public const byte Weapon = 1;
        public const byte Armor = 2;
        public const byte Shield = 3;
        public const byte Potion = 4;
        public const byte Jewel = 5;
        public const byte Arrow = 6;
        public const byte Quiver = 7;

        public static bool IsGear(byte kind)
        {
            return kind == Weapon || kind == Armor || kind == Shield || kind == Quiver;
        }
    }
}
