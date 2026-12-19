using System.Net.Sockets;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace HeadlessClient;

public static class BotTransport
{
    public static async Task<TcpGameConnection> ConnectAsync(string host, int port, CancellationToken cancellationToken)
    {
        var client = new TcpClient();
        await client.ConnectAsync(host, port, cancellationToken);
        return new TcpGameConnection(client);
    }

    public static async Task<PacketFrame?> WaitForAsync(TcpGameConnection connection, Opcode opcode, CancellationToken cancellationToken)
    {
        while (true)
        {
            var frame = await connection.ReceiveAsync(cancellationToken);
            if (frame == null || frame.Value.Opcode == opcode)
            {
                return frame;
            }
        }
    }
}
