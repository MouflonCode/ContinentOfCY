using ContinentOfCY.Persistence;
using ContinentOfCY.Persistence.Entities;
using ContinentOfCY.Shared.Messages;
using Microsoft.EntityFrameworkCore;

namespace ContinentOfCY.Login;

public sealed class CharacterDirectory
{
    private readonly string _connectionString;

    public CharacterDirectory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<CharacterListResponse> ListAsync(int accountId, int gameServerId, CancellationToken cancellationToken)
    {
        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var rows = await db.Characters
            .Where(x => x.AccountId == accountId && x.GameServerId == gameServerId)
            .ToListAsync(cancellationToken);
        return new CharacterListResponse { Characters = rows.Select(ToInfo).ToList() };
    }

    public async Task<CreateCharacterResponse> CreateAsync(int accountId, CreateCharacterRequest request, CancellationToken cancellationToken)
    {
        if (request.Name.Length is < 3 or > 16)
        {
            return Fail("Character name must be 3-16 characters.");
        }

        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var exists = await db.Characters.AnyAsync(
            x => x.GameServerId == request.GameServerId && x.Name == request.Name,
            cancellationToken);
        if (exists)
        {
            return Fail("Character name is already taken.");
        }

        var entity = new CharacterEntity
        {
            AccountId = accountId,
            GameServerId = request.GameServerId,
            Name = request.Name,
            Gender = request.Gender,
            Skin = request.Skin,
            EyeColor = request.EyeColor,
            HairColor = request.HairColor,
            X = 0,
            Z = 0
        };
        db.Characters.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new CreateCharacterResponse { Success = true, Message = "OK", Character = ToInfo(entity) };
    }

    public async Task<EnterWorldResponse> CreateEnterTicketAsync(
        int accountId,
        EnterWorldRequest request,
        GameServerInfo server,
        CancellationToken cancellationToken)
    {
        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var character = await db.Characters.FirstOrDefaultAsync(
            x => x.Id == request.CharacterId && x.AccountId == accountId && x.GameServerId == request.GameServerId,
            cancellationToken);
        if (character == null)
        {
            return new EnterWorldResponse { Success = false, Message = "Character not found." };
        }

        var ticket = new EnterTicketEntity
        {
            Token = TokenFactory.Create(),
            AccountId = accountId,
            CharacterId = character.Id,
            GameServerId = server.Id,
            ExpiresUtc = DateTime.UtcNow.AddMinutes(2)
        };
        db.EnterTickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);
        return new EnterWorldResponse
        {
            Success = true,
            Message = "OK",
            EnterToken = ticket.Token,
            Host = server.Host,
            Port = server.Port
        };
    }

    public static CharacterInfo ToInfo(CharacterEntity entity)
    {
        return new CharacterInfo
        {
            Id = entity.Id,
            Name = entity.Name,
            Gender = entity.Gender,
            Skin = entity.Skin,
            EyeColor = entity.EyeColor,
            HairColor = entity.HairColor,
            Level = entity.Level,
            X = entity.X,
            Z = entity.Z
        };
    }

    private static CreateCharacterResponse Fail(string message)
    {
        return new CreateCharacterResponse { Success = false, Message = message };
    }
}
