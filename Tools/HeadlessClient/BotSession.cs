using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace HeadlessClient;

public sealed class BotSession
{
    private readonly BotOptions _options;
    private readonly BotLogin _login;
    private readonly BotPlay _play;
    private readonly TaskCompletionSource<bool> _joined = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public BotSession(BotOptions options, int index)
    {
        _options = options;
        _login = new BotLogin(options, index);
        _play = new BotPlay(options, index);
    }

    public Task<bool> Joined => _joined.Task;
    public string? Failure { get; private set; }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            await PlayWorldAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Fail(ex.Message);
        }
        finally
        {
            _joined.TrySetResult(false);
        }
    }

    private async Task PlayWorldAsync(CancellationToken cancellationToken)
    {
        var enter = await _login.EnterAsync(cancellationToken);
        if (enter == null)
        {
            Fail("login or enter world failed");
            return;
        }

        using var game = await BotTransport.ConnectAsync(GameConnectHost(enter), enter.Port, cancellationToken);
        if (!await JoinAsync(game, enter.EnterToken, cancellationToken))
        {
            return;
        }

        Note($"{_login.Username} joined");
        _joined.TrySetResult(true);
        await LiveAsync(game, cancellationToken);
    }

    private async Task<bool> JoinAsync(TcpGameConnection game, string token, CancellationToken cancellationToken)
    {
        await game.SendAsync(Opcode.JoinWorldRequest, new JoinWorldRequest { EnterToken = token }.ToPayload(), cancellationToken);
        var joined = await BotTransport.WaitForAsync(game, Opcode.JoinWorldResponse, cancellationToken);
        if (joined != null && JoinWorldResponse.FromPayload(joined.Value.Payload).Success)
        {
            return true;
        }

        Fail("join failed");
        return false;
    }

    private async Task LiveAsync(TcpGameConnection game, CancellationToken cancellationToken)
    {
        using var live = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var drain = BotDrain.RunAsync(game, live.Token);
        try
        {
            await _play.RunAsync(game, live.Token);
        }
        finally
        {
            live.Cancel();
            await drain;
        }
    }

    private string GameConnectHost(EnterWorldResponse enter)
    {
        return string.IsNullOrWhiteSpace(_options.GameHost) ? enter.Host : _options.GameHost;
    }

    private void Fail(string message)
    {
        Failure = message;
        Note($"{_login.Username} {message}");
        _joined.TrySetResult(false);
    }

    private void Note(string message)
    {
        if (!_options.Quiet)
        {
            Console.WriteLine(message);
        }
    }
}
