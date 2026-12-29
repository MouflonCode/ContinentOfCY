using ContinentOfCY.Shared.Inventory;

namespace ContinentOfCY.Game.Tests;

public static class ItemCatalogFixture
{
    private static readonly object Gate = new object();
    private static bool _loaded;

    public static void EnsureLoaded()
    {
        lock (Gate)
        {
            if (_loaded)
            {
                return;
            }

            ItemCatalog.Load(Read("items.json"), Read("item_option_pools.json"));
            _loaded = true;
        }
    }

    public static string Read(string fileName)
    {
        return File.ReadAllText(Path.Combine(AppContext.BaseDirectory, fileName));
    }
}
