using System.Diagnostics;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class GameLoop
{
    private const float TickSeconds = 0.05f;
    private const float MaxDeltaSeconds = 0.25f;
    private readonly GameWorld _world;
    private readonly GameBroadcaster _broadcaster;
    private readonly PresenceService _presence;

    public GameLoop(GameWorld world, GameBroadcaster broadcaster, PresenceService presence)
    {
        _world = world;
        _broadcaster = broadcaster;
        _presence = presence;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var clock = Stopwatch.StartNew();
        var previous = clock.Elapsed - TimeSpan.FromSeconds(TickSeconds);
        while (!cancellationToken.IsCancellationRequested)
        {
            previous = await TickAsync(clock, previous, cancellationToken);
        }
    }

    private async Task<TimeSpan> TickAsync(Stopwatch clock, TimeSpan previous, CancellationToken cancellationToken)
    {
        var started = clock.Elapsed;
        await MoveEntitiesAsync(DeltaSeconds(started, previous), cancellationToken);
        await AdvancePresenceAsync(cancellationToken);
        await WaitRemainingAsync(clock, started, cancellationToken);
        return started;
    }

    private async Task MoveEntitiesAsync(float deltaSeconds, CancellationToken cancellationToken)
    {
        foreach (var entity in _world.Snapshot())
        {
            if (!CanMove(entity) || !MovementTicker.Step(entity, deltaSeconds))
            {
                continue;
            }

            var move = new EntityMove { EntityId = entity.Id, X = entity.X, Z = entity.Z };
            await _broadcaster.SendNearbyAsync(entity, Opcode.EntityMove, move.ToPayload(), cancellationToken);
        }
    }

    private async Task AdvancePresenceAsync(CancellationToken cancellationToken)
    {
        foreach (var pulse in _presence.Tick(Environment.TickCount64))
        {
            await BroadcastPulseAsync(pulse, cancellationToken);
        }
    }

    private Task BroadcastPulseAsync(PresencePulse pulse, CancellationToken cancellationToken)
    {
        if (pulse.Spawned)
        {
            return SendSpawnAsync(pulse.Entity, cancellationToken);
        }

        return SendDespawnAsync(pulse.Entity, cancellationToken);
    }

    private Task SendSpawnAsync(WorldEntity entity, CancellationToken cancellationToken)
    {
        return _broadcaster.SendNearbyAsync(entity, Opcode.EntitySpawn, WorldPackets.ToSpawn(entity).ToPayload(), cancellationToken);
    }

    private Task SendDespawnAsync(WorldEntity entity, CancellationToken cancellationToken)
    {
        var despawn = new EntityDespawn { EntityId = entity.Id };
        return _broadcaster.SendNearbyAsync(entity, Opcode.EntityDespawn, despawn.ToPayload(), cancellationToken);
    }

    private static bool CanMove(WorldEntity entity)
    {
        return entity.Present && entity.Hp > 0;
    }

    private static float DeltaSeconds(TimeSpan started, TimeSpan previous)
    {
        var delta = (float)(started - previous).TotalSeconds;
        if (delta <= 0f)
        {
            return TickSeconds;
        }

        return Math.Min(delta, MaxDeltaSeconds);
    }

    private static async Task WaitRemainingAsync(Stopwatch clock, TimeSpan started, CancellationToken cancellationToken)
    {
        var remaining = TickSeconds - (float)(clock.Elapsed - started).TotalSeconds;
        if (remaining <= 0.001f)
        {
            return;
        }

        await Task.Delay(TimeSpan.FromSeconds(remaining), cancellationToken);
    }
}
