using ContinentOfCY.Persistence;

namespace ContinentOfCY.Game;

public static class GameConfigPath
{
    public static string Resolve()
    {
        var configured = Env.Get("GAME_CONFIG", string.Empty);
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        return DefaultPath();
    }

    public static bool IsExplicit()
    {
        return !string.IsNullOrWhiteSpace(Env.Get("GAME_CONFIG", string.Empty));
    }

    private static string DefaultPath()
    {
        return Path.Combine(AppContext.BaseDirectory, "config", "default.json");
    }
}
