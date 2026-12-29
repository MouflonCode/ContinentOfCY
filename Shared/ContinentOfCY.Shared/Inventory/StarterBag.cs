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
            bag.Add(ItemId.PlaceholderSword, 1);
            bag.Add(ItemId.PlaceholderShield, 1);
            bag.Add(ItemId.PlaceholderHelmet, 1);
            bag.Add(ItemId.PlaceholderArmor, 1);
            bag.Add(ItemId.PlaceholderGloves, 1);
            bag.Add(ItemId.PlaceholderBoots, 1);
            bag.Add(ItemId.PlaceholderBow, 1);
            bag.Add(ItemId.SmallHealingPotion, 50);
            bag.Add(ItemId.SmallManaPotion, 30);
            bag.Add(ItemId.JewelOfBless, 3);
            bag.Add(ItemId.Arrows, 120);
        }
    }
}
