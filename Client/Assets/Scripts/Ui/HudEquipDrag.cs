using ContinentOfCY.Shared.Inventory;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class HudEquipDrag
{
    private readonly HudEquipSlots _slots;
    private readonly HudBagGrid _grid;
    private VisualElement _ghost;
    private BagItem _item;
    private ItemDef _def;
    private byte _slot;
    private int _pointer = -1;
    private bool _dragging;
    private bool _fits;
    private int _dropX;
    private int _dropY;

    public HudEquipDrag(HudEquipSlots slots, HudBagGrid grid)
    {
        _slots = slots;
        _grid = grid;
        Bind();
    }

    public bool Dragging => _dragging;

    private void Bind()
    {
        for (byte slot = 0; slot < ContinentOfCY.Shared.Equipment.EquipmentSlot.Count; slot++)
        {
            BindSlot(_slots.View(slot));
        }
    }

    private void BindSlot(VisualElement view)
    {
        if (view == null)
        {
            return;
        }

        view.RegisterCallback<PointerDownEvent>(OnDown);
        view.RegisterCallback<PointerMoveEvent>(OnMove);
        view.RegisterCallback<PointerUpEvent>(OnUp);
        view.RegisterCallback<PointerCaptureOutEvent>(OnLost);
    }

    private void OnDown(PointerDownEvent evt)
    {
        if (evt.button != 0 || !_slots.TryWorn(evt.position, out _slot, out _item))
        {
            return;
        }

        if (!ItemCatalog.TryGet(_item.Key, out _def))
        {
            return;
        }

        Start(evt);
    }

    private void OnMove(PointerMoveEvent evt)
    {
        if (!_dragging || evt.pointerId != _pointer)
        {
            return;
        }

        Preview(evt.position);
        evt.StopPropagation();
    }

    private void OnUp(PointerUpEvent evt)
    {
        Drop(evt.pointerId, evt.position);
    }

    private void OnLost(PointerCaptureOutEvent evt)
    {
        Cancel(evt.pointerId);
    }

    private void Start(PointerDownEvent evt)
    {
        _dragging = true;
        _pointer = evt.pointerId;
        _ghost = HudEquipPaintGhost();
        _grid.Items.Add(_ghost);
        _slots.View(_slot).CapturePointer(_pointer);
        _grid.HideTip();
        Preview(evt.position);
        evt.StopPropagation();
    }

    private VisualElement HudEquipPaintGhost()
    {
        var view = HudBagItemView.Make(_item, _def);
        view.AddToClassList("bag-item-drag");
        view.pickingMode = PickingMode.Ignore;
        return view;
    }

    private void Preview(Vector2 position)
    {
        PlaceGhost(position);
        if (!GrabCell(position, out _dropX, out _dropY))
        {
            _fits = false;
            _grid.ClearPreview();
            return;
        }

        _fits = ItemEquipMove.CanUnequipAt(_grid.Bag, _slots.Wear, _slot, ItemEquipDrop.At(_dropX, _dropY));
        HudBagItemView.PlaceAt(_ghost, _dropX, _dropY, _def);
        _grid.Preview(_ghost, _def, _fits);
    }

    private void PlaceGhost(Vector2 panel)
    {
        if (_ghost == null || _grid.Grid == null)
        {
            return;
        }

        var local = _grid.Grid.WorldToLocal(panel);
        _ghost.style.left = local.x;
        _ghost.style.top = local.y;
    }

    private void Drop(int pointer, Vector2 position)
    {
        if (!_dragging || pointer != _pointer)
        {
            return;
        }

        Preview(position);
        Commit();
        Finish(pointer);
    }

    private void Commit()
    {
        if (_fits && ItemEquipMove.TryUnequipAt(_grid.Bag, _slots.Wear, _slot, ItemEquipDrop.At(_dropX, _dropY)))
        {
            _grid.Paint();
            _slots.Paint();
            HudInventoryView.NotifyWear();
            return;
        }

        _slots.Paint();
    }

    private void Cancel(int pointer)
    {
        if (_dragging && pointer == _pointer)
        {
            Finish(pointer);
        }
    }

    private void Finish(int pointer)
    {
        var view = _slots.View(_slot);
        if (view != null && view.HasPointerCapture(pointer))
        {
            view.ReleasePointer(pointer);
        }

        if (_ghost != null)
        {
            _ghost.RemoveFromHierarchy();
        }

        _grid.ClearPreview();
        _dragging = false;
        _pointer = -1;
        _fits = false;
        _ghost = null;
        _item = null;
        _def = null;
    }

    private bool GrabCell(Vector2 panel, out int x, out int y)
    {
        x = 0;
        y = 0;
        if (_grid.Grid == null)
        {
            return false;
        }

        var local = _grid.Grid.WorldToLocal(panel);
        return HudBagMetrics.CellAt(local, out x, out y);
    }
}
