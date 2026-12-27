namespace ContinentOfCY.Game;

public static class GameConfigEnv
{
    public static GameConfig Read()
    {
        var combat = CombatSettings.FromEnv();
        var presence = PresenceSettings.FromEnv();
        return new GameConfig
        {
            ExpRate = ExpSettings.FromEnv().Rate,
            AttackCooldownMs = combat.AttackCooldownMs,
            MinAttackCooldownMs = combat.MinAttackCooldownMs,
            DeathLingerMs = presence.DeathLingerMs,
            RespawnDelayMs = presence.RespawnDelayMs,
            TickStats = TickStatsSettings.FromEnv().Enabled,
            SpawnConfig = SpawnConfigPath.Resolve()
        };
    }
}
