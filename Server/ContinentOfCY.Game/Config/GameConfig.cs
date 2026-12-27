namespace ContinentOfCY.Game;

public sealed class GameConfig
{
    public int ExpRate { get; init; }
    public int AttackCooldownMs { get; init; }
    public int MinAttackCooldownMs { get; init; }
    public int DeathLingerMs { get; init; }
    public int RespawnDelayMs { get; init; }
    public bool TickStats { get; init; }
    public string SpawnConfig { get; init; } = string.Empty;

    public bool SameSpawn(string spawnPath)
    {
        return SpawnConfig == spawnPath;
    }
}
