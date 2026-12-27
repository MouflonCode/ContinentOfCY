using ContinentOfCY.Shared.Chat;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class ChatService
{
    private readonly ChatSay _say;
    private readonly ChatWhisper _whisper;
    private readonly ChatPost _post;

    public ChatService(GameWorld world)
    {
        _say = new ChatSay(world);
        _whisper = new ChatWhisper(world);
        _post = new ChatPost(world);
    }

    public async Task HandleAsync(GameSession session, ChatSend chat, CancellationToken cancellationToken)
    {
        var draft = ChatParser.Parse(chat.Text);
        if (draft.Silent)
        {
            return;
        }

        if (!draft.Ok)
        {
            await ChatDeliver.ReplyAsync(session, ChatNote.System(draft.Error), cancellationToken);
            return;
        }

        await RouteAsync(session, draft, cancellationToken);
    }

    private Task RouteAsync(GameSession session, ChatDraft draft, CancellationToken cancellationToken)
    {
        if (draft.Channel == ChatChannel.Say)
        {
            return _say.SendAsync(session, draft, cancellationToken);
        }

        if (draft.Channel == ChatChannel.Whisper)
        {
            return _whisper.SendAsync(session, draft, cancellationToken);
        }

        if (draft.Channel == ChatChannel.Post)
        {
            return _post.SendAsync(session, draft, cancellationToken);
        }

        return LaterOrDropAsync(session, draft.Channel, cancellationToken);
    }

    private static Task LaterOrDropAsync(GameSession session, ChatChannel channel, CancellationToken cancellationToken)
    {
        if (ChatLater.Waiting(channel))
        {
            return ChatLater.ReplyAsync(session, channel, cancellationToken);
        }

        return Task.CompletedTask;
    }
}
