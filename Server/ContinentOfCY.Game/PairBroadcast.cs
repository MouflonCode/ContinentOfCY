using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class PairBroadcast
{
    public PairBroadcast(int attackerId, int targetId, Opcode opcode, byte[] payload)
    {
        AttackerId = attackerId;
        TargetId = targetId;
        Opcode = opcode;
        Payload = payload;
    }

    public int AttackerId { get; }
    public int TargetId { get; }
    public Opcode Opcode { get; }
    public byte[] Payload { get; }
}
