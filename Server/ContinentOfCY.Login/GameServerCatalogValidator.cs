namespace ContinentOfCY.Login;

public static class GameServerCatalogValidator
{
    public static void Validate(GameServerCatalogDto catalog)
    {
        RequireServers(catalog);
        RequireUniqueIds(catalog);
        ValidateEntries(catalog);
    }

    private static void RequireServers(GameServerCatalogDto catalog)
    {
        if (catalog.Servers.Count == 0)
        {
            throw new GameServerCatalogException("Game Server catalog must list at least one server.");
        }
    }

    private static void RequireUniqueIds(GameServerCatalogDto catalog)
    {
        var seen = new HashSet<int>();
        foreach (var server in catalog.Servers)
        {
            RequireId(server.Id);
            if (!seen.Add(server.Id))
            {
                throw new GameServerCatalogException($"Game Server catalog repeats id '{server.Id}'.");
            }
        }
    }

    private static void ValidateEntries(GameServerCatalogDto catalog)
    {
        foreach (var server in catalog.Servers)
        {
            GameServerEntryValidator.Validate(server);
        }
    }

    private static void RequireId(int id)
    {
        if (id <= 0)
        {
            throw new GameServerCatalogException("Game Server id must be greater than 0.");
        }
    }
}
