using System.Collections.Generic;
using UnityEngine;

public sealed class InventoryModelPool
{
    private readonly Dictionary<int, Entry> _live = new Dictionary<int, Entry>();
    private readonly List<int> _stale = new List<int>();
    private readonly Transform _root;

    public InventoryModelPool(Transform root)
    {
        _root = root;
    }

    public GameObject Ensure(int instanceId, string itemKey)
    {
        if (_live.TryGetValue(instanceId, out var entry) && entry.Key == itemKey)
        {
            entry.Visual.SetActive(true);
            return entry.Visual;
        }

        Release(instanceId);
        return Spawn(instanceId, itemKey);
    }

    public void Keep(HashSet<int> liveIds)
    {
        CollectStale(liveIds);
        for (var i = 0; i < _stale.Count; i++)
        {
            Release(_stale[i]);
        }
    }

    public void HideAll()
    {
        foreach (var entry in _live.Values)
        {
            entry.Visual.SetActive(false);
        }
    }

    private GameObject Spawn(int instanceId, string itemKey)
    {
        if (!ItemPrefabLookup.TryGet(itemKey, out var prefab))
        {
            return null;
        }

        var visual = Object.Instantiate(prefab, _root);
        visual.name = "InventoryModel";
        SetLayer(visual);
        StripColliders(visual);
        _live[instanceId] = new Entry { Key = itemKey, Visual = visual };
        return visual;
    }

    private void Release(int instanceId)
    {
        if (!_live.TryGetValue(instanceId, out var entry))
        {
            return;
        }

        RuntimeDestroy.Retire(entry.Visual);
        _live.Remove(instanceId);
    }

    private void CollectStale(HashSet<int> liveIds)
    {
        _stale.Clear();
        foreach (var id in _live.Keys)
        {
            if (!liveIds.Contains(id))
            {
                _stale.Add(id);
            }
        }
    }

    private static void SetLayer(GameObject root)
    {
        root.layer = InventoryModelRig.Layer;
        for (var i = 0; i < root.transform.childCount; i++)
        {
            SetLayer(root.transform.GetChild(i).gameObject);
        }
    }

    private static void StripColliders(GameObject visual)
    {
        var colliders = visual.GetComponentsInChildren<Collider>();
        for (var i = 0; i < colliders.Length; i++)
        {
            RuntimeDestroy.Kill(colliders[i]);
        }
    }

    private sealed class Entry
    {
        public string Key;
        public GameObject Visual;
    }
}
