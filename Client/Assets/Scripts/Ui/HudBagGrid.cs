using ContinentOfCY.Shared.Inventory;
using UnityEngine.UIElements;

public sealed class HudBagGrid
{
    private readonly VisualElement _grid;
    private readonly VisualElement _items;
    private readonly HudBagDrag _drag;
    private readonly HudBagMarks _marks;
    private HudBagTip _tip;
    private InventoryBag _bag;

    public HudBagGrid(VisualElement grid)
    {
        _grid = grid;
        _items = FindItems(grid);
        _marks = new HudBagMarks(grid);
        _drag = new HudBagDrag(this);
        Fill();
        _drag.Bind(_grid);
    }

    public VisualElement Grid => _grid;
    public VisualElement Items => _items;
    public InventoryBag Bag => _bag;
    public bool Dragging => _drag.Dragging;
    public HudBagDrag Drag => _drag;

    public void Bind(InventoryBag bag)
    {
        _bag = bag;
        Paint();
    }

    public void BindTip(VisualElement root)
    {
        _tip = new HudBagTip(this, root);
    }

    public void HideTip()
    {
        if (_tip != null)
        {
            _tip.Hide();
        }
    }

    public void Paint()
    {
        HideTip();
        _marks.Clear();
        _items.Clear();
        if (_bag == null)
        {
            return;
        }

        for (var i = 0; i < _bag.Count; i++)
        {
            AddItem(_bag[i]);
        }
    }

    public bool TryItem(VisualElement target, out BagItem item, out ItemDef def)
    {
        item = null;
        def = null;
        var view = ItemView(target);
        if (!HasItem(view))
        {
            return false;
        }

        var instanceId = (int)view.userData;
        return _bag.TryGet(instanceId, out item) && ItemCatalog.TryGet(item.Key, out def);
    }

    public VisualElement ViewOf(int instanceId)
    {
        for (var i = 0; i < _items.childCount; i++)
        {
            if (_items[i].userData is int id && id == instanceId)
            {
                return _items[i];
            }
        }

        return null;
    }

    public void Preview(VisualElement view, ItemDef def, bool fits)
    {
        if (view == null)
        {
            return;
        }

        var x = HudBagMetrics.CellX(view);
        var y = HudBagMetrics.CellY(view);
        _marks.Show(x, y, def, fits);
    }

    public void ClearPreview()
    {
        _marks.Clear();
    }

    private void Fill()
    {
        if (_grid == null)
        {
            return;
        }

        AddMissingSlots();
        AttachItems();
    }

    private void AddMissingSlots()
    {
        while (SlotCount() < InventoryLimits.SlotCount)
        {
            _grid.Insert(SlotCount(), MakeSlot());
        }
    }

    private void AttachItems()
    {
        if (_items.parent != _grid)
        {
            _grid.Add(_items);
            return;
        }

        _items.BringToFront();
    }

    private int SlotCount()
    {
        var count = 0;
        for (var i = 0; i < _grid.childCount; i++)
        {
            if (_grid[i].ClassListContains("bag-slot"))
            {
                count++;
            }
        }

        return count;
    }

    private void AddItem(BagItem item)
    {
        if (!ItemCatalog.TryGet(item.Key, out var def))
        {
            return;
        }

        _items.Add(HudBagItemView.Make(item, def));
    }

    private bool HasItem(VisualElement view)
    {
        return view != null && _bag != null && view.userData is int;
    }

    private VisualElement ItemView(VisualElement target)
    {
        var node = target;
        while (node != null && node != _grid)
        {
            if (node.ClassListContains("bag-item"))
            {
                return node;
            }

            node = node.parent;
        }

        return null;
    }

    private static VisualElement FindItems(VisualElement grid)
    {
        var items = grid != null ? grid.Q("bag-items") : null;
        return items ?? MakeItems();
    }

    private static VisualElement MakeItems()
    {
        var items = new VisualElement();
        items.name = "bag-items";
        items.AddToClassList("bag-items");
        items.pickingMode = PickingMode.Ignore;
        return items;
    }

    private static VisualElement MakeSlot()
    {
        var slot = new VisualElement();
        slot.AddToClassList("bag-slot");
        slot.pickingMode = PickingMode.Ignore;
        return slot;
    }
}
