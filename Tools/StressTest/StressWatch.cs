namespace StressTest;

public sealed class StressWatch
{
    private readonly StressOptions _options;
    private readonly GameServerProbe _probe;
    private readonly BotFleet _fleet;

    public StressWatch(StressOptions options)
    {
        _options = options;
        _probe = new GameServerProbe(options);
        _fleet = new BotFleet(options);
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        await _probe.EnsureReadyAsync(cancellationToken);
        try
        {
            await HoldCrowdAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            await _fleet.StopAllAsync();
        }
    }

    private async Task HoldCrowdAsync(CancellationToken cancellationToken)
    {
        var count = Math.Max(1, _options.WatchBots);
        Console.WriteLine($"Joining {count} watch bots...");
        await _fleet.EnsureAsync(count, cancellationToken);
        await RelocateAsync(cancellationToken);
        PrintReady(count);
        await HoldUntilStoppedAsync(count, cancellationToken);
    }

    private async Task RelocateAsync(CancellationToken cancellationToken)
    {
        if (_options.RelocateSeconds <= 0)
        {
            return;
        }

        await Task.Delay(TimeSpan.FromSeconds(_options.RelocateSeconds), cancellationToken);
    }

    private void PrintReady(int count)
    {
        var place = _options.Field ? "(50, 50)" : "the town origin";
        Console.WriteLine();
        Console.WriteLine($"Holding {count} bots around {place}.");
        Console.WriteLine("Log in with Unity at 127.0.0.1:7100 and enter Lorencia-1.");
        Console.WriteLine("Press Ctrl+C when you are done watching.");
        Console.WriteLine();
    }

    private async Task HoldUntilStoppedAsync(int count, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            await PrintStatusAsync(count, cancellationToken);
            await DelayAsync(cancellationToken);
        }
    }

    private async Task PrintStatusAsync(int count, CancellationToken cancellationToken)
    {
        try
        {
            var online = await _probe.OnlinePlayersAsync(cancellationToken);
            Console.WriteLine($"Watch hold: bots={count} online={online}");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Console.WriteLine($"Watch hold: bots={count} status unavailable");
        }
    }

    private static async Task DelayAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
        }
        catch (OperationCanceledException)
        {
        }
    }
}
