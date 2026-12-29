namespace ContinentOfCY.Shared.Inventory
{
    internal static class JsonNeed
    {
        public static JsonNode Object(JsonNode node, string label)
        {
            if (node == null || node.Kind != JsonKind.Object)
            {
                throw JsonText.Fail(label + " must be a JSON object.");
            }

            return node;
        }

        public static string Text(JsonNode node, string field)
        {
            var value = Field(node, field);
            if (value.Kind != JsonKind.String || string.IsNullOrEmpty(value.Text))
            {
                throw JsonText.Fail(field + " must be a non-empty string.");
            }

            return value.Text;
        }

        public static string OptionalText(JsonNode node, string field)
        {
            return node.Fields.TryGetValue(field, out var value) && value.Kind == JsonKind.String
                ? value.Text
                : string.Empty;
        }

        public static int Number(JsonNode node, string field)
        {
            var value = Field(node, field);
            if (value.Kind != JsonKind.Number)
            {
                throw JsonText.Fail(field + " must be a number.");
            }

            return value.Number;
        }

        public static bool Flag(JsonNode node, string field)
        {
            var value = Field(node, field);
            if (value.Kind != JsonKind.Bool)
            {
                throw JsonText.Fail(field + " must be a boolean.");
            }

            return value.Flag;
        }

        public static JsonNode Field(JsonNode node, string field)
        {
            if (!node.Fields.TryGetValue(field, out var value))
            {
                throw JsonText.Fail("JSON object is missing " + field + ".");
            }

            return value;
        }
    }
}
