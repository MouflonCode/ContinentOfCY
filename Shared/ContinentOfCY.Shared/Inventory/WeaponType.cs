namespace ContinentOfCY.Shared.Inventory
{
    public static class WeaponType
    {
        public const string Sword = "sword";
        public const string Axe = "axe";
        public const string Staff = "staff";
        public const string Hammer = "hammer";
        public const string Scythe = "scythe";
        public const string Bow = "bow";
        public const string Claw = "claw";
        public const string Wand = "wand";
        public const string Spellbook = "spellbook";

        private static readonly string[] Known =
        {
            Sword, Axe, Staff, Hammer, Scythe, Bow, Claw, Wand, Spellbook
        };

        public static bool IsKnown(string name)
        {
            return System.Array.IndexOf(Known, name) >= 0;
        }

        public static bool UsesMagic(string name)
        {
            return name == Staff || name == Wand || name == Spellbook;
        }
    }
}
