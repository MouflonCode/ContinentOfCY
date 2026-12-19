using ContinentOfCY.Shared.Net;

namespace ContinentOfCY.Game;

public sealed class GameSession
{
    public GameSession(TcpGameConnection connection, WorldEntity entity)
    {
        Connection = connection;
        Entity = entity;
    }

    public TcpGameConnection Connection { get; }
    public WorldEntity Entity { get; }
    public HashSet<int> Known { get; } = new();
}
