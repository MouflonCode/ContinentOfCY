using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Net
{
    public sealed class TcpGameConnection : IDisposable
    {
        private readonly TcpClient _client;
        private readonly NetworkStream _stream;
        private readonly byte[] _receiveBuffer = new byte[8192];
        private readonly List<byte> _pending = new List<byte>(8192);
        private byte[] _decodeBuffer = new byte[8192];
        private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);
        private bool _disposed;

        public TcpGameConnection(TcpClient client)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _client.NoDelay = true;
            _stream = _client.GetStream();
        }

        public bool Connected => _client.Connected;

        public Task SendAsync(Opcode opcode, byte[] payload, CancellationToken cancellationToken)
        {
            var frame = PacketCodec.Encode(opcode, payload);
            return SendBufferAsync(frame, frame.Length, cancellationToken);
        }

        public async Task SendBufferAsync(byte[] buffer, int count, CancellationToken cancellationToken)
        {
            if (count <= 0)
            {
                return;
            }

            await _sendLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                await _stream.WriteAsync(buffer, 0, count, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                _sendLock.Release();
            }
        }

        public async Task<PacketFrame?> ReceiveAsync(CancellationToken cancellationToken)
        {
            while (true)
            {
                if (TryTakeFrame(out var frame))
                {
                    return frame;
                }

                var read = await _stream.ReadAsync(_receiveBuffer, 0, _receiveBuffer.Length, cancellationToken)
                    .ConfigureAwait(false);
                if (read == 0)
                {
                    return null;
                }

                for (var i = 0; i < read; i++)
                {
                    _pending.Add(_receiveBuffer[i]);
                }
            }
        }

        public void Close()
        {
            try
            {
                _client.Close();
            }
            catch (SocketException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            Close();
            _stream.Dispose();
            _client.Dispose();
            _sendLock.Dispose();
        }

        private bool TryTakeFrame(out PacketFrame frame)
        {
            frame = default;
            if (_pending.Count < PacketCodec.HeaderSize)
            {
                return false;
            }

            CopyPending();
            if (!PacketCodec.TryDecode(_decodeBuffer, 0, _pending.Count, out frame, out var consumed))
            {
                return false;
            }

            _pending.RemoveRange(0, consumed);
            return true;
        }

        private void CopyPending()
        {
            if (_decodeBuffer.Length < _pending.Count)
            {
                _decodeBuffer = new byte[_pending.Count];
            }

            _pending.CopyTo(_decodeBuffer);
        }
    }
}
