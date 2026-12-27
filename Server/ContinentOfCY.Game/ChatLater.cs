using ContinentOfCY.Shared.Chat;

namespace ContinentOfCY.Game;

public static class ChatLater
{
    public static Task ReplyAsync(GameSession session, ChatChannel channel, CancellationToken cancellationToken)
    {
        return ChatDeliver.ReplyAsync(session, ChatNote.System(Message(channel)), cancellationToken);
    }

    public static bool Waiting(ChatChannel channel)
    {
        return channel is ChatChannel.Party or ChatChannel.Guild or ChatChannel.Alliance;
    }

    private static string Message(ChatChannel channel)
    {
        if (channel == ChatChannel.Party)
        {
            return "Party chat will arrive with parties.";
        }

        if (channel == ChatChannel.Guild)
        {
            return "Guild chat will arrive with guilds.";
        }

        return "Alliance chat will arrive with guild alliances.";
    }
}
