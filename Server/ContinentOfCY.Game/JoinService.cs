using ContinentOfCY.Persistence;
using ContinentOfCY.Shared.Messages;
using Microsoft.EntityFrameworkCore;

namespace ContinentOfCY.Game;

public sealed class JoinService
{
    private readonly string _connectionString;
    private readonly int _gameServerId;

    public JoinService(string connectionString, int gameServerId)
    {
        _connectionString = connectionString;
        _gameServerId = gameServerId;
    }

    public async Task<CharacterInfo?> ConsumeTicketAsync(string token, CancellationToken cancellationToken)
    {
        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var ticket = await db.EnterTickets.FirstOrDefaultAsync(x => x.Token == token, cancellationToken);
        if (ticket == null || ticket.GameServerId != _gameServerId || ticket.ExpiresUtc < DateTime.UtcNow)
        {
            return null;
        }

        var character = await db.Characters.FirstOrDefaultAsync(x => x.Id == ticket.CharacterId, cancellationToken);
        db.EnterTickets.Remove(ticket);
        await db.SaveChangesAsync(cancellationToken);
        return character == null ? null : CharacterDirectoryMap.ToInfo(character);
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
}
