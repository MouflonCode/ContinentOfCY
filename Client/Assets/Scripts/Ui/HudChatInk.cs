using UnityEngine;

public sealed class HudChatInk
{
    private string _localName = string.Empty;

    public void SetLocalName(string name)
    {
        _localName = name ?? string.Empty;
    }

    public string Paint(HudChatLine line)
    {
        if (Named(line.Kind))
        {
            return PaintNamed(line);
        }

        return Escape(line.Text);
    }

    public static Color ColorFor(HudChatKind kind)
    {
        if (kind == HudChatKind.Combat)
        {
            return new Color(0.91f, 0.66f, 0.38f);
        }

        if (kind == HudChatKind.Whisper)
        {
            return new Color(0.95f, 0.86f, 0.42f);
        }

        if (kind == HudChatKind.Post)
        {
            return new Color(0.98f, 0.90f, 0.55f);
        }

        if (kind == HudChatKind.System)
        {
            return new Color(0.93f, 0.84f, 0.59f);
        }

        return new Color(0.93f, 0.89f, 0.82f);
    }

    public static string Escape(string text)
    {
        return (text ?? string.Empty)
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;");
    }

    private static bool Named(HudChatKind kind)
    {
        return kind == HudChatKind.Say
            || kind == HudChatKind.Whisper
            || kind == HudChatKind.Post
            || kind == HudChatKind.Party
            || kind == HudChatKind.Guild;
    }

    private string PaintNamed(HudChatLine line)
    {
        if (line.Kind == HudChatKind.Whisper)
        {
            return PaintWhisper(line);
        }

        if (line.Kind == HudChatKind.Post)
        {
            return PaintPost(line);
        }

        return PaintSay(line);
    }

    private static string PaintSay(HudChatLine line)
    {
        return "<color=#ECD696>" + Escape(line.Sender) + "</color>: " + Escape(line.Text);
    }

    private static string PaintPost(HudChatLine line)
    {
        return "<color=#F4D98A>[Post] " + Escape(line.Sender) + "</color>: " + Escape(line.Text);
    }

    private string PaintWhisper(HudChatLine line)
    {
        if (Own(line))
        {
            return "<color=#F2DC78>To " + Escape(line.Target) + "</color>: " + Escape(line.Text);
        }

        return "<color=#F2DC78>" + Escape(line.Sender) + " whispers</color>: " + Escape(line.Text);
    }

    private bool Own(HudChatLine line)
    {
        return !string.IsNullOrEmpty(_localName) && line.Sender == _localName;
    }
}
