using ContinentOfCY.Persistence;

namespace ContinentOfCY.Game;

internal static class GameConfigMerge
{
    public static GameConfig Apply(GameConfig baseline, GameConfigDto dto, string configPath)
    {
        return new GameConfig
        {
            ExpRate = dto.ExpRate ?? baseline.ExpRate,
            AttackCooldownMs = dto.AttackCooldownMs ?? baseline.AttackCooldownMs,
            MinAttackCooldownMs = dto.MinAttackCooldownMs ?? baseline.MinAttackCooldownMs,
            DeathLingerMs = dto.DeathLingerMs ?? baseline.DeathLingerMs,
            RespawnDelayMs = dto.RespawnDelayMs ?? baseline.RespawnDelayMs,
            TickStats = TickStats(dto.TickStats ?? baseline.TickStats),
            SpawnConfig = SpawnPath(baseline.SpawnConfig, dto.SpawnConfig, configPath)
        };
    }

    private static bool TickStats(bool configured)
    {
        return configured || TickStatsSettings.FromEnv().Enabled;
    }

    private static string SpawnPath(string baseline, string? configured, string configPath)
    {
        if (HasSpawnEnv())
        {
            return baseline;
        }

        if (string.IsNullOrWhiteSpace(configured))
        {
            return baseline;
        }

        return Resolve(configured, configPath);
    }

    private static bool HasSpawnEnv()
    {
        return !string.IsNullOrWhiteSpace(Env.Get("SPAWN_CONFIG", string.Empty));
    }

    private static string Resolve(string configured, string configPath)
    {
        if (Path.IsPathRooted(configured))
        {
            return configured;
        }

        var folder = Path.GetDirectoryName(configPath);
        return string.IsNullOrWhiteSpace(folder)
            ? configured
            : Path.GetFullPath(Path.Combine(folder, configured));
    }
}
