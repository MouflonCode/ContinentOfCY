namespace ContinentOfCY.Game;

public sealed class ConfigWatch
{
    public ConfigWatch(string configPath, string spawnPath)
    {
        ConfigPath = configPath;
        SpawnPath = spawnPath;
    }

    public string ConfigPath { get; }
    public string SpawnPath { get; set; }
}
