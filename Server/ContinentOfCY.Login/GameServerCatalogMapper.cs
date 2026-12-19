using ContinentOfCY.Persistence;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Login;

public static class GameServerCatalogMapper
{
    public static List<GameServerInfo> ToInfo(GameServerCatalogDto catalog)
    {
        return catalog.Servers.Select(ToInfo).ToList();
    }

    private static GameServerInfo ToInfo(GameServerEntryDto server)
    {
        return new GameServerInfo
        {
            Id = server.Id,
            Name = NameFor(server),
            Host = server.Host.Trim(),
            Port = server.Port
        };
    }

    private static string NameFor(GameServerEntryDto server)
    {
        return Env.Get($"GAME{server.Id}_NAME", server.Name.Trim());
    }
}
