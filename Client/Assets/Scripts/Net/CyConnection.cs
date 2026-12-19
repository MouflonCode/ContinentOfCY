using System;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

public sealed class CyConnection : IDisposable
{
    private readonly TcpGameConnection _connection;
    private readonly CancellationTokenSource _cts = new CancellationTokenSource();
    private bool _disposed;

    private CyConnection(TcpGameConnection connection)
    {
        _connection = connection;
    }

    public static async Task<CyConnection> ConnectAsync(string host, int port)
    {
        var client = new TcpClient();
        await client.ConnectAsync(host, port);
        return new CyConnection(new TcpGameConnection(client));
    }

    public Task SendAsync(Opcode opcode, byte[] payload)
    {
        return _connection.SendAsync(opcode, payload, _cts.Token);
    }

    public Task<PacketFrame?> ReceiveAsync()
    {
        return _connection.ReceiveAsync(_cts.Token);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _cts.Cancel();
        _connection.Dispose();
        _cts.Dispose();
    }
}
