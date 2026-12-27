using ContinentOfCY.Persistence;
using ContinentOfCY.Persistence.Entities;
using ContinentOfCY.Shared.Appearance;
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

    public async Task<CharacterListResponse> ListAsync(int accountId, CancellationToken cancellationToken)
    {
        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var rows = await db.Characters
            .Where(x => x.AccountId == accountId)
            .ToListAsync(cancellationToken);
        return new CharacterListResponse { Characters = rows.Select(ToInfo).ToList() };
    }

    public async Task<CreateCharacterResponse> CreateAsync(int accountId, CreateCharacterRequest request, CancellationToken cancellationToken)
    {
        if (request.Name.Length is < 3 or > 16)
        {
            return Fail("Character name must be 3-16 characters.");
        }

        AppearanceClamp.Apply(request);

        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var exists = await db.Characters.AnyAsync(x => x.Name == request.Name, cancellationToken);
        if (exists)
        {
            return Fail("Character name is already taken.");
        }

        var entity = CreateEntity(accountId, request);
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
            x => x.Id == request.CharacterId && x.AccountId == accountId,
            cancellationToken);
        if (character == null)
        {
            return new EnterWorldResponse { Success = false, Message = "Character not found." };
        }

        var ticket = CreateTicket(accountId, character.Id, server.Key);
        db.EnterTickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);
        return EnterSuccess(ticket.Token, server);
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
            HairStyle = AppearanceHairStyles.Clamp(entity.Gender, entity.HairStyle),
            Level = entity.Level,
            Experience = entity.Experience,
            X = entity.X,
            Z = entity.Z
        };
    }

    private static CharacterEntity CreateEntity(int accountId, CreateCharacterRequest request)
    {
        return new CharacterEntity
        {
            AccountId = accountId,
            Name = request.Name,
            Gender = request.Gender,
            Skin = request.Skin,
            EyeColor = request.EyeColor,
            HairColor = request.HairColor,
            HairStyle = request.HairStyle,
            X = 0,
            Z = 0
        };
    }

    private static EnterTicketEntity CreateTicket(int accountId, int characterId, string gameServerKey)
    {
        return new EnterTicketEntity
        {
            Token = TokenFactory.Create(),
            AccountId = accountId,
            CharacterId = characterId,
            GameServerKey = gameServerKey,
            ExpiresUtc = DateTime.UtcNow.AddMinutes(2)
        };
    }

    private static EnterWorldResponse EnterSuccess(string token, GameServerInfo server)
    {
        return new EnterWorldResponse
        {
            Success = true,
            Message = "OK",
            EnterToken = token,
            Host = server.Host,
            Port = server.Port
        };
    }

    private static CreateCharacterResponse Fail(string message)
    {
        return new CreateCharacterResponse { Success = false, Message = message };
    }
}
