using ContinentOfCY.Persistence;

namespace ContinentOfCY.Login;

public static class GameServerCatalogPath
{
    public static string Resolve()
    {
        var configured = Env.Get("GAME_SERVER_CATALOG", string.Empty);
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        return DefaultPath();
    }

    private static string DefaultPath()
    {
        return Path.Combine(AppContext.BaseDirectory, "config", "game-servers.json");
    }
}
