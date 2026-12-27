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
        if (ticket == null || !TicketOpen(ticket))
        {
            return null;
        }

        var character = await db.Characters.FirstOrDefaultAsync(x => x.Id == ticket.CharacterId, cancellationToken);
        db.EnterTickets.Remove(ticket);
        await db.SaveChangesAsync(cancellationToken);
        return character == null ? null : ToJoinTicket(ticket.AccountId, character);
    }

    public async Task SaveProgressAsync(CharacterSave save, CancellationToken cancellationToken)
    {
        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var character = await db.Characters.FirstOrDefaultAsync(row => row.Id == save.CharacterId, cancellationToken);
        if (character == null)
        {
            return;
        }

        Write(character, save);
        await db.SaveChangesAsync(cancellationToken);
    }

    private bool TicketOpen(EnterTicketEntity ticket)
    {
        if (ticket.GameServerKey != _gameServerKey)
        {
            return false;
        }

        return ticket.ExpiresUtc >= DateTime.UtcNow;
    }

    private static void Write(CharacterEntity character, CharacterSave save)
    {
        character.X = save.X;
        character.Z = save.Z;
        character.Level = save.Level;
        character.Experience = save.Experience;
    }

    private static JoinTicket ToJoinTicket(int accountId, CharacterEntity character)
    {
        return JoinTicket.From(accountId, CharacterDirectoryMap.ToInfo(character));
    }
}
