namespace StressTest;

public sealed class StressOptions
{
    public string LoginHost { get; set; } = "127.0.0.1";
    public int LoginPort { get; set; } = 7100;
    public string GameServerName { get; set; } = "Lorencia-1";
    public string GameHost { get; set; } = string.Empty;
    public string ContainerName { get; set; } = "continentofcy-game1-1";
    public int StartBots { get; set; } = 8;
    public int MaxBots { get; set; } = 2048;
    public int HoldSeconds { get; set; } = 12;
    public int WarmupSeconds { get; set; } = 4;
    public int JoinTimeoutSeconds { get; set; } = 90;
    public int JoinConcurrency { get; set; } = 8;
    public long MemoryCapBytes { get; set; } = 1024L * 1024L * 1024L;
    public double MemoryLagRatio { get; set; } = 0.90;
    public bool Field { get; set; }
    public float WalkOriginX { get; set; }
    public float WalkOriginZ { get; set; }
    public float WalkRadius { get; set; } = 5f;
    public int WalkHoldSeconds { get; set; } = 1;
    public bool KeepInTown { get; set; }
    public int RelocateSeconds { get; set; }
    public bool Watch { get; set; }
    public int WatchBots { get; set; } = 400;

    public static StressOptions FromEnv()
    {
        var field = EnvFlag("STRESS_FIELD");
        return new StressOptions
        {
            LoginHost = Env("LOGIN_HOST", "127.0.0.1"),
            LoginPort = EnvInt("LOGIN_PORT", 7100),
            GameServerName = Env("GAME_SERVER_NAME", "Lorencia-1"),
            GameHost = Env("GAME_HOST", string.Empty),
            ContainerName = Env("GAME_CONTAINER", "continentofcy-game1-1"),
            StartBots = EnvInt("STRESS_START_BOTS", 8),
            MaxBots = EnvInt("STRESS_MAX_BOTS", 2048),
            HoldSeconds = EnvInt("STRESS_HOLD_SECONDS", 12),
            WarmupSeconds = EnvInt("STRESS_WARMUP_SECONDS", 4),
            JoinTimeoutSeconds = EnvInt("STRESS_JOIN_TIMEOUT_SECONDS", 90),
            Field = field,
            WalkOriginX = EnvFloat("STRESS_WALK_X", field ? 50f : 0f),
            WalkOriginZ = EnvFloat("STRESS_WALK_Z", field ? 50f : 0f),
            WalkRadius = EnvFloat("STRESS_WALK_RADIUS", field ? 5f : 22f),
            WalkHoldSeconds = EnvInt("STRESS_WALK_HOLD_SECONDS", field ? 1 : 8),
            KeepInTown = !field,
            RelocateSeconds = EnvInt("STRESS_RELOCATE_SECONDS", field ? 16 : 12),
            Watch = EnvFlag("STRESS_WATCH"),
            WatchBots = EnvInt("STRESS_WATCH_BOTS", 400)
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

    private static float EnvFloat(string name, float fallback)
    {
        return float.TryParse(Environment.GetEnvironmentVariable(name), out var value) ? value : fallback;
    }

    private static bool EnvFlag(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        return value == "1" || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
    }
}
