using System.Globalization;

namespace ContinentOfCY.Game;

public sealed class TickReporter
{
    private readonly TickStats _stats;
    private readonly TickStatsSettings _settings;

    public TickReporter(TickStats stats, TickStatsSettings settings)
    {
        _stats = stats;
        _settings = settings;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            await DelayAsync(cancellationToken);
            Write(_stats.Take());
        }
    }

    private static async Task DelayAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(1000, cancellationToken);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void Write(TickReport report)
    {
        if (!_settings.Enabled)
        {
            return;
        }

        Console.WriteLine(Format(report));
    }

    private static string Format(TickReport report)
    {
        return string.Create(
            CultureInfo.InvariantCulture,
            $"TICK_STATS online={report.OnlinePlayers} ticks={report.Ticks} late={report.LateTicks} avgMs={report.AvgMs:0.00} maxMs={report.MaxMs:0.00} p95Ms={report.P95Ms:0.00} memMb={report.MemoryMb:0.0} lag={(report.Lagging ? 1 : 0)} aoiMs={report.AoiMs:0.00} moveMs={report.MoveMs:0.00} flushMs={report.FlushMs:0.00}");
    }
}
