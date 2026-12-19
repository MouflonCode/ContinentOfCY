using ContinentOfCY.Persistence;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Login;

public static class GameServerCatalog
{
    public static List<GameServerInfo> Load()
    {
        return new List<GameServerInfo>
        {
            Create(1, "Lorencia-1", "GAME1_HOST", "GAME1_PORT", 7201),
            Create(2, "Lorencia-2", "GAME2_HOST", "GAME2_PORT", 7202)
        };
    }

    private static GameServerInfo Create(int id, string name, string hostKey, string portKey, int fallbackPort)
    {
        return new GameServerInfo
        {
            Id = id,
            Name = name,
            Host = Env.Get(hostKey, "127.0.0.1"),
            Port = Env.GetInt(portKey, fallbackPort)
        };
    }
}
