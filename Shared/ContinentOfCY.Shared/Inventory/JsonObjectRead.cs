using System.Collections.Generic;

namespace ContinentOfCY.Shared.Inventory
{
    internal static class JsonObjectRead
    {
        public static JsonNode Read(JsonText text)
        {
            text.Expect('{');
            var node = new JsonNode { Kind = JsonKind.Object };
            if (JsonSeq.Closed(text, '}'))
            {
                return node;
            }

            ReadFields(text, node.Fields);
            text.Expect('}');
            return node;
        }

        private static void ReadFields(JsonText text, Dictionary<string, JsonNode> fields)
        {
            do
            {
                AddField(text, fields);
            }
            while (JsonSeq.Comma(text));
        }

        private static void AddField(JsonText text, Dictionary<string, JsonNode> fields)
        {
            text.SkipSpace();
            var key = JsonString.Read(text);
            if (fields.ContainsKey(key))
            {
                throw JsonText.Fail("JSON object has a duplicate key.");
            }

            text.Expect(':');
            fields[key] = JsonParser.ReadValue(text);
        }
    }
}
