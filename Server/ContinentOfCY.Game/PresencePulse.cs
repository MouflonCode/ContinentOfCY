namespace ContinentOfCY.Game;

public readonly struct PresencePulse
{
    public PresencePulse(WorldEntity entity, bool spawned)
    {
        Entity = entity;
        Spawned = spawned;
    }

    public WorldEntity Entity { get; }
    public bool Spawned { get; }
}
