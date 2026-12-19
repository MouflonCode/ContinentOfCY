using ContinentOfCY.Persistence;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Login;

public static class GameServerCatalog
{
    public static List<GameServerInfo> Load()
    {
        return new List<GameServerInfo>
        {
            Create(1, "Lorencia-1", 7201),
            Create(2, "Lorencia-2", 7202)
        };
    }

    private static GameServerInfo Create(int id, string fallbackName, int fallbackPort)
    {
        var prefix = $"GAME{id}";
        return new GameServerInfo
        {
            Id = id,
            Name = Env.Get($"{prefix}_NAME", fallbackName),
            Host = Env.Get($"{prefix}_HOST", "127.0.0.1"),
            Port = Env.GetInt($"{prefix}_PORT", fallbackPort)
        };
    }
}
