namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemScaledStats
    {
        public static int AttackMin(ItemDef def, int itemLevel)
        {
            return ItemLevelScale.Apply(def.AttackMin, itemLevel);
        }

        public static int AttackMax(ItemDef def, int itemLevel)
        {
            return ItemLevelScale.Apply(def.AttackMax, itemLevel);
        }

        public static int SpellDamage(ItemDef def, int itemLevel)
        {
            return ItemLevelScale.Apply(def.SpellDamage, itemLevel);
        }

        public static int Defense(ItemDef def, int itemLevel)
        {
            return ItemLevelScale.Apply(def.Defense, itemLevel);
        }
    }
}
