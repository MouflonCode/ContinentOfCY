using UnityEngine;

public static class HudChatPalette
{
    private static readonly HudChatTint Local = Tint("#93ee95", "#ffffff");
    private static readonly HudChatTint Whisper = Tint("#f170ee", "#e4a7e3");
    private static readonly HudChatTint Party = Tint("#4ac3e8", "#d5f8fc");
    private static readonly HudChatTint Note = Tint("#ff7f6a", "#e8ded9");
    private static readonly HudChatTint Post = Tint("#f0d27a", "#fff4d2");
    private static readonly HudChatTint Guild = Tint("#7dcea0", "#e8fff3");

    public static HudChatTint For(HudChatKind kind)
    {
        if (kind == HudChatKind.Whisper)
        {
            return Whisper;
        }

        if (kind == HudChatKind.Party)
        {
            return Party;
        }

        if (NoteKind(kind))
        {
            return Note;
        }

        if (kind == HudChatKind.Post)
        {
            return Post;
        }

        if (kind == HudChatKind.Guild)
        {
            return Guild;
        }

        return Local;
    }

    public static Color BodyColor(HudChatKind kind)
    {
        return For(kind).BodyColor;
    }

    private static bool NoteKind(HudChatKind kind)
    {
        return kind == HudChatKind.System || kind == HudChatKind.Combat;
    }

    private static HudChatTint Tint(string heading, string body)
    {
        ColorUtility.TryParseHtmlString(body, out var color);
        return new HudChatTint(heading, body, color);
    }
}
