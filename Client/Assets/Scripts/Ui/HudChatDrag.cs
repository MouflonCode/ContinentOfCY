using UnityEngine;
using UnityEngine.UIElements;

public sealed class HudChatDrag
{
    private readonly HudChatPlace _place;
    private VisualElement _window;
    private bool _eating;
    private bool _dragging;
    private int _pointer = -1;

    public HudChatDrag(HudChatPlace place)
    {
        _place = place;
    }

    public void Bind(VisualElement window)
    {
        _window = window;
        if (_window == null)
        {
            return;
        }

        _window.RegisterCallback<PointerDownEvent>(OnDown);
        _window.RegisterCallback<PointerMoveEvent>(OnMove);
        _window.RegisterCallback<PointerUpEvent>(OnUp);
        _window.RegisterCallback<PointerCaptureOutEvent>(OnLost);
    }

    public bool Blocks(Vector2 screen)
    {
        Sample();
        return _eating || Hits(screen);
    }

    public void Tick()
    {
        Sample();
        _place.Tick();
    }

    private void OnDown(PointerDownEvent evt)
    {
        if (evt.button != 0 || Busy(evt.target as VisualElement))
        {
            Eat();
            return;
        }

        Eat();
        _dragging = true;
        _pointer = evt.pointerId;
        _window.CapturePointer(_pointer);
        evt.StopPropagation();
    }

    private void OnMove(PointerMoveEvent evt)
    {
        if (!_dragging || evt.pointerId != _pointer)
        {
            return;
        }

        _place.Drag(evt.deltaPosition);
        evt.StopPropagation();
    }

    private void OnUp(PointerUpEvent evt)
    {
        EndDrag(evt.pointerId);
    }

    private void OnLost(PointerCaptureOutEvent evt)
    {
        EndDrag(evt.pointerId);
    }

    private void EndDrag(int pointer)
    {
        if (!_dragging || pointer != _pointer)
        {
            return;
        }

        if (_window != null && _window.HasPointerCapture(pointer))
        {
            _window.ReleasePointer(pointer);
        }

        _dragging = false;
        _pointer = -1;
    }

    private void Sample()
    {
        if (!PointerSample.TryRead(out var screen, out var held, out var pressed))
        {
            ClearEat();
            return;
        }

        if (pressed && Hits(screen))
        {
            _eating = true;
        }

        if (!held)
        {
            _eating = false;
        }
    }

    private void Eat()
    {
        _eating = true;
    }

    private void ClearEat()
    {
        _eating = false;
        _dragging = false;
        _pointer = -1;
    }

    private bool Hits(Vector2 screen)
    {
        if (_window == null || _window.panel == null)
        {
            return false;
        }

        var panel = HudPointer.ToPanel(_window.panel, screen);
        return _window.worldBound.Contains(panel);
    }

    private bool Busy(VisualElement target)
    {
        var node = target;
        while (node != null && node != _window)
        {
            if (Interactive(node))
            {
                return true;
            }

            node = node.parent;
        }

        return false;
    }

    private static bool Interactive(VisualElement node)
    {
        return node is TextField || node is Button || node is Scroller || node is ScrollView;
    }
}
