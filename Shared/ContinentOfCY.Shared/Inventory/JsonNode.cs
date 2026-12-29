using System.Collections.Generic;

namespace ContinentOfCY.Shared.Inventory
{
    public sealed class JsonNode
    {
        public JsonKind Kind { get; set; }
        public string Text { get; set; } = string.Empty;
        public int Number { get; set; }
        public bool Flag { get; set; }
        public Dictionary<string, JsonNode> Fields { get; set; } = new Dictionary<string, JsonNode>();
        public List<JsonNode> Items { get; set; } = new List<JsonNode>();
    }
}
