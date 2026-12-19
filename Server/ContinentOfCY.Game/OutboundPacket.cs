using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public readonly struct OutboundPacket
{
    public OutboundPacket(Opcode opcode, byte[] payload)
    {
        Opcode = opcode;
        Payload = payload;
    }

    public Opcode Opcode { get; }
    public byte[] Payload { get; }
}
