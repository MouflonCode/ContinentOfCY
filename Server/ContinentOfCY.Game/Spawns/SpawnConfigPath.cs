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

        return ExistingOrDefault(gameServerId);
    }

    private static string ExistingOrDefault(int gameServerId)
    {
        var specific = ServerPath(gameServerId);
        return File.Exists(specific) ? specific : DefaultPath();
    }

    private static string ServerPath(int gameServerId)
    {
        return Path.Combine(SpawnDirectory(), $"game-{gameServerId}.json");
    }

    private static string DefaultPath()
    {
        return Path.Combine(SpawnDirectory(), "default.json");
    }

    private static string SpawnDirectory()
    {
        return Path.Combine(AppContext.BaseDirectory, "config", "spawns");
    }
}
