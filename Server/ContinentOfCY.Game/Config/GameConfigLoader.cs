namespace ContinentOfCY.Game;

public static class GameConfigLoader
{
    public static LoadedGameConfig LoadStartup(string path)
    {
        return Load(path, GameConfigPath.IsExplicit() || File.Exists(path));
    }

    public static LoadedGameConfig LoadReload(string path)
    {
        return Load(path, File.Exists(path) || GameConfigPath.IsExplicit());
    }

    public static LoadedGameConfig LoadFile(string path)
    {
        return Load(path, true);
    }

    private static LoadedGameConfig Load(string path, bool requireFile)
    {
        var values = ReadValues(path, requireFile);
        return new LoadedGameConfig(values, SpawnConfigLoader.Load(values.SpawnConfig));
    }

    private static GameConfig ReadValues(string path, bool requireFile)
    {
        var baseline = GameConfigEnv.Read();
        if (!File.Exists(path))
        {
            return Missing(path, requireFile, baseline);
        }

        return GameConfigMerge.Apply(baseline, GameConfigJson.Parse(path), path);
    }

    private static GameConfig Missing(string path, bool requireFile, GameConfig baseline)
    {
        if (requireFile)
        {
            throw new GameConfigException($"Game config file was not found: {path}");
        }

        return baseline;
    }
}
