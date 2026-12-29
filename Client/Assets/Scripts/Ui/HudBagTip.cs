using ContinentOfCY.Shared.Inventory;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class HudBagTip
{
    private const float Offset = 14f;
    private const float Pad = 8f;
    private readonly HudBagGrid _grid;
    private readonly VisualElement _root;
    private readonly VisualElement _tip;
    private readonly Label _name;
    private readonly Label _detail;
    private Vector2 _pointer;
    private bool _bound;

    public HudBagTip(HudBagGrid grid, VisualElement root)
    {
        _grid = grid;
        _root = root;
        _tip = root != null ? root.Q("item-tooltip") : null;
        _name = ChildLabel("item-tooltip-name");
        _detail = ChildLabel("item-tooltip-detail");
        Hide();
        Bind();
    }

    public void Hide()
    {
        if (_tip != null)
        {
            _tip.EnableInClassList("hidden", true);
        }
    }

    private void Bind()
    {
        if (!CanBind())
        {
            return;
        }

        _bound = true;
        _grid.Grid.RegisterCallback<PointerMoveEvent>(OnMove, TrickleDown.TrickleDown);
        _grid.Grid.RegisterCallback<PointerLeaveEvent>(OnLeave);
        _grid.Grid.RegisterCallback<PointerUpEvent>(OnUp);
        _tip.RegisterCallback<GeometryChangedEvent>(OnLaidOut);
    }

    private bool CanBind()
    {
        return !_bound && Ready();
    }

    private bool Ready()
    {
        return _grid.Grid != null && _tip != null;
    }

    private void OnMove(PointerMoveEvent evt)
    {
        _pointer = evt.position;
        ShowHover(evt.target as VisualElement);
    }

    private void ShowHover(VisualElement target)
    {
        if (!TryHover(target, out var item, out var def))
        {
            Hide();
            return;
        }

        Show(item, def);
    }

    private bool TryHover(VisualElement target, out BagItem item, out ItemDef def)
    {
        item = null;
        def = null;
        return !_grid.Dragging && _grid.TryItem(target, out item, out def);
    }

    private void OnLeave(PointerLeaveEvent evt)
    {
        Hide();
    }

    private void OnUp(PointerUpEvent evt)
    {
        _pointer = evt.position;
        ShowPicked();
    }

    private void ShowPicked()
    {
        ShowHover(Picked());
    }

    private VisualElement Picked()
    {
        return CanPick() ? _grid.Grid.panel.Pick(_pointer) : null;
    }

    private bool CanPick()
    {
        return _grid.Grid != null && _grid.Grid.panel != null;
    }

    private void OnLaidOut(GeometryChangedEvent evt)
    {
        if (TipVisible())
        {
            Place();
        }
    }

    private bool TipVisible()
    {
        return _tip != null && !_tip.ClassListContains("hidden");
    }

    private void Show(BagItem item, ItemDef def)
    {
        Write(item, def);
        _tip.EnableInClassList("hidden", false);
        _tip.BringToFront();
        Place();
    }

    private void Write(BagItem item, ItemDef def)
    {
        if (_name != null)
        {
            _name.text = def.Name;
        }

        if (_detail != null)
        {
            _detail.text = HudBagTipText.Detail(item, def);
        }
    }

    private void Place()
    {
        if (!CanPlace())
        {
            return;
        }

        var local = _root.WorldToLocal(_pointer);
        _tip.style.left = Clamp(local.x + Offset, _tip.layout.width, _root.layout.width);
        _tip.style.top = Clamp(local.y + Offset, _tip.layout.height, _root.layout.height);
    }

    private bool CanPlace()
    {
        return _tip != null && _root != null && _tip.panel != null;
    }

    private Label ChildLabel(string name)
    {
        return _tip != null ? _tip.Q<Label>(name) : null;
    }

    private static float Clamp(float value, float size, float limit)
    {
        var max = limit - size - Pad;
        if (max < Pad)
        {
            return Pad;
        }

        if (value < Pad)
        {
            return Pad;
        }

        return value > max ? max : value;
    }
}
