using ContinentOfCY.Shared.Inventory;

public static class HudBagTipOptions
{
    public static string Lines(BagItem item)
    {
        var text = Skill(item);
        var keys = item.OptionKeys ?? new string[0];
        for (var i = 0; i < keys.Length; i++)
        {
            text += Option(item, keys[i]);
        }

        return text;
    }

    private static string Skill(BagItem item)
    {
        return string.IsNullOrEmpty(item.Skill) ? string.Empty : "\nSkill " + item.Skill;
    }

    private static string Option(BagItem item, string key)
    {
        if (!ItemCatalog.TryPool(item.Key, out var pool) || !pool.TryOption(key, out var option))
        {
            return "\n" + key;
        }

        return "\n" + option.Key + " +" + option.Value + " " + option.Stat;
    }
}
