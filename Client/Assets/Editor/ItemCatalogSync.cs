using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ItemCatalogSync
{
    static ItemCatalogSync()
    {
        CopyAll();
    }

    [MenuItem("Continent Of CY/Sync Item Catalog")]
    public static void CopyAll()
    {
        Copy("items.json");
        Copy("item_option_pools.json");
    }

    private static void Copy(string fileName)
    {
        var source = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "Shared", fileName));
        if (!File.Exists(source))
        {
            return;
        }

        var folder = Path.Combine(Application.dataPath, "StreamingAssets");
        Directory.CreateDirectory(folder);
        File.Copy(source, Path.Combine(folder, fileName), true);
    }
}
