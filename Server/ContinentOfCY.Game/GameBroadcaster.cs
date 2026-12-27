using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class GameBroadcaster
{
    private readonly GameWorld _world;
    private readonly ObserverBook _observers;
    private readonly List<int> _ids = new();
    private readonly HashSet<int> _sent = new();

    public GameBroadcaster(GameWorld world, ObserverBook observers)
    {
        _world = world;
        _observers = observers;
    }

    public void EnqueueKnown(int originId, Opcode opcode, PacketWriter payload)
    {
        _sent.Clear();
        EnqueueSelf(originId, opcode, payload);
        EnqueueObserverIds(originId, opcode, payload);
    }

    public void EnqueuePlayer(int playerId, Opcode opcode, PacketWriter payload)
    {
        _sent.Clear();
        EnqueueSelf(playerId, opcode, payload);
    }

    public void EnqueueObservers(EntityPair pair, Opcode opcode, PacketWriter payload)
    {
        _sent.Clear();
        EnqueueSelf(pair.FirstId, opcode, payload);
        EnqueueSelf(pair.SecondId, opcode, payload);
        EnqueueObserverIds(pair.FirstId, opcode, payload);
        EnqueueObserverIds(pair.SecondId, opcode, payload);
    }

    public async Task SendAllAsync(OutboundPacket packet, CancellationToken cancellationToken)
    {
        var sessions = new List<GameSession>();
        var flushes = new List<Task>();
        _world.CopySessions(sessions);
        foreach (var session in sessions)
        {
            SessionSend.Enqueue(session, packet.Opcode, packet.Payload);
        }

        await SessionSend.FlushAllAsync(sessions, flushes, cancellationToken);
    }

    public static bool Knows(GameSession session, int entityId)
    {
        if (session.Entity.Id == entityId)
        {
            return true;
        }

        lock (session.Known)
        {
            return session.Known.Contains(entityId);
        }
    }

    private void EnqueueObserverIds(int originId, Opcode opcode, PacketWriter payload)
    {
        _observers.CopyObservers(originId, _ids);
        foreach (var observerId in _ids)
        {
            EnqueueSelf(observerId, opcode, payload);
        }
    }

    private void EnqueueSelf(int entityId, Opcode opcode, PacketWriter payload)
    {
        if (!_sent.Add(entityId))
        {
            return;
        }

        var session = _world.FindSession(entityId);
        if (session != null)
        {
            SessionSend.Enqueue(session, opcode, payload);
        }
    }
}
