namespace ContinentOfCY.Shared.Inventory
{
    public static class ItemClassNames
    {
        public static ushort ParseList(JsonNode node)
        {
            var list = JsonNeed.Field(node, "classes");
            if (list.Kind != JsonKind.Array || list.Items.Count == 0)
            {
                throw JsonText.Fail("classes must be a non-empty array.");
            }

            return Combine(list);
        }

        private static ushort Combine(JsonNode list)
        {
            ushort mask = 0;
            for (var i = 0; i < list.Items.Count; i++)
            {
                mask |= ParseOne(list.Items[i]);
            }

            return mask;
        }

        private static ushort ParseOne(JsonNode node)
        {
            if (node.Kind != JsonKind.String)
            {
                throw JsonText.Fail("class names must be strings.");
            }

            return ParseName(node.Text);
        }

        private static ushort ParseName(string name)
        {
            if (name == "knight") return ItemClass.Knight;
            if (name == "wizard") return ItemClass.Wizard;
            if (name == "ranger") return ItemClass.Ranger;
            if (name == "mageBlade") return ItemClass.MageBlade;
            throw JsonText.Fail("Unknown item class " + name + ".");
        }
    }
}
