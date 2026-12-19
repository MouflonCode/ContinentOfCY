using System;

namespace ContinentOfCY.Shared.Protocol
{
    public readonly struct PacketFrame
    {
        public PacketFrame(Opcode opcode, byte[] payload)
        {
            Opcode = opcode;
            Payload = payload ?? Array.Empty<byte>();
        }

        public Opcode Opcode { get; }
        public byte[] Payload { get; }
    }
}
