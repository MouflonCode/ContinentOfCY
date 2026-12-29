using UnityEngine;

public static class ItemPrefabLookup
{
    public static bool TryGet(string itemKey, out GameObject prefab)
    {
        prefab = null;
        if (string.IsNullOrEmpty(itemKey))
        {
            return false;
        }

        var catalog = ItemVisualCatalogSO.LoadOrCreate();
        if (!catalog.TryGet(itemKey, out var entry) || entry.Prefab == null)
        {
            return false;
        }

        prefab = entry.Prefab;
        return true;
    }
}
