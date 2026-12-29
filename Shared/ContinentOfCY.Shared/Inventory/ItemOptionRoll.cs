using System;

namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemOptionRoll
    {
        public static ItemDropRoll Roll(string itemKey, Random rng)
        {
            if (!CanRoll(itemKey, rng, out var item))
            {
                return Empty();
            }

            return ItemCatalog.TryPool(itemKey, out var pool) ? FromPool(pool, rng) : Empty();
        }

        private static bool CanRoll(string itemKey, Random rng, out ItemDef item)
        {
            item = null!;
            return rng != null && ItemCatalog.TryGet(itemKey, out item) && ItemOptionPools.Rolls(item);
        }

        private static ItemDropRoll FromPool(ItemOptionPool pool, Random rng)
        {
            return new ItemDropRoll
            {
                OptionKeys = Pick(pool, Count(pool, rng), rng),
                Skill = Skill(pool, rng)
            };
        }

        private static int Count(ItemOptionPool pool, Random rng)
        {
            var cap = pool.MaxDropOptions;
            if (cap > pool.Options.Length)
            {
                cap = pool.Options.Length;
            }

            return cap <= 0 ? 0 : rng.Next(cap + 1);
        }

        private static string[] Pick(ItemOptionPool pool, int count, Random rng)
        {
            var keys = CopyKeys(pool);
            Shuffle(keys, rng);
            return Take(keys, count);
        }

        private static string[] CopyKeys(ItemOptionPool pool)
        {
            var keys = new string[pool.Options.Length];
            for (var i = 0; i < pool.Options.Length; i++)
            {
                keys[i] = pool.Options[i].Key;
            }

            return keys;
        }

        private static void Shuffle(string[] keys, Random rng)
        {
            for (var i = keys.Length - 1; i > 0; i--)
            {
                Swap(keys, i, rng.Next(i + 1));
            }
        }

        private static void Swap(string[] keys, int left, int right)
        {
            var hold = keys[left];
            keys[left] = keys[right];
            keys[right] = hold;
        }

        private static string[] Take(string[] keys, int count)
        {
            var picked = new string[count];
            for (var i = 0; i < count; i++)
            {
                picked[i] = keys[i];
            }

            return picked;
        }

        private static string Skill(ItemOptionPool pool, Random rng)
        {
            if (string.IsNullOrEmpty(pool.Skill) || rng.Next(2) == 0)
            {
                return string.Empty;
            }

            return pool.Skill;
        }

        private static ItemDropRoll Empty()
        {
            return new ItemDropRoll();
        }
    }
}
