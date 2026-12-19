using System;
using System.IO;

namespace ContinentOfCY.Shared.Protocol
{
    public static class PacketCodec
    {
        public const int HeaderSize = 4;
        public const int MaxPayload = 16 * 1024;

        public static byte[] Encode(Opcode opcode, byte[] payload)
        {
            payload ??= Array.Empty<byte>();
            if (payload.Length > MaxPayload)
            {
                throw new InvalidOperationException("Packet payload is too large.");
            }

            var buffer = new byte[HeaderSize + payload.Length];
            WriteUShort(buffer, 0, (ushort)payload.Length);
            WriteUShort(buffer, 2, (ushort)opcode);
            Buffer.BlockCopy(payload, 0, buffer, HeaderSize, payload.Length);
            return buffer;
        }

        public static bool TryDecode(byte[] buffer, int offset, int count, out PacketFrame frame, out int consumed)
        {
            frame = default;
            consumed = 0;
            if (count < HeaderSize)
            {
                return false;
            }

            var payloadLength = ReadUShort(buffer, offset);
            if (payloadLength > MaxPayload)
            {
                throw new InvalidDataException("Incoming packet is too large.");
            }

            var total = HeaderSize + payloadLength;
            if (count < total)
            {
                return false;
            }

            var opcode = (Opcode)ReadUShort(buffer, offset + 2);
            var payload = new byte[payloadLength];
            Buffer.BlockCopy(buffer, offset + HeaderSize, payload, 0, payloadLength);
            frame = new PacketFrame(opcode, payload);
            consumed = total;
            return true;
        }

        private static void WriteUShort(byte[] buffer, int offset, ushort value)
        {
            buffer[offset] = (byte)(value & 0xFF);
            buffer[offset + 1] = (byte)(value >> 8);
        }

        private static ushort ReadUShort(byte[] buffer, int offset)
        {
            return (ushort)(buffer[offset] | (buffer[offset + 1] << 8));
        }
    }
}
