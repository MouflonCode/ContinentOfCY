namespace ContinentOfCY.Game;

public sealed class ConfigReload
{
    private readonly ConfigWatch _watch;
    private readonly LiveGameConfig _live;
    private readonly LiveSpawnWorld _spawns;
    private FileStamp _configStamp;
    private FileStamp _spawnStamp;
    private FileStamp _failedConfig;
    private FileStamp _failedSpawn;

    public ConfigReload(ConfigWatch watch, LiveGameConfig live, LiveSpawnWorld spawns)
    {
        _watch = watch;
        _live = live;
        _spawns = spawns;
        Remember();
    }

    public void ApplyDue()
    {
        if (!Changed())
        {
            return;
        }

        TryReload();
    }

    private bool Changed()
    {
        return Newer(_watch.ConfigPath, _configStamp, _failedConfig)
            || Newer(_watch.SpawnPath, _spawnStamp, _failedSpawn);
    }

    private static bool Newer(string path, FileStamp seen, FileStamp failed)
    {
        var now = FileStamp.Read(path);
        return !now.Matches(seen) && !now.Matches(failed);
    }

    private void TryReload()
    {
        try
        {
            Apply(GameConfigLoader.LoadReload(_watch.ConfigPath));
        }
        catch (Exception ex) when (ex is GameConfigException or SpawnConfigException)
        {
            Fail(ex.Message);
        }
    }

    private void Apply(LoadedGameConfig loaded)
    {
        var spawnChanged = SpawnChanged(loaded.Values);
        _live.Apply(loaded.Values);
        ReplaceSpawns(loaded, spawnChanged);
        _watch.SpawnPath = loaded.Values.SpawnConfig;
        Remember();
        ClearFailed();
        Console.WriteLine($"Game config reloaded from {_watch.ConfigPath}");
    }

    private bool SpawnChanged(GameConfig values)
    {
        return !values.SameSpawn(_watch.SpawnPath)
            || !_spawnStamp.Matches(FileStamp.Read(values.SpawnConfig));
    }

    private void ReplaceSpawns(LoadedGameConfig loaded, bool spawnChanged)
    {
        if (!spawnChanged)
        {
            return;
        }

        SpawnReplace.Apply(_spawns.World, _spawns.Aggro, _spawns.Roam, loaded.Spawns);
    }

    private void Remember()
    {
        _configStamp = FileStamp.Read(_watch.ConfigPath);
        _spawnStamp = FileStamp.Read(_watch.SpawnPath);
    }

    private void ClearFailed()
    {
        _failedConfig = default;
        _failedSpawn = default;
    }

    private void Fail(string message)
    {
        _failedConfig = FileStamp.Read(_watch.ConfigPath);
        _failedSpawn = FileStamp.Read(_watch.SpawnPath);
        Console.WriteLine($"Game config reload skipped: {message}");
    }
}
