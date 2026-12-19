using System;
using System.Threading.Tasks;
using ContinentOfCY.Shared.Protocol;

public sealed class PacketPump
{
    private readonly CyConnection _connection;
    private readonly MainThreadQueue _queue;
    private readonly Action<PacketFrame> _handler;

    public PacketPump(CyConnection connection, MainThreadQueue queue, Action<PacketFrame> handler)
    {
        _connection = connection;
        _queue = queue;
        _handler = handler;
    }

    public void Start()
    {
        _ = RunAsync();
    }

    private async Task RunAsync()
    {
        try
        {
            while (true)
            {
                var frame = await _connection.ReceiveAsync();
                if (frame == null)
                {
                    return;
                }

                var copy = frame.Value;
                _queue.Enqueue(() => _handler(copy));
            }
        }
        catch (Exception)
        {
        }
    }
}
