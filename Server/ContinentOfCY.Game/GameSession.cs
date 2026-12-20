using System.Collections.Concurrent;
using ContinentOfCY.Shared.Net;

namespace ContinentOfCY.Game;

public sealed class GameSession
{
    public GameSession(TcpGameConnection connection, WorldEntity entity, int accountId)
    {
        Connection = connection;
        Entity = entity;
        AccountId = accountId;
    }

    public TcpGameConnection Connection { get; }
    public WorldEntity Entity { get; }
    public int AccountId { get; }
    public HashSet<int> Known { get; } = new();
    public ConcurrentDictionary<int, int> LastMoveTick { get; } = new();
    public SessionOutbox Outbox { get; } = new();
}
