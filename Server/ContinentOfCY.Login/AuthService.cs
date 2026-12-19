using ContinentOfCY.Persistence;
using ContinentOfCY.Persistence.Entities;
using ContinentOfCY.Shared.Messages;
using Microsoft.EntityFrameworkCore;

namespace ContinentOfCY.Login;

public sealed class AuthService
{
    private readonly string _connectionString;

    public AuthService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (!IsValidCredential(request.Username, request.Password))
        {
            return Fail("Username and password must be 3-24 characters.");
        }

        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        if (await db.Accounts.AnyAsync(x => x.Username == request.Username, cancellationToken))
        {
            return Fail("Username is already taken.");
        }

        var hashed = PasswordHasher.Hash(request.Password);
        var account = new AccountEntity
        {
            Username = request.Username,
            PasswordHash = hashed.Hash,
            PasswordSalt = hashed.Salt
        };
        db.Accounts.Add(account);
        await db.SaveChangesAsync(cancellationToken);
        return await CreateSessionAsync(db, account.Id, cancellationToken);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var account = await db.Accounts.FirstOrDefaultAsync(x => x.Username == request.Username, cancellationToken);
        if (account == null || !PasswordHasher.Verify(request.Password, account.PasswordHash, account.PasswordSalt))
        {
            return Fail("Invalid username or password.");
        }

        return await CreateSessionAsync(db, account.Id, cancellationToken);
    }

    public async Task<int?> ResolveAccountAsync(string token, CancellationToken cancellationToken)
    {
        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var session = await db.Sessions.FirstOrDefaultAsync(x => x.Token == token, cancellationToken);
        if (session == null || session.ExpiresUtc < DateTime.UtcNow)
        {
            return null;
        }

        return session.AccountId;
    }

    private static async Task<AuthResponse> CreateSessionAsync(GameDbContext db, int accountId, CancellationToken cancellationToken)
    {
        var session = new SessionEntity
        {
            Token = TokenFactory.Create(),
            AccountId = accountId,
            ExpiresUtc = DateTime.UtcNow.AddHours(12)
        };
        db.Sessions.Add(session);
        await db.SaveChangesAsync(cancellationToken);
        return new AuthResponse
        {
            Success = true,
            Message = "OK",
            SessionToken = session.Token,
            AccountId = accountId
        };
    }

    private static bool IsValidCredential(string username, string password)
    {
        return username.Length is >= 3 and <= 24 && password.Length is >= 3 and <= 24;
    }

    private static AuthResponse Fail(string message)
    {
        return new AuthResponse { Success = false, Message = message };
    }
}
