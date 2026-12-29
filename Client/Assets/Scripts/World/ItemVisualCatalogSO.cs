using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Continent Of CY/Item Visual Catalog", fileName = "ItemVisualCatalog")]
public sealed class ItemVisualCatalogSO : ScriptableObject
{
    private const string ResourcePath = "ItemVisualCatalog";

    public List<ItemVisualEntry> Entries = new List<ItemVisualEntry>();
    private readonly Dictionary<string, ItemVisualEntry> _lookup = new Dictionary<string, ItemVisualEntry>();

    public static ItemVisualCatalogSO LoadOrCreate()
    {
        var loaded = Resources.Load<ItemVisualCatalogSO>(ResourcePath);
        if (loaded != null)
        {
            loaded.Build();
            return loaded;
        }

        return CreateFallback();
    }

    public void Build()
    {
        _lookup.Clear();
        EnsureEntries();
        AddEntries();
    }

    public bool TryGet(string itemKey, out ItemVisualEntry entry)
    {
        if (_lookup.Count == 0)
        {
            Build();
        }

        if (string.IsNullOrEmpty(itemKey))
        {
            entry = null;
            return false;
        }

        return _lookup.TryGetValue(itemKey, out entry);
    }

    public VisualMaskFlags MaskFor(string itemKey)
    {
        return TryGet(itemKey, out var entry) ? entry.Mask : VisualMaskFlags.None;
    }

    public bool IsTwoHanded(string itemKey)
    {
        return TryGet(itemKey, out var entry) && entry.TwoHanded;
    }

    private void EnsureEntries()
    {
        if (Entries == null)
        {
            Entries = new List<ItemVisualEntry>();
        }

        if (Entries.Count == 0)
        {
            Entries.AddRange(ItemVisualDefaults.Create());
        }

        ItemVisualFromItems.Merge(Entries);
    }

    private void AddEntries()
    {
        for (var i = 0; i < Entries.Count; i++)
        {
            AddEntry(Entries[i]);
        }
    }

    private void AddEntry(ItemVisualEntry entry)
    {
        if (entry == null || string.IsNullOrEmpty(entry.ItemKey))
        {
            return;
        }

        _lookup[entry.ItemKey] = entry;
    }

    private static ItemVisualCatalogSO CreateFallback()
    {
        var catalog = CreateInstance<ItemVisualCatalogSO>();
        catalog.Build();
        return catalog;
    }
}
