using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ContinentOfCY.Persistence;

public static class CharacterSchema
{
    public static async Task UpgradeAsync(GameDbContext db, CancellationToken cancellationToken)
    {
        await UpgradeServerScopeAsync(db, cancellationToken);
        await EnsureNameIndexAsync(db, cancellationToken);
        await EnsureHairStyleAsync(db, cancellationToken);
        await EnsureExperienceAsync(db, cancellationToken);
    }

    private static async Task UpgradeServerScopeAsync(GameDbContext db, CancellationToken cancellationToken)
    {
        if (!await HasGameServerIdAsync(db, cancellationToken))
        {
            return;
        }

        await RenameDuplicateNamesAsync(db, cancellationToken);
        await DropServerScopedNameIndexAsync(db, cancellationToken);
        await DropGameServerIdAsync(db, cancellationToken);
    }

    private static async Task<bool> HasGameServerIdAsync(GameDbContext db, CancellationToken cancellationToken)
    {
        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText =
            """
            SELECT 1
            FROM information_schema.columns
            WHERE table_schema = 'public'
              AND table_name = 'Characters'
              AND column_name = 'GameServerId'
            """;
        await db.Database.OpenConnectionAsync(cancellationToken);
        try
        {
            var result = await command.ExecuteScalarAsync(cancellationToken);
            return result != null;
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }

    private static Task RenameDuplicateNamesAsync(GameDbContext db, CancellationToken cancellationToken)
    {
        return db.Database.ExecuteSqlRawAsync(
            """
            UPDATE "Characters" AS c
            SET "Name" = LEFT(c."Name", GREATEST(1, 16 - 1 - LENGTH(c."Id"::text))) || '_' || c."Id"::text
            WHERE EXISTS (
                SELECT 1
                FROM "Characters" AS other
                WHERE other."Name" = c."Name" AND other."Id" < c."Id"
            );
            """,
            cancellationToken);
    }

    private static Task DropServerScopedNameIndexAsync(GameDbContext db, CancellationToken cancellationToken)
    {
        return db.Database.ExecuteSqlRawAsync(
            """DROP INDEX IF EXISTS "IX_Characters_GameServerId_Name";""",
            cancellationToken);
    }

    private static Task DropGameServerIdAsync(GameDbContext db, CancellationToken cancellationToken)
    {
        return db.Database.ExecuteSqlRawAsync(
            """ALTER TABLE "Characters" DROP COLUMN IF EXISTS "GameServerId";""",
            cancellationToken);
    }

    private static async Task EnsureNameIndexAsync(GameDbContext db, CancellationToken cancellationToken)
    {
        try
        {
            await db.Database.ExecuteSqlRawAsync(
                """CREATE UNIQUE INDEX IF NOT EXISTS "IX_Characters_Name" ON "Characters" ("Name");""",
                cancellationToken);
        }
        catch (PostgresException ex) when (ex.SqlState == "42P07")
        {
        }
    }

    private static Task EnsureHairStyleAsync(GameDbContext db, CancellationToken cancellationToken)
    {
        return db.Database.ExecuteSqlRawAsync(
            """ALTER TABLE "Characters" ADD COLUMN IF NOT EXISTS "HairStyle" smallint NOT NULL DEFAULT 0;""",
            cancellationToken);
    }

    private static Task EnsureExperienceAsync(GameDbContext db, CancellationToken cancellationToken)
    {
        return db.Database.ExecuteSqlRawAsync(
            """ALTER TABLE "Characters" ADD COLUMN IF NOT EXISTS "Experience" bigint NOT NULL DEFAULT 0;""",
            cancellationToken);
    }
}
