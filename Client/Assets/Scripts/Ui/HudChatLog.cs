using System.Collections.Generic;
using UnityEngine.UIElements;

public sealed class HudChatLog
{
    private const int Cap = 200;
    private readonly List<HudChatLine> _lines = new List<HudChatLine>();
    private ScrollView _view;
    private HudChatTabs _tabs;
    private readonly HudChatInk _ink = new HudChatInk();
    private Label _last;
    private bool _stick = true;

    public void SetHero(string name)
    {
        _ink.SetLocalName(name);
    }

    public void Bind(ScrollView view, HudChatTabs tabs)
    {
        _view = view;
        _tabs = tabs;
        if (_view != null)
        {
            _view.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            _view.verticalScrollerVisibility = ScrollerVisibility.Auto;
        }

        Rebuild();
    }

    public void Add(HudChatLine line)
    {
        _lines.Add(line);
        Trim();
        _stick = true;
        Rebuild();
    }

    public void Rebuild()
    {
        if (_view == null)
        {
            return;
        }

        _view.Clear();
        _last = null;
        DrawVisible();
        Stick();
    }

    private void DrawVisible()
    {
        for (var i = 0; i < _lines.Count; i++)
        {
            DrawLine(_lines[i]);
        }
    }

    private void DrawLine(HudChatLine line)
    {
        if (_tabs != null && !_tabs.Shows(line.Kind))
        {
            return;
        }

        var label = MakeLabel(line);
        _view.Add(label);
        _last = label;
    }

    private Label MakeLabel(HudChatLine line)
    {
        var label = new Label(_ink.Paint(line));
        label.AddToClassList("chat-line");
        label.enableRichText = true;
        label.style.color = HudChatInk.ColorFor(line.Kind);
        label.style.whiteSpace = WhiteSpace.Normal;
        return label;
    }

    private void Stick()
    {
        if (!_stick || _view == null)
        {
            return;
        }

        _view.schedule.Execute(ScrollBottom);
        _stick = false;
    }

    private void ScrollBottom()
    {
        if (_view == null || _last == null)
        {
            return;
        }

        _view.ScrollTo(_last);
    }

    private void Trim()
    {
        while (_lines.Count > Cap)
        {
            _lines.RemoveAt(0);
        }
    }
}
