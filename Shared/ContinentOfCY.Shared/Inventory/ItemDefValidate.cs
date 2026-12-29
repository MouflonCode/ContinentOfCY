namespace ContinentOfCY.Shared.Inventory
{
    internal static class ItemDefValidate
    {
        public static void Run(ItemDef item)
        {
            Footprint(item);
            Stack(item);
            Weapon(item);
            Stats(item);
        }

        private static void Footprint(ItemDef item)
        {
            if (Fits(item.Width) && Fits(item.Height))
            {
                return;
            }

            throw JsonText.Fail(item.Key + " footprint is outside the 8 by 8 grid.");
        }

        private static bool Fits(int size)
        {
            return size >= 1 && size <= InventoryLimits.Columns;
        }

        private static void Stack(ItemDef item)
        {
            if (LegalStack(item))
            {
                return;
            }

            throw JsonText.Fail(item.Key + " has an illegal stack.");
        }

        private static bool LegalStack(ItemDef item)
        {
            return item.Stackable ? StackableSize(item.MaxStack) : item.MaxStack == InventoryLimits.Single;
        }

        private static bool StackableSize(int maxStack)
        {
            return maxStack >= 2 && maxStack <= InventoryLimits.MaxStack;
        }

        private static void Weapon(ItemDef item)
        {
            if (LegalWeapon(item))
            {
                return;
            }

            throw JsonText.Fail(item.Key + " has an unknown weapon type.");
        }

        private static bool LegalWeapon(ItemDef item)
        {
            if (item.Kind == ItemKind.Weapon)
            {
                return WeaponType.IsKnown(item.WeaponType);
            }

            return string.IsNullOrEmpty(item.WeaponType);
        }

        private static void Stats(ItemDef item)
        {
            if (!NeedsStats(item))
            {
                return;
            }

            GearStats(item);
        }

        private static bool NeedsStats(ItemDef item)
        {
            return ItemKind.IsGear(item.Kind) && item.Kind != ItemKind.Quiver;
        }

        private static void GearStats(ItemDef item)
        {
            if (item.Kind == ItemKind.Armor || item.Kind == ItemKind.Shield)
            {
                Positive(item.Key, "defense", item.Defense);
                return;
            }

            WeaponStats(item);
        }

        private static void WeaponStats(ItemDef item)
        {
            if (WeaponType.UsesMagic(item.WeaponType))
            {
                Positive(item.Key, "spellDamage", item.SpellDamage);
                return;
            }

            Physical(item);
        }

        private static void Physical(ItemDef item)
        {
            Positive(item.Key, "attackMin", item.AttackMin);
            Positive(item.Key, "attackMax", item.AttackMax);
            if (item.AttackMin > item.AttackMax)
            {
                throw JsonText.Fail(item.Key + " attackMin is above attackMax.");
            }
        }

        private static void Positive(string key, string field, int value)
        {
            if (value > 0)
            {
                return;
            }

            throw JsonText.Fail(key + " " + field + " must be non-zero.");
        }
    }
}
