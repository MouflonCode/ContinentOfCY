using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ContinentOfCY.Persistence;

public static class DatabaseBootstrap
{
    public static GameDbContext CreateContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<GameDbContext>()
            .UseNpgsql(connectionString)
            .Options;
        return new GameDbContext(options);
    }

    public static async Task EnsureCreatedAsync(string connectionString, CancellationToken cancellationToken)
    {
        await using var db = CreateContext(connectionString);
        try
        {
            await db.Database.EnsureCreatedAsync(cancellationToken);
        }
        catch (PostgresException ex) when (ex.SqlState == "42P07")
        {
        }

        await CharacterSchema.UpgradeAsync(db, cancellationToken);
        await GameServerSchema.UpgradeAsync(db, cancellationToken);
    }
}
