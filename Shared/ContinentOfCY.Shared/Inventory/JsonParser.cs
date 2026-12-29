namespace ContinentOfCY.Shared.Inventory
{
    public static class JsonParser
    {
        public static JsonNode Parse(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw JsonText.Fail("JSON text was empty.");
            }

            var reader = new JsonText(text);
            var node = ReadValue(reader);
            reader.SkipSpace();
            if (!reader.Done)
            {
                throw JsonText.Fail("JSON text has trailing data.");
            }

            return node;
        }

        internal static JsonNode ReadValue(JsonText text)
        {
            text.SkipSpace();
            return ReadStart(text, text.Peek());
        }

        private static JsonNode ReadStart(JsonText text, char start)
        {
            if (start == '{')
            {
                return JsonObjectRead.Read(text);
            }

            if (start == '[')
            {
                return JsonArrayRead.Read(text);
            }

            if (start == '"')
            {
                return new JsonNode { Kind = JsonKind.String, Text = JsonString.Read(text) };
            }

            return NumberOrLiteral(text, start);
        }

        private static JsonNode NumberOrLiteral(JsonText text, char start)
        {
            if (JsonNumber.Starts(start))
            {
                return new JsonNode { Kind = JsonKind.Number, Number = JsonNumber.Read(text) };
            }

            return JsonLiteral.Read(text);
        }
    }
}
