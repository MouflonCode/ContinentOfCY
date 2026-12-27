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
        var tint = HudChatPalette.For(line.Kind);
        if (Named(line.Kind))
        {
            return Line(HeadingFor(line), line.Text, tint);
        }

        return Line(NoteHeading(line.Kind), line.Text, tint);
    }

    public static Color ColorFor(HudChatKind kind)
    {
        return HudChatPalette.BodyColor(kind);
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

    private string HeadingFor(HudChatLine line)
    {
        if (line.Kind == HudChatKind.Whisper)
        {
            return WhisperHeading(line);
        }

        if (line.Kind == HudChatKind.Post)
        {
            return "[Post] " + line.Sender;
        }

        return line.Sender;
    }

    private string WhisperHeading(HudChatLine line)
    {
        if (Own(line))
        {
            return "To " + line.Target;
        }

        return line.Sender + " whispers";
    }

    private static string NoteHeading(HudChatKind kind)
    {
        return kind == HudChatKind.Combat ? "Combat" : "System";
    }

    private static string Line(string heading, string text, HudChatTint tint)
    {
        return "<color=" + tint.Heading + "><b>" + Escape(heading) + ":</b></color> <color="
            + tint.Body + ">" + Escape(text) + "</color>";
    }

    private bool Own(HudChatLine line)
    {
        return !string.IsNullOrEmpty(_localName) && line.Sender == _localName;
    }
}
