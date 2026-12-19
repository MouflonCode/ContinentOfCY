using System.Net;
using System.Net.Sockets;
using ContinentOfCY.Shared.Net;

namespace ContinentOfCY.Game;

public sealed class GameHost
{
    private readonly GameClientHandler _handler;
    private readonly int _port;
    private readonly string _name;

    public GameHost(GameClientHandler handler, int port, string name)
    {
        _handler = handler;
        _port = port;
        _name = name;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var listener = new TcpListener(IPAddress.Any, _port);
        listener.Start();
        Console.WriteLine($"{_name} listening on {_port}");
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
            Console.WriteLine($"Game client ended: {ex.Message}");
        }
    }
}
