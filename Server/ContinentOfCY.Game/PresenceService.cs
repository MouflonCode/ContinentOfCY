namespace ContinentOfCY.Game;

public sealed class PresenceService
{
    private readonly GameWorld _world;
    private readonly PresenceSettings _settings;
    private readonly RoamService _roam;
    private readonly List<WorldEntity> _entities = new();

    public PresenceService(GameWorld world, PresenceSettings settings, RoamService roam)
    {
        _world = world;
        _settings = settings;
        _roam = roam;
    }

    public void NoteDeath(WorldEntity target, long nowMs)
    {
        if (PresenceTicker.BeginDeath(target, nowMs))
        {
            _roam.Halt(target);
        }
    }

    public void Tick(long nowMs)
    {
        _world.CopyEntities(_entities);
        foreach (var entity in _entities)
        {
            Advance(entity, nowMs);
        }
    }

    private void Advance(WorldEntity entity, long nowMs)
    {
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
            _roam.Halt(pulse.Entity);
            return;
        }

        _world.Hide(pulse.Entity);
        _roam.Halt(pulse.Entity);
    }
}
