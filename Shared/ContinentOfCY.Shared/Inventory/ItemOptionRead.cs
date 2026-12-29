namespace ContinentOfCY.Shared.Inventory
{
    internal static class ItemOptionRead
    {
        public static ItemOptionDef Read(JsonNode node)
        {
            JsonNeed.Object(node, "option");
            var option = new ItemOptionDef
            {
                Key = JsonNeed.Text(node, "key"),
                Stat = JsonNeed.Text(node, "stat"),
                Value = JsonNeed.Number(node, "value")
            };
            if (!ItemOptionStat.IsKnown(option.Stat))
            {
                throw JsonText.Fail("Unknown option stat " + option.Stat + ".");
            }

            return option;
        }
    }
}
