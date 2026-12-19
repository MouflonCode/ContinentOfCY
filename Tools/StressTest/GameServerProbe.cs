using System.Globalization;

namespace StressTest;

public sealed class GameServerProbe
{
    private readonly StressOptions _options;

    public GameServerProbe(StressOptions options)
    {
        _options = options;
    }

    public async Task EnsureReadyAsync(CancellationToken cancellationToken)
    {
        var memory = await MemoryLimitAsync(cancellationToken);
        if (memory != _options.MemoryCapBytes)
        {
            throw new InvalidOperationException($"Game Server memory cap is {memory} bytes, expected {_options.MemoryCapBytes}.");
        }

        if (!await RunningAsync(cancellationToken))
        {
            throw new InvalidOperationException("Game Server container is not running.");
        }
    }

    public async Task<int> OnlinePlayersAsync(CancellationToken cancellationToken)
    {
        var logs = await DockerCli.RunAsync($"logs --since {DateTime.UtcNow.AddSeconds(-3):O} {_options.ContainerName}", cancellationToken);
        var ticks = TickLogParser.Parse(logs);
        return ticks.Count == 0 ? 0 : ticks[^1].OnlinePlayers;
    }

    public async Task<HoldSample> SampleAsync(int expectedOnline, DateTime sinceUtc, CancellationToken cancellationToken)
    {
        var logs = await DockerCli.RunAsync($"logs --since {sinceUtc:O} {_options.ContainerName}", cancellationToken);
        var ticks = TickLogParser.Parse(logs);
        var stats = await StatsAsync(cancellationToken);
        return new HoldSample
        {
            ExpectedOnline = expectedOnline,
            Running = await RunningAsync(cancellationToken),
            OomKilled = await OomKilledAsync(cancellationToken),
            ContainerMemoryBytes = stats.MemoryBytes,
            CpuPercent = stats.CpuPercent,
            Ticks = ticks
        };
    }

    public async Task<ContainerStats> StatsAsync(CancellationToken cancellationToken)
    {
        var text = await DockerCli.RunAsync(
            $"stats --no-stream --format \"{{{{.CPUPerc}}}} {{{{.MemUsage}}}}\" {_options.ContainerName}",
            cancellationToken);
        return DockerStats.Parse(text);
    }

    public async Task<string> RecentLogsAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await DockerCli.RunAsync($"logs --tail 40 {_options.ContainerName}", cancellationToken);
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    private async Task<long> MemoryLimitAsync(CancellationToken cancellationToken)
    {
        var text = await DockerCli.RunAsync($"inspect -f \"{{{{.HostConfig.Memory}}}}\" {_options.ContainerName}", cancellationToken);
        return long.Parse(text.Trim(), CultureInfo.InvariantCulture);
    }

    private async Task<bool> RunningAsync(CancellationToken cancellationToken)
    {
        var text = await DockerCli.RunAsync($"inspect -f \"{{{{.State.Running}}}}\" {_options.ContainerName}", cancellationToken);
        return string.Equals(text.Trim(), "true", StringComparison.OrdinalIgnoreCase);
    }

    private async Task<bool> OomKilledAsync(CancellationToken cancellationToken)
    {
        var text = await DockerCli.RunAsync($"inspect -f \"{{{{.State.OOMKilled}}}}\" {_options.ContainerName}", cancellationToken);
        return string.Equals(text.Trim(), "true", StringComparison.OrdinalIgnoreCase);
    }
}
