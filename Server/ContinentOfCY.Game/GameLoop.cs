using System.Diagnostics;
using ContinentOfCY.Shared.Combat;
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
    private readonly WorldMovers _worldMovers;
    private readonly AoiService _aoi;
    private readonly List<WorldEntity> _entities = new();
    private readonly List<WorldEntity> _movers = new();
    private readonly HashSet<int> _movingIds = new();

    public GameLoop(
        GameWorld world,
        GameBroadcaster broadcaster,
        PresenceService presence,
        WorldMovers movers,
        AoiService aoi)
    {
        _world = world;
        _broadcaster = broadcaster;
        _presence = presence;
        _worldMovers = movers;
        _aoi = aoi;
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
        var nowMs = Environment.TickCount64;
        var deltaSeconds = DeltaSeconds(started, previous);
        _worldMovers.Tick(nowMs, deltaSeconds);
        MoveEntities(deltaSeconds);
        _worldMovers.TickProjectiles(nowMs);
        _presence.Tick(nowMs);
        await _aoi.SyncAsync(cancellationToken);
        await SendShotsAsync(cancellationToken);
        await SendHitsAsync(cancellationToken);
        await SendMovesAsync(cancellationToken);
        await SendStopsAsync(cancellationToken);
        RememberMoving();
        await WaitRemainingAsync(clock, started, cancellationToken);
        return started;
    }

    private void MoveEntities(float deltaSeconds)
    {
        _movers.Clear();
        _world.CopyEntities(_entities);
        foreach (var entity in _entities)
        {
            StepEntity(entity, deltaSeconds);
        }
    }

    private void StepEntity(WorldEntity entity, float deltaSeconds)
    {
        AimMover(entity);
        var moved = CanMove(entity) && MovementTicker.Step(entity, deltaSeconds);
        if (moved)
        {
            _world.MoveHash(entity);
        }

        if (moved || Turned(entity))
        {
            _movers.Add(entity);
        }
    }

    private async Task SendShotsAsync(CancellationToken cancellationToken)
    {
        foreach (var shot in _worldMovers.Shots)
        {
            await SendShotAsync(shot, cancellationToken);
        }
    }

    private Task SendShotAsync(ProjectileEvent shot, CancellationToken cancellationToken)
    {
        return SendPairAsync(new PairBroadcast(shot.AttackerId, shot.TargetId, Opcode.ProjectileEvent, shot.ToPayload()), cancellationToken);
    }

    private async Task SendHitsAsync(CancellationToken cancellationToken)
    {
        foreach (var combat in _worldMovers.Hits)
        {
            await SendHitAsync(combat, cancellationToken);
        }
    }

    private Task SendHitAsync(CombatEvent combat, CancellationToken cancellationToken)
    {
        return SendPairAsync(new PairBroadcast(combat.AttackerId, combat.TargetId, Opcode.CombatEvent, combat.ToPayload()), cancellationToken);
    }

    private async Task SendPairAsync(PairBroadcast pair, CancellationToken cancellationToken)
    {
        var attacker = _world.Find(pair.AttackerId);
        var target = _world.Find(pair.TargetId);
        if (attacker == null || target == null)
        {
            return;
        }

        var packet = new OutboundPacket(pair.Opcode, pair.Payload);
        await _broadcaster.SendObserversAsync(attacker, target, packet, cancellationToken);
    }

    private void AimMover(WorldEntity entity)
    {
        if (_world.TryAggro(entity.Id, out var aggro) && aggro.Busy)
        {
            return;
        }

        if (_world.TryRoam(entity.Id, out var roam))
        {
            PathFollower.Aim(entity, roam.Cursor);
            return;
        }

        if (_world.Moves.TryGet(entity, out var move) && move.Active)
        {
            PathFollower.Aim(entity, move.Cursor);
        }
    }

    private async Task SendMovesAsync(CancellationToken cancellationToken)
    {
        foreach (var entity in _movers)
        {
            await SendMoveAsync(entity, cancellationToken);
        }
    }

    private async Task SendStopsAsync(CancellationToken cancellationToken)
    {
        foreach (var id in _movingIds)
        {
            await SendStopIfNeededAsync(id, cancellationToken);
        }
    }

    private async Task SendStopIfNeededAsync(int entityId, CancellationToken cancellationToken)
    {
        if (StillMoving(entityId))
        {
            return;
        }

        var entity = _world.Find(entityId);
        if (entity == null)
        {
            return;
        }

        await SendMoveAsync(entity, cancellationToken);
    }

    private bool StillMoving(int entityId)
    {
        foreach (var entity in _movers)
        {
            if (entity.Id == entityId)
            {
                return true;
            }
        }

        return false;
    }

    private void RememberMoving()
    {
        _movingIds.Clear();
        foreach (var entity in _movers)
        {
            _movingIds.Add(entity.Id);
        }
    }

    private Task SendMoveAsync(WorldEntity entity, CancellationToken cancellationToken)
    {
        var move = new EntityMove { EntityId = entity.Id, X = entity.X, Z = entity.Z, Yaw = entity.Yaw };
        entity.SentYaw = entity.Yaw;
        var packet = new OutboundPacket(Opcode.EntityMove, move.ToPayload());
        return _broadcaster.SendKnownAsync(entity, packet, cancellationToken);
    }

    private static bool Turned(WorldEntity entity)
    {
        return CombatFacing.AbsDelta(entity.Yaw, entity.SentYaw) > 0.001f;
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
