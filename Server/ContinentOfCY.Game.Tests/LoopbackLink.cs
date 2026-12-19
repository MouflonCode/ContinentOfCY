using System.Net;
using System.Net.Sockets;
using ContinentOfCY.Shared.Net;

namespace ContinentOfCY.Game.Tests;

internal sealed class LoopbackLink : IDisposable
{
    private readonly TcpClient _client;
    private readonly TcpClient _server;

    private LoopbackLink(TcpClient client, TcpClient server)
    {
        _client = client;
        _server = server;
        Client = new TcpGameConnection(client);
        Connection = new TcpGameConnection(server);
    }

    public TcpGameConnection Client { get; }
    public TcpGameConnection Connection { get; }

    public static LoopbackLink Open()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var client = new TcpClient();
        var accept = listener.AcceptTcpClientAsync();
        client.Connect(IPAddress.Loopback, port);
        var server = accept.GetAwaiter().GetResult();
        listener.Stop();
        return new LoopbackLink(client, server);
    }

    public void Dispose()
    {
        Client.Dispose();
        Connection.Dispose();
    }
}
