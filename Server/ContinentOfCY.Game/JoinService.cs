using ContinentOfCY.Persistence;
using ContinentOfCY.Persistence.Entities;
using ContinentOfCY.Shared.Messages;
using Microsoft.EntityFrameworkCore;

namespace ContinentOfCY.Game;

public sealed class JoinService
{
    private readonly string _connectionString;
    private readonly string _gameServerKey;

    public JoinService(string connectionString, string gameServerKey)
    {
        _connectionString = connectionString;
        _gameServerKey = gameServerKey;
    }

    public async Task<JoinTicket?> ConsumeTicketAsync(string token, CancellationToken cancellationToken)
    {
        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var ticket = await db.EnterTickets.FirstOrDefaultAsync(x => x.Token == token, cancellationToken);
        if (ticket == null || ticket.GameServerKey != _gameServerKey || ticket.ExpiresUtc < DateTime.UtcNow)
        {
            return null;
        }

        var character = await db.Characters.FirstOrDefaultAsync(x => x.Id == ticket.CharacterId, cancellationToken);
        db.EnterTickets.Remove(ticket);
        await db.SaveChangesAsync(cancellationToken);
        return character == null ? null : ToJoinTicket(ticket.AccountId, character);
    }

    public async Task SavePositionAsync(int characterId, float x, float z, CancellationToken cancellationToken)
    {
        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var character = await db.Characters.FirstOrDefaultAsync(x => x.Id == characterId, cancellationToken);
        if (character == null)
        {
            return;
        }

        character.X = x;
        character.Z = z;
        await db.SaveChangesAsync(cancellationToken);
    }

    private static JoinTicket ToJoinTicket(int accountId, CharacterEntity character)
    {
        return JoinTicket.From(accountId, CharacterDirectoryMap.ToInfo(character));
    }
}
