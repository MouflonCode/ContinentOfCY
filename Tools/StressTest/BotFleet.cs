using System.Collections.Concurrent;
using HeadlessClient;

namespace StressTest;

public sealed class BotFleet
{
    private const int JoinAttempts = 3;
    private readonly StressOptions _options;
    private readonly BotOptions _bots;
    private readonly ConcurrentDictionary<int, BotHandle> _handles = new();
    private readonly SemaphoreSlim _joinGate;

    public BotFleet(StressOptions options)
    {
        _options = options;
        _joinGate = new SemaphoreSlim(options.JoinConcurrency);
        _bots = new BotOptions
        {
            LoginHost = options.LoginHost,
            LoginPort = options.LoginPort,
            GameServerName = options.GameServerName,
            GameHost = options.GameHost,
            UsernamePrefix = "sbot",
            Chat = false,
            Quiet = true,
            WalkOriginX = options.WalkOriginX,
            WalkOriginZ = options.WalkOriginZ,
            WalkRadius = options.WalkRadius,
            WalkHoldSeconds = options.WalkHoldSeconds,
            KeepInTown = options.KeepInTown
        };
    }

    public int Count => _handles.Count;

    public async Task EnsureAsync(int count, CancellationToken cancellationToken)
    {
        await StopDownToAsync(count);
        await DropFailedAsync();
        var starters = new List<Task>();
        for (var index = 1; index <= count; index++)
        {
            if (!_handles.ContainsKey(index))
            {
                starters.Add(StartAsync(index, cancellationToken));
            }
        }

        await Task.WhenAll(starters);
        await WaitForJoinsAsync(count, cancellationToken);
    }

    public async Task StopAllAsync()
    {
        await StopDownToAsync(0);
    }

    private async Task StartAsync(int index, CancellationToken cancellationToken)
    {
        await _joinGate.WaitAsync(cancellationToken);
        try
        {
            await StartWithRetryAsync(index, cancellationToken);
        }
        finally
        {
            _joinGate.Release();
        }
    }

    private async Task StartWithRetryAsync(int index, CancellationToken cancellationToken)
    {
        string? failure = null;
        for (var attempt = 1; attempt <= JoinAttempts; attempt++)
        {
            failure = await TryStartAsync(index, cancellationToken);
            if (failure == null)
            {
                return;
            }

            await StopAsync(index);
        }

        throw new InvalidOperationException($"sbot{index} failed to join: {failure}");
    }

    private async Task<string?> TryStartAsync(int index, CancellationToken cancellationToken)
    {
        var cts = new CancellationTokenSource();
        var session = new BotSession(_bots, index);
        var run = session.RunAsync(cts.Token);
        _handles[index] = new BotHandle(cts, session, run);
        if (await WaitOneAsync(session, cancellationToken))
        {
            return null;
        }

        return session.Failure ?? "join failed";
    }

    private async Task WaitForJoinsAsync(int count, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(_options.JoinTimeoutSeconds));
        for (var index = 1; index <= count; index++)
        {
            var session = _handles[index].Session;
            if (!await WaitOneAsync(session, timeout.Token))
            {
                throw new InvalidOperationException($"sbot{index} failed to join: {session.Failure ?? "join failed"}");
            }
        }
    }

    private static async Task<bool> WaitOneAsync(BotSession session, CancellationToken cancellationToken)
    {
        var finished = await Task.WhenAny(session.Joined, Task.Delay(Timeout.Infinite, cancellationToken));
        return finished == session.Joined && await session.Joined;
    }

    private async Task DropFailedAsync()
    {
        var failed = FailedIndexes();
        foreach (var index in failed)
        {
            await StopAsync(index);
        }
    }

    private List<int> FailedIndexes()
    {
        var failed = new List<int>();
        foreach (var pair in _handles)
        {
            if (IsFailed(pair.Value.Session))
            {
                failed.Add(pair.Key);
            }
        }

        return failed;
    }

    private static bool IsFailed(BotSession session)
    {
        return session.Joined.IsCompleted && !session.Joined.Result;
    }

    private async Task StopDownToAsync(int count)
    {
        var leaving = _handles.Keys.Where(index => index > count).OrderByDescending(index => index).ToList();
        foreach (var index in leaving)
        {
            await StopAsync(index);
        }
    }

    private async Task StopAsync(int index)
    {
        if (!_handles.TryRemove(index, out var handle))
        {
            return;
        }

        handle.Cancel.Cancel();
        try
        {
            await handle.Run;
        }
        catch (OperationCanceledException)
        {
        }

        handle.Cancel.Dispose();
    }

    private sealed class BotHandle
    {
        public BotHandle(CancellationTokenSource cancel, BotSession session, Task run)
        {
            Cancel = cancel;
            Session = session;
            Run = run;
        }

        public CancellationTokenSource Cancel { get; }
        public BotSession Session { get; }
        public Task Run { get; }
    }
}
