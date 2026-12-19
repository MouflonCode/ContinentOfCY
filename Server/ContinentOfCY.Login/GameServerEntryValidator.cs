namespace ContinentOfCY.Login;

public static class GameServerEntryValidator
{
    public static void Validate(GameServerEntryDto server)
    {
        RequireName(server);
        RequireHost(server);
        RequirePort(server);
    }

    private static void RequireName(GameServerEntryDto server)
    {
        if (string.IsNullOrWhiteSpace(server.Name))
        {
            throw new GameServerCatalogException($"Game Server {server.Id} needs a name.");
        }
    }

    private static void RequireHost(GameServerEntryDto server)
    {
        if (string.IsNullOrWhiteSpace(server.Host))
        {
            throw new GameServerCatalogException($"Game Server {server.Id} needs a host.");
        }
    }

    private static void RequirePort(GameServerEntryDto server)
    {
        if (server.Port is < 1 or > 65535)
        {
            throw new GameServerCatalogException($"Game Server {server.Id} has an invalid port.");
        }
    }
}
