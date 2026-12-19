using ContinentOfCY.Persistence;

namespace ContinentOfCY.Game;

public sealed class TickStatsSettings
{
    public TickStatsSettings(bool enabled)
    {
        Enabled = enabled;
    }

    public bool Enabled { get; }

    public static TickStatsSettings FromEnv()
    {
        return new TickStatsSettings(Env.GetInt("TICK_STATS", 0) == 1);
    }
}
