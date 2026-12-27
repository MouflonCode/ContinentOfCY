using UnityEngine;

public readonly struct HudChatTint
{
    public readonly string Heading;
    public readonly string Body;
    public readonly Color BodyColor;

    public HudChatTint(string heading, string body, Color bodyColor)
    {
        Heading = heading;
        Body = body;
        BodyColor = bodyColor;
    }
}
