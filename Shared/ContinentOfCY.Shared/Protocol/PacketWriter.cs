using System;
using System.IO;
using System.Text;

namespace ContinentOfCY.Shared.Protocol
{
    public sealed class PacketWriter : IDisposable
    {
        private readonly MemoryStream _stream = new MemoryStream();
        private readonly BinaryWriter _writer;

        public PacketWriter()
        {
            _writer = new BinaryWriter(_stream, Encoding.UTF8, true);
        }

        public int PayloadLength
        {
            get
            {
                _writer.Flush();
                return (int)_stream.Length;
            }
        }

        public void WriteByte(byte value) => _writer.Write(value);
        public void WriteBool(bool value) => _writer.Write(value);
        public void WriteUShort(ushort value) => _writer.Write(value);
        public void WriteInt(int value) => _writer.Write(value);
        public void WriteLong(long value) => _writer.Write(value);
        public void WriteFloat(float value) => _writer.Write(value);

        public void WriteString(string value)
        {
            _writer.Write(value ?? string.Empty);
        }

        public void Reset()
        {
            _writer.Flush();
            _stream.SetLength(0);
            _stream.Position = 0;
        }

        public void CopyPayload(byte[] dest, int offset)
        {
            var length = PayloadLength;
            if (length == 0)
            {
                return;
            }

            Buffer.BlockCopy(_stream.GetBuffer(), 0, dest, offset, length);
        }

        public byte[] ToPayload()
        {
            _writer.Flush();
            return _stream.ToArray();
        }

        public void Dispose()
        {
            _writer.Dispose();
            _stream.Dispose();
        }
    }
}
