using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class InventoryModelStage : MonoBehaviour
{
    private readonly InventoryModelRig _rig = new InventoryModelRig();
    private readonly Dictionary<int, string> _keys = new Dictionary<int, string>();
    private readonly Dictionary<int, int> _slots = new Dictionary<int, int>();
    private readonly HashSet<int> _live = new HashSet<int>();
    private InventoryModelPool _pool;
    private Transform _root;

    public void Tick(HudInventoryView view, VisualElement ui, bool show)
    {
        Ensure();
        if (!show || view == null)
        {
            _pool.HideAll();
            return;
        }

        Sync(view);
        _rig.Render();
        InventoryModelBind.Apply(ui, _rig.Display, _slots);
    }

    private void OnDestroy()
    {
        _rig.Release();
    }

    private void Ensure()
    {
        if (_pool != null)
        {
            return;
        }

        _root = new GameObject("InventoryModelRoot").transform;
        _root.SetParent(transform, false);
        _pool = new InventoryModelPool(_root);
        _rig.Ensure(_root);
    }

    private void Sync(HudInventoryView view)
    {
        InventoryModelCollect.Fill(view, _keys);
        _slots.Clear();
        _live.Clear();
        var slot = 0;
        foreach (var pair in _keys)
        {
            slot = Place(pair.Key, pair.Value, slot);
        }

        _pool.Keep(_live);
    }

    private int Place(int instanceId, string itemKey, int slot)
    {
        if (slot >= InventoryModelAtlas.SlotCount)
        {
            return slot;
        }

        var visual = _pool.Ensure(instanceId, itemKey);
        if (visual == null)
        {
            return slot;
        }

        InventoryModelFit.Place(visual.transform, InventoryModelAtlas.CellCenter(slot));
        _slots[instanceId] = slot;
        _live.Add(instanceId);
        return slot + 1;
    }
}
