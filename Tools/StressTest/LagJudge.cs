namespace StressTest;

public static class LagJudge
{
    public static string? FailReason(HoldSample sample, StressOptions options)
    {
        if (!sample.Running || sample.OomKilled)
        {
            return "Game Server stopped or ran out of memory";
        }

        if (sample.ContainerMemoryBytes >= options.MemoryCapBytes * options.MemoryLagRatio)
        {
            return $"Game Server memory reached {sample.ContainerMemoryBytes / (1024d * 1024d):0.0} MiB";
        }

        if (!sample.HasTicks)
        {
            return "Game Server produced no tick stats";
        }

        return TickReason(sample);
    }

    private static string? TickReason(HoldSample sample)
    {
        foreach (var tick in sample.Ticks)
        {
            if (tick.OnlinePlayers < sample.ExpectedOnline)
            {
                return $"online players dropped to {tick.OnlinePlayers}";
            }

            if (tick.Lagging)
            {
                return $"tick lag avg={tick.AvgMs:0.00}ms p95={tick.P95Ms:0.00}ms max={tick.MaxMs:0.00}ms late={tick.LateTicks}/{tick.Ticks}";
            }
        }

        return null;
    }
}

public sealed class HoldSample
{
    public int ExpectedOnline { get; init; }
    public bool Running { get; init; }
    public bool OomKilled { get; init; }
    public long ContainerMemoryBytes { get; init; }
    public double CpuPercent { get; init; }
    public List<TickLine> Ticks { get; init; } = new();

    public bool HasTicks => Ticks.Count > 0;
}
