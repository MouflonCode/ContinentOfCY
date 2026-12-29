namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemKindNames
    {
        public static byte Parse(string name)
        {
            if (TryParse(name, out var kind))
            {
                return kind;
            }

            throw JsonText.Fail("Unknown item kind " + name + ".");
        }

        public static bool TryParse(string name, out byte kind)
        {
            kind = 0;
            if (name == "weapon") kind = ItemKind.Weapon;
            else if (name == "armor") kind = ItemKind.Armor;
            else if (name == "shield") kind = ItemKind.Shield;
            else if (name == "potion") kind = ItemKind.Potion;
            else if (name == "jewel") kind = ItemKind.Jewel;
            else if (name == "arrow") kind = ItemKind.Arrow;
            else if (name == "quiver") kind = ItemKind.Quiver;
            return kind != 0;
        }

        public static string Name(byte kind)
        {
            if (kind == ItemKind.Weapon) return "weapon";
            if (kind == ItemKind.Armor) return "armor";
            if (kind == ItemKind.Shield) return "shield";
            if (kind == ItemKind.Potion) return "potion";
            if (kind == ItemKind.Jewel) return "jewel";
            if (kind == ItemKind.Arrow) return "arrow";
            if (kind == ItemKind.Quiver) return "quiver";
            return string.Empty;
        }
    }
}
