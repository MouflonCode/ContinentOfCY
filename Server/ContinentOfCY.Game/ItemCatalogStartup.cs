using ContinentOfCY.Shared.Inventory;

namespace ContinentOfCY.Game;

public static class ItemCatalogStartup
{
    public static void Load()
    {
        try
        {
            ItemCatalog.Load(Read(ItemCatalogPath.Items()), Read(ItemCatalogPath.Pools()));
        }
        catch (Exception ex) when (ex is ItemCatalogException or IOException)
        {
            Console.WriteLine(ex.Message);
            Environment.Exit(1);
            throw;
        }
    }

    private static string Read(string path)
    {
        if (!File.Exists(path))
        {
            throw new ItemCatalogException("Item catalog file was not found: " + path);
        }

        return File.ReadAllText(path);
    }
}
