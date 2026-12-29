using ContinentOfCY.Shared.Inventory;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class HudBagDrag
{
    private readonly HudBagGrid _grid;
    private HudEquipSlots _equip;
    private VisualElement _view;
    private BagItem _item;
    private ItemDef _def;
    private int _grabX;
    private int _grabY;
    private int _originX;
    private int _originY;
    private int _pointer = -1;
    private bool _dragging;
    private bool _fits;
    private byte _equipSlot;
    private bool _overEquip;

    public HudBagDrag(HudBagGrid grid)
    {
        _grid = grid;
    }

    public bool Dragging => _dragging;

    public void Bind(VisualElement grid)
    {
        if (grid == null)
        {
            return;
        }

        grid.RegisterCallback<PointerDownEvent>(OnDown);
        grid.RegisterCallback<PointerMoveEvent>(OnMove);
        grid.RegisterCallback<PointerUpEvent>(OnUp);
        grid.RegisterCallback<PointerCaptureOutEvent>(OnLost);
    }

    public void BindEquip(HudEquipSlots equip)
    {
        _equip = equip;
    }

    private void OnDown(PointerDownEvent evt)
    {
        if (evt.button != 0 || !_grid.TryItem(evt.target as VisualElement, out _item, out _def))
        {
            return;
        }

        if (!GrabCell(evt.position, out var cellX, out var cellY))
        {
            return;
        }

        _grabX = cellX - _item.X;
        _grabY = cellY - _item.Y;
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
        _view = _grid.ViewOf(_item.InstanceId);
        if (_view == null)
        {
            return;
        }

        _dragging = true;
        _pointer = evt.pointerId;
        _originX = _item.X;
        _originY = _item.Y;
        _view.AddToClassList("bag-item-drag");
        _view.BringToFront();
        _grid.HideTip();
        _grid.Grid.CapturePointer(_pointer);
        Preview(evt.position);
        evt.StopPropagation();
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

    private void Preview(Vector2 position)
    {
        if (OverEquip(position))
        {
            return;
        }

        if (!GrabCell(position, out var cellX, out var cellY) || _grid.Bag == null)
        {
            Hold();
            return;
        }

        Show(cellX - _grabX, cellY - _grabY);
    }

    private bool OverEquip(Vector2 position)
    {
        _overEquip = _equip != null && _equip.TrySlot(position, out _equipSlot);
        if (!_overEquip)
        {
            if (_equip != null)
            {
                _equip.ClearMarks();
            }

            return false;
        }

        _fits = ItemEquipMove.CanEquip(_grid.Bag, _equip.Wear, _item.InstanceId, _equipSlot);
        _grid.ClearPreview();
        _equip.Preview(_equipSlot, _fits);
        return true;
    }

    private void Show(int x, int y)
    {
        _fits = _grid.Bag.CanMove(_item.InstanceId, x, y);
        HudBagItemView.PlaceAt(_view, x, y, _def);
        _grid.Preview(_view, _def, _fits);
        _originX = x;
        _originY = y;
    }

    private void Hold()
    {
        _fits = false;
        _grid.ClearPreview();
        HudBagItemView.PlaceAt(_view, _item.X, _item.Y, _def);
    }

    private void Commit()
    {
        if (_overEquip)
        {
            CommitEquip();
            return;
        }

        if (_fits && _grid.Bag.TryMove(_item.InstanceId, _originX, _originY))
        {
            Sync();
            return;
        }

        Restore();
    }

    private void CommitEquip()
    {
        if (_fits && ItemEquipMove.TryEquip(_grid.Bag, _equip.Wear, _item.InstanceId, _equipSlot))
        {
            _grid.Paint();
            _equip.Paint();
            HudInventoryView.NotifyWear();
            return;
        }

        Restore();
        _equip.ClearMarks();
    }

    private void Sync()
    {
        if (!_grid.Bag.TryGet(_item.InstanceId, out var item))
        {
            _grid.Paint();
            return;
        }

        HudBagItemView.Place(_view, item, _def);
        if (_def.Stackable)
        {
            _grid.Paint();
        }
    }

    private void Restore()
    {
        HudBagItemView.PlaceAt(_view, _item.X, _item.Y, _def);
    }

    private void Cancel(int pointer)
    {
        if (_dragging && pointer == _pointer)
        {
            Restore();
            Finish(pointer);
        }
    }

    private void Finish(int pointer)
    {
        if (_grid.Grid != null && _grid.Grid.HasPointerCapture(pointer))
        {
            _grid.Grid.ReleasePointer(pointer);
        }

        if (_view != null)
        {
            _view.RemoveFromClassList("bag-item-drag");
        }

        _grid.ClearPreview();
        if (_equip != null)
        {
            _equip.ClearMarks();
        }

        _dragging = false;
        _overEquip = false;
        _pointer = -1;
        _fits = false;
        _view = null;
        _item = null;
        _def = null;
    }

    private bool GrabCell(Vector2 panel, out int x, out int y)
    {
        var local = _grid.Grid.WorldToLocal(panel);
        return HudBagMetrics.CellAt(local, out x, out y);
    }
}
