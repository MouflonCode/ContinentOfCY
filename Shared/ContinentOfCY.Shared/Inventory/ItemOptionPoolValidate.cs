namespace ContinentOfCY.Shared.Inventory
{
    internal static class ItemOptionPoolValidate
    {
        public static void Run(ItemOptionPool pool)
        {
            Caps(pool);
            Skill(pool);
        }

        private static void Caps(ItemOptionPool pool)
        {
            if (pool.MaxOptions > 7 || pool.MaxDropOptions > 7)
            {
                throw JsonText.Fail(pool.Key + " drop cap is above 7.");
            }

            if (!LegalCaps(pool))
            {
                throw JsonText.Fail(pool.Key + " option caps are invalid.");
            }
        }

        private static bool LegalCaps(ItemOptionPool pool)
        {
            return pool.MaxDropOptions >= 0
                && pool.MaxOptions >= 1
                && pool.MaxDropOptions <= pool.MaxOptions;
        }

        private static void Skill(ItemOptionPool pool)
        {
            if (ArmorOrShield(pool.Key) && !string.IsNullOrEmpty(pool.Skill))
            {
                throw JsonText.Fail(pool.Key + " pool omits skill.");
            }
        }

        private static bool ArmorOrShield(string key)
        {
            return key == "armor" || key == "shield";
        }
    }
}
