using ContinentOfCY.Shared.Chat;
using ContinentOfCY.Shared.Messages;

public static class HudChatMap
{
    public static HudChatLine From(ChatBroadcast chat)
    {
        return new HudChatLine(Kind(chat.Channel), chat.Sender, chat.Target, chat.Text);
    }

    private static HudChatKind Kind(ChatChannel channel)
    {
        if (channel == ChatChannel.Whisper)
        {
            return HudChatKind.Whisper;
        }

        if (channel == ChatChannel.Post)
        {
            return HudChatKind.Post;
        }

        if (channel == ChatChannel.System)
        {
            return HudChatKind.System;
        }

        if (channel == ChatChannel.Party)
        {
            return HudChatKind.Party;
        }

        if (channel == ChatChannel.Guild)
        {
            return HudChatKind.Guild;
        }

        return HudChatKind.Say;
    }
}
