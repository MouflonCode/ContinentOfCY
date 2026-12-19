using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class GameBroadcaster
{
    private readonly GameWorld _world;
    private readonly List<GameSession> _sessions = new();

    public GameBroadcaster(GameWorld world)
    {
        _world = world;
    }

    public async Task SendKnownAsync(WorldEntity origin, OutboundPacket packet, CancellationToken cancellationToken)
    {
        _world.CopySessions(_sessions);
        foreach (var session in _sessions)
        {
            if (!Knows(session, origin.Id))
            {
                continue;
            }

            await session.Connection.SendAsync(packet.Opcode, packet.Payload, cancellationToken);
        }
    }

    public async Task SendObserversAsync(
        WorldEntity first,
        WorldEntity second,
        OutboundPacket packet,
        CancellationToken cancellationToken)
    {
        _world.CopySessions(_sessions);
        foreach (var session in _sessions)
        {
            if (!Knows(session, first.Id) && !Knows(session, second.Id))
            {
                continue;
            }

            await session.Connection.SendAsync(packet.Opcode, packet.Payload, cancellationToken);
        }
    }

    public async Task SendAllAsync(OutboundPacket packet, CancellationToken cancellationToken)
    {
        _world.CopySessions(_sessions);
        foreach (var session in _sessions)
        {
            await session.Connection.SendAsync(packet.Opcode, packet.Payload, cancellationToken);
        }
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
