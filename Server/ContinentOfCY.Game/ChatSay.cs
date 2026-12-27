using ContinentOfCY.Shared.Chat;

namespace ContinentOfCY.Game;

public sealed class ChatSay
{
    private readonly GameWorld _world;

    public ChatSay(GameWorld world)
    {
        _world = world;
    }

    public Task SendAsync(GameSession speaker, ChatDraft draft, CancellationToken cancellationToken)
    {
        var line = ChatNote.Line(ChatChannel.Say, speaker.Entity.Name, string.Empty, draft.Text);
        return ChatDeliver.SendAsync(Listeners(speaker), line, cancellationToken);
    }

    private List<GameSession> Listeners(GameSession speaker)
    {
        var listeners = new List<GameSession> { speaker };
        var ids = new List<int>();
        _world.QueryNearby(speaker.Entity, ChatHear.Radius(speaker.Entity), ids);
        foreach (var id in ids)
        {
            AddHearer(speaker, listeners, id);
        }

        return listeners;
    }

    private void AddHearer(GameSession speaker, List<GameSession> listeners, int entityId)
    {
        if (entityId == speaker.Entity.Id)
        {
            return;
        }

        var other = Hearer(speaker.Entity, entityId);
        if (other != null)
        {
            listeners.Add(other);
        }
    }

    private GameSession? Hearer(WorldEntity speaker, int entityId)
    {
        var body = _world.Find(entityId);
        if (body == null || !ChatHear.CanHear(speaker, body))
        {
            return null;
        }

        return _world.FindSession(entityId);
    }
}
