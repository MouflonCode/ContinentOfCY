namespace ContinentOfCY.Game;

internal sealed class GameConfigDto
{
    public int? ExpRate { get; set; }
    public int? AttackCooldownMs { get; set; }
    public int? MinAttackCooldownMs { get; set; }
    public int? DeathLingerMs { get; set; }
    public int? RespawnDelayMs { get; set; }
    public bool? TickStats { get; set; }
    public string? SpawnConfig { get; set; }
}
