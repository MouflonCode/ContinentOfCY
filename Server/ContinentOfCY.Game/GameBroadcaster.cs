using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class GameBroadcaster
{
    private readonly GameWorld _world;

    public GameBroadcaster(GameWorld world)
    {
        _world = world;
    }

    public void EnqueueKnown(List<GameSession> sessions, int originId, Opcode opcode, PacketWriter payload)
    {
        foreach (var session in sessions)
        {
            if (Knows(session, originId))
            {
                SessionSend.Enqueue(session, opcode, payload);
            }
        }
    }

    public void EnqueueObservers(
        List<GameSession> sessions,
        EntityPair pair,
        Opcode opcode,
        PacketWriter payload)
    {
        foreach (var session in sessions)
        {
            if (Knows(session, pair.FirstId) || Knows(session, pair.SecondId))
            {
                SessionSend.Enqueue(session, opcode, payload);
            }
        }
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
}
