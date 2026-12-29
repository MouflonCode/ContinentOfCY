using ContinentOfCY.Shared.Equipment;

namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemCatalog
    {
        private static readonly ItemDef[] Items =
        {
            new ItemDef
            {
                Id = ItemId.PlaceholderSword,
                Name = "Placeholder Sword",
                Kind = ItemKind.Weapon,
                Width = 1,
                Height = 3,
                MaxStack = InventoryLimits.Single,
                VisualId = ItemId.PlaceholderSword,
                EquipSlot = EquipmentSlot.MainHand
            },
            new ItemDef
            {
                Id = ItemId.PlaceholderBow,
                Name = "Placeholder Bow",
                Kind = ItemKind.Weapon,
                Width = 2,
                Height = 3,
                MaxStack = InventoryLimits.Single,
                VisualId = ItemId.PlaceholderBow,
                EquipSlot = EquipmentSlot.MainHand
            },
            new ItemDef
            {
                Id = ItemId.PlaceholderHelmet,
                Name = "Placeholder Helmet",
                Kind = ItemKind.Armor,
                Width = 2,
                Height = 2,
                MaxStack = InventoryLimits.Single,
                VisualId = ItemId.PlaceholderHelmet,
                EquipSlot = EquipmentSlot.Head
            },
            new ItemDef
            {
                Id = ItemId.PlaceholderArmor,
                Name = "Placeholder Armor",
                Kind = ItemKind.Armor,
                Width = 2,
                Height = 3,
                MaxStack = InventoryLimits.Single,
                VisualId = ItemId.PlaceholderArmor,
                EquipSlot = EquipmentSlot.Armor
            },
            new ItemDef
            {
                Id = ItemId.PlaceholderGloves,
                Name = "Placeholder Gloves",
                Kind = ItemKind.Armor,
                Width = 2,
                Height = 2,
                MaxStack = InventoryLimits.Single,
                VisualId = ItemId.PlaceholderGloves,
                EquipSlot = EquipmentSlot.Gloves
            },
            new ItemDef
            {
                Id = ItemId.PlaceholderBoots,
                Name = "Placeholder Boots",
                Kind = ItemKind.Armor,
                Width = 2,
                Height = 2,
                MaxStack = InventoryLimits.Single,
                VisualId = ItemId.PlaceholderBoots,
                EquipSlot = EquipmentSlot.Boots
            },
            new ItemDef
            {
                Id = ItemId.PlaceholderShield,
                Name = "Placeholder Shield",
                Kind = ItemKind.Shield,
                Width = 2,
                Height = 2,
                MaxStack = InventoryLimits.Single,
                VisualId = ItemId.PlaceholderShield,
                EquipSlot = EquipmentSlot.OffHand
            },
            Stack(ItemId.SmallHealingPotion, "Small Healing Potion", ItemKind.Potion),
            Stack(ItemId.SmallManaPotion, "Small Mana Potion", ItemKind.Potion),
            Stack(ItemId.JewelOfBless, "Jewel of Bless", ItemKind.Jewel),
            Stack(ItemId.Arrows, "Arrows", ItemKind.Arrow)
        };

        public static bool IsKnown(int itemId)
        {
            return TryGet(itemId, out _);
        }

        public static bool TryGet(int itemId, out ItemDef item)
        {
            for (var i = 0; i < Items.Length; i++)
            {
                if (Items[i].Id != itemId)
                {
                    continue;
                }

                item = Items[i];
                return true;
            }

            item = null!;
            return false;
        }

        public static int MaxStack(int itemId)
        {
            return TryGet(itemId, out var item) ? item.MaxStack : 0;
        }

        public static bool Stackable(int itemId)
        {
            return TryGet(itemId, out var item) && item.Stackable;
        }

        private static ItemDef Stack(int id, string name, byte kind)
        {
            return new ItemDef
            {
                Id = id,
                Name = name,
                Kind = kind,
                Width = 1,
                Height = 1,
                Stackable = true,
                MaxStack = InventoryLimits.MaxStack
            };
        }
    }
}
