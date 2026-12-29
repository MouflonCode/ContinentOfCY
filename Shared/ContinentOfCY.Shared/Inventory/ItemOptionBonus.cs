namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemOptionBonus
    {
        public static ItemStatBonus Sum(BagItem item)
        {
            var bonus = new ItemStatBonus();
            if (item == null || !ItemCatalog.TryPool(item.Key, out var pool))
            {
                return bonus;
            }

            AddAll(bonus, pool, item);
            return bonus;
        }

        private static void AddAll(ItemStatBonus bonus, ItemOptionPool pool, BagItem item)
        {
            var keys = item.OptionKeys ?? new string[0];
            for (var i = 0; i < keys.Length; i++)
            {
                AddOne(bonus, pool, keys[i]);
            }
        }

        private static void AddOne(ItemStatBonus bonus, ItemOptionPool pool, string key)
        {
            if (!pool.TryOption(key, out var option))
            {
                return;
            }

            Apply(bonus, option);
        }

        private static void Apply(ItemStatBonus bonus, ItemOptionDef option)
        {
            if (option.Stat == ItemOptionStat.PhysicalAttack)
            {
                bonus.PhysicalAttack += option.Value;
                return;
            }

            if (option.Stat == ItemOptionStat.MagicAttack)
            {
                bonus.MagicAttack += option.Value;
                return;
            }

            Rest(bonus, option);
        }

        private static void Rest(ItemStatBonus bonus, ItemOptionDef option)
        {
            if (option.Stat == ItemOptionStat.MaxHp)
            {
                bonus.MaxHp += option.Value;
                return;
            }

            if (option.Stat == ItemOptionStat.Defense)
            {
                bonus.Defense += option.Value;
            }
        }
    }
}
