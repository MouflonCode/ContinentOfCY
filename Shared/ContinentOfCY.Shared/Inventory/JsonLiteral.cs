namespace ContinentOfCY.Shared.Inventory
{
    internal static class JsonLiteral
    {
        public static JsonNode Read(JsonText text)
        {
            if (Match(text, "true"))
            {
                return Bool(true);
            }

            if (Match(text, "false"))
            {
                return Bool(false);
            }

            if (Match(text, "null"))
            {
                return new JsonNode { Kind = JsonKind.Null };
            }

            throw JsonText.Fail("JSON value is invalid.");
        }

        private static JsonNode Bool(bool flag)
        {
            return new JsonNode { Kind = JsonKind.Bool, Flag = flag };
        }

        private static bool Match(JsonText text, string word)
        {
            for (var i = 0; i < word.Length; i++)
            {
                if (text.Peek() != word[i])
                {
                    return false;
                }

                text.Take();
            }

            return true;
        }
    }
}
