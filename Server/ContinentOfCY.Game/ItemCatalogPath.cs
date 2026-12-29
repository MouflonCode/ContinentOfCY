using ContinentOfCY.Persistence;

namespace ContinentOfCY.Game;

public static class ItemCatalogPath
{
    public static string Items()
    {
        return Resolve("ITEM_CATALOG", "items.json");
    }

    public static string Pools()
    {
        return Resolve("ITEM_OPTION_POOLS", "item_option_pools.json");
    }

    public static string Resolve(string envName, string fileName)
    {
        var configured = Env.Get(envName, string.Empty);
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        var beside = Path.Combine(AppContext.BaseDirectory, fileName);
        return File.Exists(beside) ? beside : Walk(fileName);
    }

    private static string Walk(string fileName)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            var candidate = Path.Combine(dir.FullName, "Shared", fileName);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            dir = dir.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, fileName);
    }
}
