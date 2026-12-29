namespace ContinentOfCY.Shared.Inventory
{
    internal static class ItemDefRead
    {
        public static ItemDef Read(string key, JsonNode node)
        {
            JsonNeed.Object(node, key);
            var item = Fill(key, node);
            ItemDefValidate.Run(item);
            return item;
        }

        private static ItemDef Fill(string key, JsonNode node)
        {
            var item = Core(key, node);
            item.WeaponType = JsonNeed.OptionalText(node, "weaponType");
            item.AttackMin = JsonNeed.Number(node, "attackMin");
            item.AttackMax = JsonNeed.Number(node, "attackMax");
            item.SpellDamage = JsonNeed.Number(node, "spellDamage");
            item.Defense = JsonNeed.Number(node, "defense");
            return item;
        }

        private static ItemDef Core(string key, JsonNode node)
        {
            return new ItemDef
            {
                Key = key,
                Name = JsonNeed.Text(node, "name"),
                Kind = ItemKindNames.Parse(JsonNeed.Text(node, "kind")),
                Width = JsonNeed.Number(node, "width"),
                Height = JsonNeed.Number(node, "height"),
                Stackable = JsonNeed.Flag(node, "stackable"),
                MaxStack = JsonNeed.Number(node, "maxStack"),
                EquipSlot = ItemSlotNames.Parse(JsonNeed.Text(node, "slot")),
                Hands = ItemHandsNames.Parse(JsonNeed.Text(node, "hands")),
                Classes = ItemClassNames.ParseList(node),
                StoresInQuiver = JsonNeed.Flag(node, "storesInQuiver"),
                NeedsEquippedBow = JsonNeed.Flag(node, "needsEquippedBow"),
                PairsWithQuiver = JsonNeed.Flag(node, "pairsWithQuiver"),
                HoldCount = JsonNeed.Number(node, "holdCount")
            };
        }
    }
}
