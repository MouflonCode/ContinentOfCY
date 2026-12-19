using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ContinentOfCY.Persistence;

public static class GameServerSchema
{
    public static async Task UpgradeAsync(GameDbContext db, CancellationToken cancellationToken)
    {
        await EnsureGameServersTableAsync(db, cancellationToken);
        await EnsureTicketKeyAsync(db, cancellationToken);
    }

    private static async Task EnsureGameServersTableAsync(GameDbContext db, CancellationToken cancellationToken)
    {
        try
        {
            await db.Database.ExecuteSqlRawAsync(
                """
                CREATE TABLE IF NOT EXISTS "GameServers" (
                    "Key" text NOT NULL,
                    "Name" text NOT NULL,
                    "Host" text NOT NULL,
                    "Port" integer NOT NULL,
                    "OnlinePlayers" integer NOT NULL,
                    "LastSeenUtc" timestamp with time zone NOT NULL,
                    CONSTRAINT "PK_GameServers" PRIMARY KEY ("Key")
                );
                """,
                cancellationToken);
        }
        catch (PostgresException ex) when (IsCreateRace(ex))
        {
        }
    }

    private static bool IsCreateRace(PostgresException ex)
    {
        return ex.SqlState is "42P07" or "23505";
    }

    private static async Task EnsureTicketKeyAsync(GameDbContext db, CancellationToken cancellationToken)
    {
        await db.Database.ExecuteSqlRawAsync(
            """ALTER TABLE "EnterTickets" ADD COLUMN IF NOT EXISTS "GameServerKey" text NOT NULL DEFAULT '';""",
            cancellationToken);
        await db.Database.ExecuteSqlRawAsync(
            """ALTER TABLE "EnterTickets" DROP COLUMN IF EXISTS "GameServerId";""",
            cancellationToken);
    }
}
