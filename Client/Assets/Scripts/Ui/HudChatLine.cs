public enum HudChatKind
{
    Say,
    Whisper,
    Post,
    System,
    Combat,
    Party,
    Guild
}

public readonly struct HudChatLine
{
    public readonly HudChatKind Kind;
    public readonly string Sender;
    public readonly string Target;
    public readonly string Text;

    public HudChatLine(HudChatKind kind, string sender, string text)
        : this(kind, sender, string.Empty, text)
    {
    }

    public HudChatLine(HudChatKind kind, string sender, string target, string text)
    {
        Kind = kind;
        Sender = sender ?? string.Empty;
        Target = target ?? string.Empty;
        Text = text ?? string.Empty;
    }
}
