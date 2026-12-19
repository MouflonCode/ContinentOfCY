using ContinentOfCY.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContinentOfCY.Persistence;

public sealed class GameServerRegistry
{
    private readonly string _connectionString;

    public GameServerRegistry(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task PulseAsync(GameServerEntity server, CancellationToken cancellationToken)
    {
        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var existing = await db.GameServers.FirstOrDefaultAsync(x => x.Key == server.Key, cancellationToken);
        if (existing == null)
        {
            db.GameServers.Add(server);
        }
        else
        {
            CopyLiveState(existing, server);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<GameServerEntity>> ListLiveAsync(CancellationToken cancellationToken)
    {
        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var cutoff = DateTime.UtcNow - GameServerTiming.StaleAfter;
        return await db.GameServers
            .Where(x => x.LastSeenUtc >= cutoff)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<GameServerEntity?> FindLiveAsync(string key, CancellationToken cancellationToken)
    {
        await using var db = DatabaseBootstrap.CreateContext(_connectionString);
        var cutoff = DateTime.UtcNow - GameServerTiming.StaleAfter;
        return await db.GameServers.FirstOrDefaultAsync(
            x => x.Key == key && x.LastSeenUtc >= cutoff,
            cancellationToken);
    }

    private static void CopyLiveState(GameServerEntity existing, GameServerEntity server)
    {
        existing.Name = server.Name;
        existing.Host = server.Host;
        existing.Port = server.Port;
        existing.OnlinePlayers = server.OnlinePlayers;
        existing.LastSeenUtc = server.LastSeenUtc;
    }
}
