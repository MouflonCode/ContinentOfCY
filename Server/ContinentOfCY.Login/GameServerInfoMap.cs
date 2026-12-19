using ContinentOfCY.Persistence.Entities;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Login;

public static class GameServerInfoMap
{
    public static List<GameServerInfo> ToInfo(List<GameServerEntity> servers)
    {
        return servers.Select(ToInfo).ToList();
    }

    public static GameServerInfo ToInfo(GameServerEntity server)
    {
        return new GameServerInfo
        {
            Key = server.Key,
            Name = server.Name,
            Host = server.Host,
            Port = server.Port,
            OnlinePlayers = server.OnlinePlayers
        };
    }
}
