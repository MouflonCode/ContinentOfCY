using UnityEngine;
using UnityEngine.UIElements;

public sealed class HudChatPlace
{
    public const float Width = 460f;
    public const float Height = 268f;
    private const float Left = 16f;
    private const float OrbBottom = -11f;
    private const float OrbSize = 250f;
    private const float Gap = 12f;
    private VisualElement _root;
    private VisualElement _window;
    private float _x;
    private float _bottom;
    private bool _placed;

    public void Bind(VisualElement root, VisualElement window)
    {
        _root = root;
        _window = window;
        Ensure();
        Apply();
    }

    public void Tick()
    {
        if (_window == null)
        {
            return;
        }

        Ensure();
        Clamp();
        Apply();
    }

    public void Drag(Vector2 panelDelta)
    {
        Ensure();
        _x += panelDelta.x;
        _bottom -= panelDelta.y;
        Clamp();
        Apply();
    }

    private void Ensure()
    {
        if (_placed)
        {
            return;
        }

        _x = Left;
        _bottom = OrbBottom + OrbSize + Gap;
        _placed = true;
    }

    private void Clamp()
    {
        var width = PanelWidth();
        var height = PanelHeight();
        _x = Mathf.Clamp(_x, 0f, Mathf.Max(0f, width - Width));
        _bottom = Mathf.Clamp(_bottom, 0f, Mathf.Max(0f, height - Height));
    }

    private void Apply()
    {
        if (_window == null)
        {
            return;
        }

        _window.style.left = _x;
        _window.style.bottom = _bottom;
        _window.style.top = StyleKeyword.Auto;
        _window.style.width = Width;
        _window.style.height = Height;
    }

    private float PanelWidth()
    {
        return Size(_root != null ? _root.resolvedStyle.width : 0f, Screen.width);
    }

    private float PanelHeight()
    {
        return Size(_root != null ? _root.resolvedStyle.height : 0f, Screen.height);
    }

    private static float Size(float panel, float fallback)
    {
        return panel > 1f ? panel : fallback;
    }
}
