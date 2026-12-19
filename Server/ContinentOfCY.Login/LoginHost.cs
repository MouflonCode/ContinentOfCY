using System.Net;
using System.Net.Sockets;
using ContinentOfCY.Shared.Net;

namespace ContinentOfCY.Login;

public sealed class LoginHost
{
    private readonly LoginClientHandler _handler;
    private readonly int _port;

    public LoginHost(LoginClientHandler handler, int port)
    {
        _handler = handler;
        _port = port;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var listener = new TcpListener(IPAddress.Any, _port);
        listener.Start();
        Console.WriteLine($"Login Server listening on {_port}");
        while (!cancellationToken.IsCancellationRequested)
        {
            var client = await listener.AcceptTcpClientAsync(cancellationToken);
            _ = Task.Run(() => ServeAsync(client, cancellationToken), cancellationToken);
        }
    }

    private async Task ServeAsync(TcpClient client, CancellationToken cancellationToken)
    {
        using var connection = new TcpGameConnection(client);
        try
        {
            await _handler.RunAsync(connection, cancellationToken);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Login client ended: {ex.Message}");
        }
    }
}
