using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class JoinTicket
{
    public int AccountId { get; set; }
    public CharacterInfo Character { get; set; } = new();

    public static JoinTicket From(int accountId, CharacterInfo character)
    {
        return new JoinTicket
        {
            AccountId = accountId,
            Character = character
        };
    }
}
