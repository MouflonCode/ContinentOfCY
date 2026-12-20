using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class SessionOutbox
{
    private const int InitialBytes = 8192;
    private readonly object _gate = new();
    private byte[] _buffer = new byte[InitialBytes];
    private byte[]? _spare;
    private int _count;

    public void Append(Opcode opcode, byte[]? payload)
    {
        payload ??= Array.Empty<byte>();
        lock (_gate)
        {
            Ensure(PacketCodec.HeaderSize + payload.Length);
            _count += PacketFrames.Write(_buffer, _count, opcode, payload);
        }
    }

    public bool HasPending
    {
        get
        {
            lock (_gate)
            {
                return _count > 0;
            }
        }
    }

    public void Append(Opcode opcode, PacketWriter writer)
    {
        var payloadLength = writer.PayloadLength;
        lock (_gate)
        {
            Ensure(PacketCodec.HeaderSize + payloadLength);
            PacketFrames.WriteHeader(_buffer, _count, opcode, payloadLength);
            writer.CopyPayload(_buffer, _count + PacketCodec.HeaderSize);
            _count += PacketCodec.HeaderSize + payloadLength;
        }
    }

    public async Task FlushAsync(TcpGameConnection connection, CancellationToken cancellationToken)
    {
        var sending = TakeBuffer(out var count);
        if (sending == null)
        {
            return;
        }

        try
        {
            await connection.SendBufferAsync(sending, count, cancellationToken);
        }
        finally
        {
            ReturnSpare(sending);
        }
    }

    private byte[]? TakeBuffer(out int count)
    {
        lock (_gate)
        {
            count = _count;
            if (count == 0)
            {
                return null;
            }

            var sending = _buffer;
            _buffer = NextBuffer(sending.Length);
            _count = 0;
            return sending;
        }
    }

    private byte[] NextBuffer(int minimum)
    {
        var spare = _spare;
        _spare = null;
        if (spare != null && spare.Length >= minimum)
        {
            return spare;
        }

        return new byte[Math.Max(InitialBytes, minimum)];
    }

    private void ReturnSpare(byte[] sending)
    {
        lock (_gate)
        {
            if (_spare == null || _spare.Length < sending.Length)
            {
                _spare = sending;
            }
        }
    }

    private void Ensure(int extra)
    {
        var needed = _count + extra;
        if (needed <= _buffer.Length)
        {
            return;
        }

        var size = _buffer.Length;
        while (size < needed)
        {
            size *= 2;
        }

        var next = new byte[size];
        Buffer.BlockCopy(_buffer, 0, next, 0, _count);
        _buffer = next;
    }
}
