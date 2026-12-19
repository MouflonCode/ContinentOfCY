namespace ContinentOfCY.Shared.Combat
{
    public static class WeaponStance
    {
        public const byte Unarmed = 0;
        public const byte Melee = 1;
        public const byte Bow = 2;

        public static bool IsKnown(byte stance)
        {
            return stance == Unarmed || stance == Melee || stance == Bow;
        }
    }
}
