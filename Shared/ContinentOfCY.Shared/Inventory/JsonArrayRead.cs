using System.Collections.Generic;

namespace ContinentOfCY.Shared.Inventory
{
    internal static class JsonArrayRead
    {
        public static JsonNode Read(JsonText text)
        {
            text.Expect('[');
            var node = new JsonNode { Kind = JsonKind.Array };
            if (JsonSeq.Closed(text, ']'))
            {
                return node;
            }

            ReadItems(text, node.Items);
            text.Expect(']');
            return node;
        }

        private static void ReadItems(JsonText text, List<JsonNode> items)
        {
            do
            {
                items.Add(JsonParser.ReadValue(text));
            }
            while (JsonSeq.Comma(text));
        }
    }
}
