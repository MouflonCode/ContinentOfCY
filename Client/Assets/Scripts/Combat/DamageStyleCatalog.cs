using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Continent Of CY/Damage Style Catalog", fileName = "DamageStyleCatalog")]
public sealed class DamageStyleCatalog : ScriptableObject
{
    private const string ResourcePath = "CombatText/DamageStyleCatalog";

    [SerializeField] private List<DamageStyleEntry> _entries = new List<DamageStyleEntry>();
    private readonly Dictionary<DamageType, DamageStyleSO> _styles = new Dictionary<DamageType, DamageStyleSO>();

    public static DamageStyleCatalog LoadOrCreate()
    {
        var loaded = Resources.Load<DamageStyleCatalog>(ResourcePath);
        if (loaded != null)
        {
            loaded.Build();
            return loaded;
        }

        return CreateFallback();
    }

    public void Build()
    {
        _styles.Clear();
        AddEntries();
        FillMissing();
    }

    public bool TryGet(DamageType type, out DamageStyleSO style)
    {
        if (_styles.Count == 0)
        {
            Build();
        }

        return _styles.TryGetValue(type, out style);
    }

    private void AddEntries()
    {
        for (var i = 0; i < _entries.Count; i++)
        {
            AddEntry(_entries[i]);
        }
    }

    private void AddEntry(DamageStyleEntry entry)
    {
        if (entry == null || entry.Style == null)
        {
            return;
        }

        entry.Style.CacheText();
        _styles[entry.Type] = entry.Style;
    }

    private void FillMissing()
    {
        foreach (DamageType type in Enum.GetValues(typeof(DamageType)))
        {
            FillMissing(type);
        }
    }

    private void FillMissing(DamageType type)
    {
        if (_styles.ContainsKey(type))
        {
            return;
        }

        _styles[type] = DamageStyleDefaults.Create(type);
    }

    private static DamageStyleCatalog CreateFallback()
    {
        var catalog = CreateInstance<DamageStyleCatalog>();
        catalog.Build();
        return catalog;
    }
}
