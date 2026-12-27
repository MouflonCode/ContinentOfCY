using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class HudChatOverlay
{
    public event Action<string> Submitted;
    private readonly HudChatPlace _place = new HudChatPlace();
    private readonly HudChatDrag _drag;
    private readonly HudChatLog _log = new HudChatLog();
    private readonly HudChatField _field = new HudChatField();
    private readonly List<HudChatLine> _pending = new List<HudChatLine>();
    private HudChatTabs _tabs;
    private VisualElement _root;

    public HudChatOverlay()
    {
        _drag = new HudChatDrag(_place);
        _field.Submitted += text => Submitted?.Invoke(text);
    }

    public void Bind(VisualElement root)
    {
        if (root == null || root == _root)
        {
            return;
        }

        _root = root;
        BindWindow(root);
        Flush();
    }

    public void SetHero(string name)
    {
        _log.SetHero(name);
    }

    public void AddLine(HudChatLine line)
    {
        Add(line);
    }

    public void Add(HudChatKind kind, string text)
    {
        Add(new HudChatLine(kind, string.Empty, text));
    }

    private void Add(HudChatLine line)
    {
        if (_root == null)
        {
            _pending.Add(line);
            return;
        }

        _log.Add(line);
    }

    public bool Blocks(Vector2 screen)
    {
        return _drag.Blocks(screen);
    }

    public void Tick()
    {
        _drag.Tick();
        _field.Tick();
    }

    private void BindWindow(VisualElement root)
    {
        var window = root.Q("chat-window");
        _place.Bind(root, window);
        _drag.Bind(window);
        _tabs = new HudChatTabs(root);
        _tabs.Changed += _log.Rebuild;
        _log.Bind(root.Q<ScrollView>("chat-log"), _tabs);
        HudChatFocus.ReleaseChrome(root);
        _field.Bind(root, root.Q<TextField>("chat-field"), root.Q<Button>("chat-send"));
    }

    private void Flush()
    {
        for (var i = 0; i < _pending.Count; i++)
        {
            _log.Add(_pending[i]);
        }

        _pending.Clear();
    }
}
