namespace ContinentOfCY.Game;

public sealed class PresenceService
{
    private readonly GameWorld _world;
    private readonly PresenceSettings _settings;

    public PresenceService(GameWorld world, PresenceSettings settings)
    {
        _world = world;
        _settings = settings;
    }

    public void NoteDeath(WorldEntity target, long nowMs)
    {
        PresenceTicker.BeginDeath(target, nowMs);
    }

    public List<PresencePulse> Tick(long nowMs)
    {
        var pulses = new List<PresencePulse>();
        foreach (var entity in _world.Snapshot())
        {
            AddPulse(pulses, entity, nowMs);
        }

        return pulses;
    }

    private void AddPulse(List<PresencePulse> pulses, WorldEntity entity, long nowMs)
    {
        var pulse = PresenceTicker.Step(entity, nowMs, _settings.DeathLingerMs, _settings.RespawnDelayMs);
        if (pulse == null)
        {
            return;
        }

        pulses.Add(pulse.Value);
    }
}
