using ContinentOfCY.Shared.Chat;

namespace ContinentOfCY.Game;

public sealed class ChatPost
{
    private readonly GameWorld _world;

    public ChatPost(GameWorld world)
    {
        _world = world;
    }

    public Task SendAsync(GameSession speaker, ChatDraft draft, CancellationToken cancellationToken)
    {
        var sessions = new List<GameSession>();
        _world.CopySessions(sessions);
        var line = ChatNote.Line(ChatChannel.Post, speaker.Entity.Name, string.Empty, draft.Text);
        return ChatDeliver.SendAsync(sessions, line, cancellationToken);
    }
}
