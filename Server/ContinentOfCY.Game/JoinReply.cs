using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class JoinReply
{
    private readonly CombatSettings _combat;

    public JoinReply(CombatSettings combat)
    {
        _combat = combat;
    }

    public JoinWorldResponse Ok(CharacterInfo character, WorldEntity entity)
    {
        return new JoinWorldResponse
        {
            Success = true,
            Message = "OK",
            Character = character,
            AttackCooldownMs = _combat.JoinCooldownMs(entity),
            MinAttackCooldownMs = _combat.MinAttackCooldownMs
        };
    }

    public Task RejectAsync(TcpGameConnection connection, CancellationToken cancellationToken)
    {
        var fail = new JoinWorldResponse { Success = false, Message = "Invalid enter token." };
        return connection.SendAsync(Opcode.JoinWorldResponse, fail.ToPayload(), cancellationToken);
    }
}
