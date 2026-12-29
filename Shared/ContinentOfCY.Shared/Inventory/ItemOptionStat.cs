namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemOptionStat
    {
        public const string PhysicalAttack = "physicalAttack";
        public const string MagicAttack = "magicAttack";
        public const string MaxHp = "maxHp";
        public const string Defense = "defense";

        public static bool IsKnown(string name)
        {
            return name == PhysicalAttack
                || name == MagicAttack
                || name == MaxHp
                || name == Defense;
        }
    }
}
