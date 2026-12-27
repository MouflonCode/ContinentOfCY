using System;
using UnityEngine.UIElements;

public sealed class HudChatTabs
{
    public event Action Changed;
    private readonly HudChatTab[] _tabs;

    public HudChatTabs(VisualElement root)
    {
        _tabs = new[]
        {
            Bind(root, "chat-tab-say", HudChatKind.Say),
            Bind(root, "chat-tab-whisper", HudChatKind.Whisper),
            Bind(root, "chat-tab-post", HudChatKind.Post),
            Bind(root, "chat-tab-system", HudChatKind.System)
        };
    }

    public bool Shows(HudChatKind kind)
    {
        for (var i = 0; i < _tabs.Length; i++)
        {
            if (_tabs[i].Owns(kind))
            {
                return _tabs[i].Shows(kind);
            }
        }

        return true;
    }

    private HudChatTab Bind(VisualElement root, string name, HudChatKind kind)
    {
        var tab = new HudChatTab(root, name, kind);
        tab.Changed += Raise;
        return tab;
    }

    private void Raise()
    {
        Changed?.Invoke();
    }
}
