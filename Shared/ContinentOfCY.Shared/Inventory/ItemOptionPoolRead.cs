using System.Collections.Generic;

namespace ContinentOfCY.Shared.Inventory
{
    internal static class ItemOptionPoolRead
    {
        public static ItemOptionPool Read(string key, JsonNode node)
        {
            JsonNeed.Object(node, key);
            var pool = Fill(key, node);
            ItemOptionPoolValidate.Run(pool);
            return pool;
        }

        private static ItemOptionPool Fill(string key, JsonNode node)
        {
            return new ItemOptionPool
            {
                Key = key,
                MaxDropOptions = JsonNeed.Number(node, "maxDropOptions"),
                MaxOptions = JsonNeed.Number(node, "maxOptions"),
                Skill = JsonNeed.OptionalText(node, "skill"),
                Options = ReadOptions(JsonNeed.Field(node, "options"))
            };
        }

        private static ItemOptionDef[] ReadOptions(JsonNode node)
        {
            if (node.Kind != JsonKind.Array || node.Items.Count == 0)
            {
                throw JsonText.Fail("options must be a non-empty array.");
            }

            return Copy(node.Items);
        }

        private static ItemOptionDef[] Copy(List<JsonNode> items)
        {
            var options = new ItemOptionDef[items.Count];
            for (var i = 0; i < items.Count; i++)
            {
                options[i] = ItemOptionRead.Read(items[i]);
            }

            Unique(options);
            return options;
        }

        private static void Unique(ItemOptionDef[] options)
        {
            for (var i = 0; i < options.Length; i++)
            {
                CheckDup(options, i);
            }
        }

        private static void CheckDup(ItemOptionDef[] options, int index)
        {
            for (var i = 0; i < index; i++)
            {
                if (options[i].Key == options[index].Key)
                {
                    throw JsonText.Fail("JSON object has a duplicate key.");
                }
            }
        }
    }
}
