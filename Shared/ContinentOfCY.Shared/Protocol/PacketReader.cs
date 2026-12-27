using System;
using System.IO;
using System.Text;

namespace ContinentOfCY.Shared.Protocol
{
    public sealed class PacketReader : IDisposable
    {
        private readonly MemoryStream _stream;
        private readonly BinaryReader _reader;

        public PacketReader(byte[] payload)
        {
            _stream = new MemoryStream(payload ?? Array.Empty<byte>());
            _reader = new BinaryReader(_stream, Encoding.UTF8, true);
        }

        public byte ReadByte() => _reader.ReadByte();
        public bool ReadBool() => _reader.ReadBoolean();
        public ushort ReadUShort() => _reader.ReadUInt16();
        public int ReadInt() => _reader.ReadInt32();
        public long ReadLong() => _reader.ReadInt64();
        public float ReadFloat() => _reader.ReadSingle();
        public string ReadString() => _reader.ReadString();

        public void Dispose()
        {
            _reader.Dispose();
            _stream.Dispose();
        }
    }
}
