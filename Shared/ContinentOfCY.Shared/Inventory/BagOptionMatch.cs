namespace ContinentOfCY.Shared.Inventory
{
    internal static class BagOptionMatch
    {
        public static bool Same(BagItem left, BagItem right)
        {
            return left.Key == right.Key
                && left.ItemLevel == right.ItemLevel
                && left.Skill == right.Skill
                && SameKeys(left.OptionKeys, right.OptionKeys);
        }

        private static bool SameKeys(string[] left, string[] right)
        {
            var a = left ?? new string[0];
            var b = right ?? new string[0];
            if (a.Length != b.Length)
            {
                return false;
            }

            return ContainsAll(a, b) && ContainsAll(b, a);
        }

        private static bool ContainsAll(string[] have, string[] need)
        {
            for (var i = 0; i < need.Length; i++)
            {
                if (!Has(have, need[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool Has(string[] keys, string key)
        {
            for (var i = 0; i < keys.Length; i++)
            {
                if (keys[i] == key)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
