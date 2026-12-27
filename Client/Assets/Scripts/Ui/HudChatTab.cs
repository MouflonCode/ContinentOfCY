using System;
using UnityEngine.UIElements;

public sealed class HudChatTab
{
    private readonly Button _button;
    private readonly HudChatKind _kind;
    private bool _on = true;

    public HudChatTab(VisualElement root, string name, HudChatKind kind)
    {
        _kind = kind;
        _button = root.Q<Button>(name);
        if (_button != null)
        {
            _button.clicked += Toggle;
        }

        Paint();
    }

    public event Action Changed;

    public bool Shows(HudChatKind kind)
    {
        return Owns(kind) && _on;
    }

    public bool Owns(HudChatKind kind)
    {
        if (_kind == HudChatKind.System)
        {
            return kind == HudChatKind.System || kind == HudChatKind.Combat;
        }

        return kind == _kind;
    }

    private void Toggle()
    {
        _on = !_on;
        Paint();
        Changed?.Invoke();
    }

    private void Paint()
    {
        if (_button != null)
        {
            _button.EnableInClassList("selected", _on);
        }
    }
}
