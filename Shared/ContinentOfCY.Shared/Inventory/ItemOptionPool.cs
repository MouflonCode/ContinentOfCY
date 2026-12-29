namespace ContinentOfCY.Shared.Inventory
{
    public sealed class ItemOptionPool
    {
        public string Key { get; set; } = string.Empty;
        public int MaxDropOptions { get; set; }
        public int MaxOptions { get; set; }
        public string Skill { get; set; } = string.Empty;
        public ItemOptionDef[] Options { get; set; } = new ItemOptionDef[0];

        public bool TryOption(string key, out ItemOptionDef option)
        {
            for (var i = 0; i < Options.Length; i++)
            {
                if (Options[i].Key != key)
                {
                    continue;
                }

                option = Options[i];
                return true;
            }

            option = null!;
            return false;
        }
    }
}
