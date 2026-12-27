using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class PresenceService
{
    private readonly GameWorld _world;
    private readonly PresenceSettings _settings;
    private readonly RoamService _roam;
    private readonly AggroService _aggro;
    private readonly PlayerDeathService _players;
    private readonly KillExpService _kills;
    private readonly List<WorldEntity> _entities = new();

    public PresenceService(GameWorld world, PresenceSettings settings, RoamService roam, AggroService aggro)
        : this(world, settings, roam, aggro, new KillExpService(world, new ExpPartyBook()))
    {
    }

    public PresenceService(
        GameWorld world,
        PresenceSettings settings,
        RoamService roam,
        AggroService aggro,
        KillExpService kills)
    {
        _world = world;
        _settings = settings;
        _roam = roam;
        _aggro = aggro;
        _players = new PlayerDeathService(world, new WalkGrid());
        _kills = kills;
    }

    public IReadOnlyList<WorldEntity> PlayerRespawns => _players.Respawns;
    public IReadOnlyList<ExperienceEvent> ExpGains => _kills.Gains;

    public void BeginKillTick()
    {
        _kills.BeginTick();
    }

    public void NoteDeath(WorldEntity target, long nowMs)
    {
        if (PresenceTicker.BeginDeath(target, nowMs))
        {
            HaltAi(target);
            _kills.Award(target);
            return;
        }

        _players.NoteDeath(target, nowMs);
    }

    public void Tick(long nowMs)
    {
        _players.BeginTick();
        _world.CopyEntities(_entities);
        foreach (var entity in _entities)
        {
            Advance(entity, nowMs);
        }
    }

    private void Advance(WorldEntity entity, long nowMs)
    {
        _players.Tick(entity, nowMs, _settings.DeathLingerMs);
        var pulse = PresenceTicker.Step(entity, nowMs, _settings.DeathLingerMs, _settings.RespawnDelayMs);
        if (pulse == null)
        {
            return;
        }

        ApplyPulse(pulse.Value);
    }

    private void ApplyPulse(PresencePulse pulse)
    {
        if (pulse.Spawned)
        {
            _world.Show(pulse.Entity);
            HaltAi(pulse.Entity);
            return;
        }

        _world.Hide(pulse.Entity);
        HaltAi(pulse.Entity);
    }

    private void HaltAi(WorldEntity entity)
    {
        _aggro.Halt(entity);
        _roam.Halt(entity);
    }
}
