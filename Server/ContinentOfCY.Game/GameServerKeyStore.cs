using ContinentOfCY.Persistence;

namespace ContinentOfCY.Game;

public static class GameServerKeyStore
{
    public static string Resolve()
    {
        var path = KeyPath();
        var existing = ReadExisting(path);
        return string.IsNullOrWhiteSpace(existing) ? Create(path) : existing;
    }

    private static string KeyPath()
    {
        return Env.Get(
            "GAME_SERVER_KEY_PATH",
            Path.Combine(AppContext.BaseDirectory, "data", "game-server.key"));
    }

    private static string ReadExisting(string path)
    {
        return File.Exists(path) ? File.ReadAllText(path).Trim() : string.Empty;
    }

    private static string Create(string path)
    {
        var key = Guid.NewGuid().ToString("N");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, key);
        return key;
    }
}
