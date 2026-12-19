using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Continent Of CY/Character Anim Catalog", fileName = "CharacterAnimCatalog")]
public sealed class CharacterAnimCatalogSO : ScriptableObject
{
    private const string ResourcePath = "CharacterAnimCatalog";

    public List<CharacterAnimEntry> Entries = new List<CharacterAnimEntry>();
    private readonly Dictionary<string, CharacterAnimEntry> _lookup = new Dictionary<string, CharacterAnimEntry>();

    public static CharacterAnimCatalogSO LoadOrCreate()
    {
        var loaded = Resources.Load<CharacterAnimCatalogSO>(ResourcePath);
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

    public bool TryGet(string animationKey, out CharacterAnimEntry entry)
    {
        if (_lookup.Count == 0)
        {
            Build();
        }

        if (string.IsNullOrEmpty(animationKey))
        {
            entry = null;
            return false;
        }

        return _lookup.TryGetValue(animationKey, out entry);
    }

    public bool HasClip(string animationKey)
    {
        return TryGet(animationKey, out var entry) && (entry.Clip != null || !string.IsNullOrEmpty(entry.StateName));
    }

    private void EnsureEntries()
    {
        if (Entries != null && Entries.Count > 0)
        {
            return;
        }

        Entries = DefaultEntries();
    }

    private static List<CharacterAnimEntry> DefaultEntries()
    {
        return new List<CharacterAnimEntry>
        {
            Key("attack.melee"),
            Key("attack.bow"),
            Key("skill.slash"),
            Key("skill.shot"),
            Key("skill.bolt"),
            Key("skill.beam")
        };
    }

    private static CharacterAnimEntry Key(string animationKey)
    {
        return new CharacterAnimEntry { AnimationKey = animationKey, StateName = animationKey };
    }

    private void AddEntries()
    {
        for (var i = 0; i < Entries.Count; i++)
        {
            AddEntry(Entries[i]);
        }
    }

    private void AddEntry(CharacterAnimEntry entry)
    {
        if (entry == null || string.IsNullOrEmpty(entry.AnimationKey))
        {
            return;
        }

        _lookup[entry.AnimationKey] = entry;
    }

    private static CharacterAnimCatalogSO CreateFallback()
    {
        var catalog = CreateInstance<CharacterAnimCatalogSO>();
        catalog.Build();
        return catalog;
    }
}
