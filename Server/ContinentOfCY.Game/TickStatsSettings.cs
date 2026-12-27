using ContinentOfCY.Persistence;

namespace ContinentOfCY.Game;

public sealed class TickStatsSettings
{
    public TickStatsSettings(bool enabled)
    {
        Apply(enabled);
    }

    public bool Enabled { get; private set; }

    public void Apply(bool enabled)
    {
        Enabled = enabled;
    }

    public static TickStatsSettings FromEnv()
    {
        return new TickStatsSettings(Env.GetInt("TICK_STATS", 0) == 1);
    }
}
