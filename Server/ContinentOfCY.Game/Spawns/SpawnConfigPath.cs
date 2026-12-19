using ContinentOfCY.Persistence;

namespace ContinentOfCY.Game;

public static class SpawnConfigPath
{
    public static string Resolve()
    {
        var configured = Env.Get("SPAWN_CONFIG", string.Empty);
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        return DefaultPath();
    }

    private static string DefaultPath()
    {
        return Path.Combine(AppContext.BaseDirectory, "config", "spawns", "default.json");
    }
}
