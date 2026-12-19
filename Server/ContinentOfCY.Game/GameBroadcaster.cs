using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class GameBroadcaster
{
    private readonly GameWorld _world;

    public GameBroadcaster(GameWorld world)
    {
        _world = world;
    }

    public async Task SendNearbyAsync(WorldEntity origin, Opcode opcode, byte[] payload, CancellationToken cancellationToken)
    {
        foreach (var session in _world.Sessions())
        {
            if (!Interest.IsNearby(origin, session.Entity))
            {
                continue;
            }

            await session.Connection.SendAsync(opcode, payload, cancellationToken);
        }
    }

    public async Task SendAllAsync(Opcode opcode, byte[] payload, CancellationToken cancellationToken)
    {
        foreach (var session in _world.Sessions())
        {
            await session.Connection.SendAsync(opcode, payload, cancellationToken);
        }
    }
}
