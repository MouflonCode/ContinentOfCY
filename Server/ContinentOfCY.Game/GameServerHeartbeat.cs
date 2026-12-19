using ContinentOfCY.Persistence;
using ContinentOfCY.Persistence.Entities;

namespace ContinentOfCY.Game;

public sealed class GameServerHeartbeat
{
    private readonly GameServerRegistry _registry;
    private readonly GameWorld _world;
    private readonly GameServerIdentity _identity;

    public GameServerHeartbeat(GameServerRegistry registry, GameWorld world, GameServerIdentity identity)
    {
        _registry = registry;
        _world = world;
        _identity = identity;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            await PulseAsync(cancellationToken);
            await DelayAsync(cancellationToken);
        }
    }

    private static async Task DelayAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(GameServerTiming.HeartbeatInterval, cancellationToken);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async Task PulseAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _registry.PulseAsync(CreatePulse(), cancellationToken);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Game Server heartbeat failed: {ex.Message}");
        }
    }

    private GameServerEntity CreatePulse()
    {
        return new GameServerEntity
        {
            Key = _identity.Key,
            Name = _identity.Name,
            Host = _identity.Host,
            Port = _identity.Port,
            OnlinePlayers = _world.OnlinePlayers,
            LastSeenUtc = DateTime.UtcNow
        };
    }
}
