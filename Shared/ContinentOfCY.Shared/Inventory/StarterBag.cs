namespace ContinentOfCY.Shared.Inventory
{
    public static class StarterBag
    {
        public static InventoryBag Create()
        {
            var bag = new InventoryBag();
            Fill(bag);
            return bag;
        }

        public static void Fill(InventoryBag bag)
        {
            bag.Add(ItemKey.PlaceholderSword, 1);
            bag.Add(ItemKey.PlaceholderSword, 1);
            bag.Add(ItemKey.PlaceholderShield, 1);
            bag.Add(ItemKey.PlaceholderHelmet, 1);
            bag.Add(ItemKey.PlaceholderArmor, 1);
            bag.Add(ItemKey.PlaceholderGloves, 1);
            bag.Add(ItemKey.PlaceholderBoots, 1);
            bag.Add(ItemKey.PlaceholderBow, 1);
            bag.Add(ItemKey.TraineeBow, 1);
            bag.Add(ItemKey.Quiver, 1);
            bag.Add(ItemKey.SmallHealingPotion, 50);
            bag.Add(ItemKey.SmallManaPotion, 30);
            bag.Add(ItemKey.JewelOfBless, 3);
            bag.Add(ItemKey.BasicArrow, 120);
        }
    }
}
