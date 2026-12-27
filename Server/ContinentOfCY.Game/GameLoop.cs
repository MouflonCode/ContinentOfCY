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
    private readonly MoveRelay _moves;
    private readonly List<WorldEntity> _entities = new();
    private readonly List<WorldEntity> _movers = new();
    private readonly HashSet<int> _movingIds = new();
    private readonly List<GameSession> _sessions = new();
    private readonly List<Task> _flushes = new();
    private readonly PayloadScratch _payloads = new();
    private readonly HitDeaths _deaths;
    private ConfigReload? _reload;
    private int _tick;
    private double _aoiMs;
    private double _moveMs;
    private double _flushMs;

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
        _moves = aoi.Moves;
        _deaths = new HitDeaths(world, presence);
    }

    public TickStats Ticks { get; } = new();

    public void UseReload(ConfigReload reload)
    {
        _reload = reload;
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
        try
        {
            await RunTickAsync(started, previous, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Console.WriteLine($"Game tick failed: {ex.Message}");
        }

        RecordTick(clock, started);
        await WaitRemainingAsync(clock, started, cancellationToken);
        return started;
    }

    private async Task RunTickAsync(TimeSpan started, TimeSpan previous, CancellationToken cancellationToken)
    {
        var nowMs = Environment.TickCount64;
        var deltaSeconds = DeltaSeconds(started, previous);
        _reload?.ApplyDue();
        _presence.BeginKillTick();
        _worldMovers.Tick(nowMs, deltaSeconds);
        _deaths.Note(_worldMovers.Hits, nowMs);
        MoveEntities(deltaSeconds);
        _worldMovers.TickProjectiles(nowMs);
        _deaths.Note(_worldMovers.Hits, nowMs);
        _presence.Tick(nowMs);
        EnqueueOutbound();
        RememberMoving();
        await FlushSessionsAsync(cancellationToken);
    }

    private void EnqueueOutbound()
    {
        _tick++;
        TimeAoiSync();
        PlayerRespawnBroadcast.Enqueue(_broadcaster, _payloads, _presence.PlayerRespawns);
        EnqueueShots();
        EnqueueHits();
        EnqueueExp();
        TimeMoveEnqueue();
    }

    private void TimeAoiSync()
    {
        var started = TickClock.Stamp();
        _world.CopySessions(_sessions);
        _moves.Bind(_sessions);
        _aoi.Sync(_sessions, EnterDue());
        _aoiMs = TickClock.ElapsedMs(started);
    }

    private bool EnterDue()
    {
        return _tick % 2 == 0;
    }

    private void TimeMoveEnqueue()
    {
        var started = TickClock.Stamp();
        EnqueueMoves();
        EnqueueStops();
        _moveMs = TickClock.ElapsedMs(started);
    }

    private async Task FlushSessionsAsync(CancellationToken cancellationToken)
    {
        var started = TickClock.Stamp();
        await SessionSend.FlushAllAsync(_sessions, _flushes, cancellationToken);
        _flushMs = TickClock.ElapsedMs(started);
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
        var moved = StepIfAble(entity, deltaSeconds);
        if (moved)
        {
            _world.MoveHash(entity);
        }

        if (moved || Turned(entity))
        {
            _movers.Add(entity);
        }
    }

    private void EnqueueShots()
    {
        foreach (var shot in _worldMovers.Shots)
        {
            EnqueueShot(shot);
        }
    }

    private void EnqueueShot(ProjectileEvent shot)
    {
        EnqueuePair(shot.AttackerId, shot.TargetId, Opcode.ProjectileEvent, _payloads.WriteShot(shot));
    }

    private void EnqueueHits()
    {
        foreach (var combat in _worldMovers.Hits)
        {
            EnqueueHit(combat);
        }
    }

    private void EnqueueHit(CombatEvent combat)
    {
        EnqueuePair(combat.AttackerId, combat.TargetId, Opcode.CombatEvent, _payloads.WriteCombat(combat));
    }

    private void EnqueueExp()
    {
        foreach (var gain in _presence.ExpGains)
        {
            _broadcaster.EnqueuePlayer(gain.PlayerId, Opcode.ExperienceEvent, _payloads.WriteExp(gain));
        }
    }

    private void EnqueuePair(int attackerId, int targetId, Opcode opcode, PacketWriter payload)
    {
        var attacker = _world.Find(attackerId);
        var target = _world.Find(targetId);
        if (attacker == null || target == null)
        {
            return;
        }

        _broadcaster.EnqueueObservers(new EntityPair(attacker.Id, target.Id), opcode, payload);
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

    private void EnqueueMoves()
    {
        foreach (var entity in _movers)
        {
            EnqueueMove(entity, false);
        }
    }

    private void EnqueueStops()
    {
        foreach (var id in _movingIds)
        {
            EnqueueStopIfNeeded(id);
        }
    }

    private void EnqueueStopIfNeeded(int entityId)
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

        EnqueueMove(entity, true);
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

    private void EnqueueMove(WorldEntity entity, bool stop)
    {
        entity.SentYaw = entity.Yaw;
        _moves.Enqueue(new MovePulse(entity, _payloads.WriteMove(entity), _tick, stop));
    }

    private static bool Turned(WorldEntity entity)
    {
        return CombatFacing.AbsDelta(entity.Yaw, entity.SentYaw) > 0.001f;
    }

    private static bool StepIfAble(WorldEntity entity, float deltaSeconds)
    {
        if (CanMove(entity))
        {
            return MovementTicker.Step(entity, deltaSeconds);
        }

        PlayerMoveGait.Rest(entity);
        return false;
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

    private void RecordTick(Stopwatch clock, TimeSpan started)
    {
        Ticks.Record(new TickSample(
            (clock.Elapsed - started).TotalMilliseconds,
            _aoiMs,
            _moveMs,
            _flushMs,
            _world.OnlinePlayers));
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
