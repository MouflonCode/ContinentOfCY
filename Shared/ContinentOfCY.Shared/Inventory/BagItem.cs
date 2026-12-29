namespace ContinentOfCY.Shared.Inventory
{
    public sealed class BagItem
    {
        public int InstanceId { get; set; }
        public string Key { get; set; } = string.Empty;
        public int Count { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int ItemLevel { get; set; }
        public string[] OptionKeys { get; set; } = new string[0];
        public string Skill { get; set; } = string.Empty;
    }
}
