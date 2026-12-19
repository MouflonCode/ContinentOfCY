namespace StressTest;

public sealed class StressOptions
{
    public string LoginHost { get; set; } = "127.0.0.1";
    public int LoginPort { get; set; } = 7100;
    public string GameServerName { get; set; } = "Lorencia-1";
    public string ContainerName { get; set; } = "continentofcy-game1-1";
    public int StartBots { get; set; } = 8;
    public int MaxBots { get; set; } = 2048;
    public int HoldSeconds { get; set; } = 12;
    public int WarmupSeconds { get; set; } = 4;
    public int JoinTimeoutSeconds { get; set; } = 90;
    public int JoinConcurrency { get; set; } = 8;
    public long MemoryCapBytes { get; set; } = 1024L * 1024L * 1024L;
    public double MemoryLagRatio { get; set; } = 0.90;

    public static StressOptions FromEnv()
    {
        return new StressOptions
        {
            LoginHost = Env("LOGIN_HOST", "127.0.0.1"),
            LoginPort = EnvInt("LOGIN_PORT", 7100),
            GameServerName = Env("GAME_SERVER_NAME", "Lorencia-1"),
            ContainerName = Env("GAME_CONTAINER", "continentofcy-game1-1"),
            StartBots = EnvInt("STRESS_START_BOTS", 8),
            MaxBots = EnvInt("STRESS_MAX_BOTS", 2048),
            HoldSeconds = EnvInt("STRESS_HOLD_SECONDS", 12),
            WarmupSeconds = EnvInt("STRESS_WARMUP_SECONDS", 4),
            JoinTimeoutSeconds = EnvInt("STRESS_JOIN_TIMEOUT_SECONDS", 90)
        };
    }

    private static string Env(string name, string fallback)
    {
        var value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? fallback : value;
    }

    private static int EnvInt(string name, int fallback)
    {
        return int.TryParse(Environment.GetEnvironmentVariable(name), out var value) ? value : fallback;
    }
}
