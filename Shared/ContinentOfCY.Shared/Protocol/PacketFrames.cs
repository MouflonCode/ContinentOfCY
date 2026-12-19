using System;

namespace ContinentOfCY.Shared.Protocol
{
    public static class PacketFrames
    {
        public static int Write(byte[] dest, int offset, Opcode opcode, byte[] payload)
        {
            payload ??= Array.Empty<byte>();
            WriteHeader(dest, offset, opcode, payload.Length);
            Buffer.BlockCopy(payload, 0, dest, offset + PacketCodec.HeaderSize, payload.Length);
            return PacketCodec.HeaderSize + payload.Length;
        }

        public static void WriteHeader(byte[] dest, int offset, Opcode opcode, int payloadLength)
        {
            if (payloadLength > PacketCodec.MaxPayload)
            {
                throw new InvalidOperationException("Packet payload is too large.");
            }

            PacketCodec.WriteUShort(dest, offset, (ushort)payloadLength);
            PacketCodec.WriteUShort(dest, offset + 2, (ushort)opcode);
        }
    }
}
