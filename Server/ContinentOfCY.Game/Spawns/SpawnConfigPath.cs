using ContinentOfCY.Persistence;

namespace ContinentOfCY.Game;

public static class SpawnConfigPath
{
    public static string Resolve(int gameServerId)
    {
        var configured = Env.Get("SPAWN_CONFIG", string.Empty);
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        return DefaultPath(gameServerId);
    }

    private static string DefaultPath(int gameServerId)
    {
        return Path.Combine(AppContext.BaseDirectory, "config", "spawns", $"game-{gameServerId}.json");
    }
}
