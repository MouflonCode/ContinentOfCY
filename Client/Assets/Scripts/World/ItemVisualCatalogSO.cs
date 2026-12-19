using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Continent Of CY/Item Visual Catalog", fileName = "ItemVisualCatalog")]
public sealed class ItemVisualCatalogSO : ScriptableObject
{
    private const string ResourcePath = "ItemVisualCatalog";

    public List<ItemVisualEntry> Entries = new List<ItemVisualEntry>();
    private readonly Dictionary<int, ItemVisualEntry> _lookup = new Dictionary<int, ItemVisualEntry>();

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

    public bool TryGet(int itemId, out ItemVisualEntry entry)
    {
        if (_lookup.Count == 0)
        {
            Build();
        }

        return _lookup.TryGetValue(itemId, out entry);
    }

    public VisualMaskFlags MaskFor(int itemId)
    {
        return TryGet(itemId, out var entry) ? entry.Mask : VisualMaskFlags.None;
    }

    public bool IsTwoHanded(int itemId)
    {
        return TryGet(itemId, out var entry) && entry.TwoHanded;
    }

    private void EnsureEntries()
    {
        if (Entries != null && Entries.Count > 0)
        {
            return;
        }

        Entries = new List<ItemVisualEntry>(ItemVisualDefaults.Create());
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
        if (entry == null || entry.ItemId == 0)
        {
            return;
        }

        _lookup[entry.ItemId] = entry;
    }

    private static ItemVisualCatalogSO CreateFallback()
    {
        var catalog = CreateInstance<ItemVisualCatalogSO>();
        catalog.Build();
        return catalog;
    }
}
