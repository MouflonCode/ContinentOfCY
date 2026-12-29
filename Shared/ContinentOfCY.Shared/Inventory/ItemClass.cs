namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemClass
    {
        public const ushort None = 0;
        public const ushort Knight = 1;
        public const ushort Wizard = 2;
        public const ushort Ranger = 4;
        public const ushort MageBlade = 8;
        public const ushort All = Knight | Wizard | Ranger | MageBlade;
        public const ushort KnightBlade = Knight | MageBlade;
        public const ushort MagicUsers = Wizard | MageBlade;

        public static bool Allows(ushort mask, ushort classFlag)
        {
            return classFlag != None && (mask & classFlag) != 0;
        }
    }
}
