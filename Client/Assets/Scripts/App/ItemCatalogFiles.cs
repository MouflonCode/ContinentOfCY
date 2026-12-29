using System.IO;
using ContinentOfCY.Shared.Inventory;
using UnityEngine;

public static class ItemCatalogFiles
{
    public static void Load()
    {
        ItemCatalog.Load(Read("items.json"), Read("item_option_pools.json"));
    }

    private static string Read(string fileName)
    {
        var path = PathFor(fileName);
        if (!File.Exists(path))
        {
            throw new ItemCatalogException("Item catalog file was not found: " + path);
        }

        return File.ReadAllText(path);
    }

    private static string PathFor(string fileName)
    {
#if UNITY_EDITOR
        return EditorPath(fileName);
#else
        return Path.Combine(Application.streamingAssetsPath, fileName);
#endif
    }

#if UNITY_EDITOR
    private static string EditorPath(string fileName)
    {
        var shared = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "Shared", fileName));
        return File.Exists(shared) ? shared : Path.Combine(Application.streamingAssetsPath, fileName);
    }
#endif
}
