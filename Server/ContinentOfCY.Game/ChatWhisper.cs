using ContinentOfCY.Shared.Chat;

namespace ContinentOfCY.Game;

public sealed class ChatWhisper
{
    private readonly GameWorld _world;

    public ChatWhisper(GameWorld world)
    {
        _world = world;
    }

    public Task SendAsync(GameSession speaker, ChatDraft draft, CancellationToken cancellationToken)
    {
        var target = ChatFind.ByName(_world, draft.Target);
        if (target == null)
        {
            return MissingAsync(speaker, draft.Target, cancellationToken);
        }

        return DeliverAsync(speaker, target, draft.Text, cancellationToken);
    }

    private static Task MissingAsync(GameSession speaker, string name, CancellationToken cancellationToken)
    {
        var note = ChatNote.System(name + " is not on this Game Server.");
        return ChatDeliver.ReplyAsync(speaker, note, cancellationToken);
    }

    private static Task DeliverAsync(
        GameSession speaker,
        GameSession target,
        string text,
        CancellationToken cancellationToken)
    {
        var line = ChatNote.Line(ChatChannel.Whisper, speaker.Entity.Name, target.Entity.Name, text);
        return ChatDeliver.SendAsync(Pair(speaker, target), line, cancellationToken);
    }

    private static List<GameSession> Pair(GameSession speaker, GameSession target)
    {
        if (speaker.Entity.Id == target.Entity.Id)
        {
            return new List<GameSession> { speaker };
        }

        return new List<GameSession> { speaker, target };
    }
}
