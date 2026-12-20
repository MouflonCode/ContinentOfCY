namespace StressTest;

public sealed class StressRamp
{
    private readonly StressOptions _options;
    private readonly GameServerProbe _probe;
    private readonly BotFleet _fleet;
    private readonly List<StepResult> _steps = new();
    private readonly List<string> _problems = new();
    private int _baselineOnline;

    public StressRamp(StressOptions options)
    {
        _options = options;
        _probe = new GameServerProbe(options);
        _fleet = new BotFleet(options);
    }

    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        await _probe.EnsureReadyAsync(cancellationToken);
        _baselineOnline = await _probe.OnlinePlayersAsync(cancellationToken);
        Console.WriteLine($"Baseline online players: {_baselineOnline}");
        try
        {
            var lastGood = await ClimbAsync(cancellationToken);
            lastGood = await SearchAsync(lastGood, cancellationToken);
            return await ConfirmAsync(lastGood, cancellationToken);
        }
        finally
        {
            await _fleet.StopAllAsync();
        }
    }

    public IReadOnlyList<StepResult> Steps => _steps;
    public IReadOnlyList<string> Problems => _problems;

    private async Task<int> ClimbAsync(CancellationToken cancellationToken)
    {
        var lastGood = 0;
        var count = _options.StartBots;
        while (count <= _options.MaxBots)
        {
            var step = await MeasureAsync(count, cancellationToken);
            if (!step.Healthy)
            {
                return lastGood;
            }

            lastGood = count;
            count *= 2;
        }

        return lastGood;
    }

    private async Task<int> SearchAsync(int lastGood, CancellationToken cancellationToken)
    {
        var low = lastGood;
        var high = lastGood == 0 ? _options.StartBots : Math.Min(_options.MaxBots, lastGood * 2);
        if (lastGood == _options.MaxBots || high <= low + 1)
        {
            return lastGood;
        }

        while (high - low > 1)
        {
            var mid = low + (high - low) / 2;
            var step = await MeasureAsync(mid, cancellationToken);
            if (step.Healthy)
            {
                low = mid;
            }
            else
            {
                high = mid;
            }
        }

        return low;
    }

    private async Task<int> ConfirmAsync(int count, CancellationToken cancellationToken)
    {
        if (count <= 0)
        {
            return 0;
        }

        while (count > 0)
        {
            var step = await MeasureAsync(count, cancellationToken, _options.HoldSeconds * 2);
            if (step.Healthy)
            {
                return count;
            }

            count--;
        }

        return 0;
    }

    private async Task<StepResult> MeasureAsync(int count, CancellationToken cancellationToken, int? holdSeconds = null)
    {
        Console.WriteLine($"Trying {count} bots...");
        try
        {
            await _fleet.EnsureAsync(count, cancellationToken);
        }
        catch (Exception ex)
        {
            return await RecordFailureAsync(count, ex.Message, cancellationToken);
        }

        await RelocateAsync(cancellationToken);
        await Task.Delay(TimeSpan.FromSeconds(_options.WarmupSeconds), cancellationToken);
        var since = DateTime.UtcNow.AddSeconds(-1);
        var peak = await HoldAsync(holdSeconds ?? _options.HoldSeconds, cancellationToken);
        var sample = await _probe.SampleAsync(_baselineOnline + count, since, cancellationToken);
        return Record(FromSample(count, sample, peak));
    }

    private async Task RelocateAsync(CancellationToken cancellationToken)
    {
        if (_options.RelocateSeconds <= 0)
        {
            return;
        }

        await Task.Delay(TimeSpan.FromSeconds(_options.RelocateSeconds), cancellationToken);
    }

    private async Task<ResourcePeak> HoldAsync(int holdSeconds, CancellationToken cancellationToken)
    {
        var peak = new ResourcePeak();
        var until = DateTime.UtcNow.AddSeconds(holdSeconds);
        while (DateTime.UtcNow < until)
        {
            peak.Include(await _probe.StatsAsync(cancellationToken));
            await DelayHoldAsync(until, cancellationToken);
        }

        return peak;
    }

    private static async Task DelayHoldAsync(DateTime until, CancellationToken cancellationToken)
    {
        var remaining = until - DateTime.UtcNow;
        if (remaining <= TimeSpan.Zero)
        {
            return;
        }

        var slice = remaining < TimeSpan.FromSeconds(1) ? remaining : TimeSpan.FromSeconds(1);
        await Task.Delay(slice, cancellationToken);
    }

    private StepResult FromSample(int count, HoldSample sample, ResourcePeak peak)
    {
        var reason = LagJudge.FailReason(sample, _options);
        var tick = Peak(sample);
        var stats = DockerStats.Higher(peak.Stats, new ContainerStats
        {
            CpuPercent = sample.CpuPercent,
            MemoryBytes = sample.ContainerMemoryBytes
        });
        return new StepResult
        {
            Bots = count,
            Healthy = reason == null,
            Detail = reason ?? "healthy",
            MaxMs = tick.MaxMs,
            P95Ms = tick.P95Ms,
            MemoryMb = tick.MemoryMb,
            CpuPercent = stats.CpuPercent,
            DockerMemoryMb = stats.MemoryMb
        };
    }

    private async Task<StepResult> RecordFailureAsync(int count, string detail, CancellationToken cancellationToken)
    {
        var stats = await SafeStatsAsync(cancellationToken);
        var logs = await _probe.RecentLogsAsync(cancellationToken);
        _problems.Add($"{count} bots: {detail}");
        if (!string.IsNullOrWhiteSpace(logs))
        {
            _problems.Add(logs.Trim());
        }

        return Record(new StepResult
        {
            Bots = count,
            Healthy = false,
            Detail = detail,
            CpuPercent = stats.HasSample ? stats.CpuPercent : 0,
            DockerMemoryMb = stats.MemoryMb
        });
    }

    private async Task<ContainerStats> SafeStatsAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await _probe.StatsAsync(cancellationToken);
        }
        catch (Exception)
        {
            return new ContainerStats();
        }
    }

    private StepResult Record(StepResult step)
    {
        _steps.Add(step);
        if (!step.Healthy && !_problems.Contains($"{step.Bots} bots: {step.Detail}"))
        {
            _problems.Add($"{step.Bots} bots: {step.Detail}");
        }

        Console.WriteLine(
            $"{step.Bots} bots: {(step.Healthy ? "ok" : "lag")} {step.Detail} p95={step.P95Ms:0.00}ms max={step.MaxMs:0.00}ms mem={step.MemoryMb:0.0}MiB dockerMem={step.DockerMemoryMb:0.0}MiB cpu={step.CpuPercent:0.00}%");
        return step;
    }

    private static TickLine Peak(HoldSample sample)
    {
        var peak = new TickLine();
        foreach (var tick in sample.Ticks)
        {
            peak = Higher(peak, tick);
        }

        return peak;
    }

    private static TickLine Higher(TickLine current, TickLine next)
    {
        return new TickLine
        {
            MaxMs = Math.Max(current.MaxMs, next.MaxMs),
            P95Ms = Math.Max(current.P95Ms, next.P95Ms),
            MemoryMb = Math.Max(current.MemoryMb, next.MemoryMb)
        };
    }
}
