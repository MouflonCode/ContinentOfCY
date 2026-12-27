namespace ContinentOfCY.Game.Tests;

internal sealed class GameConfigFiles : IDisposable
{
    public GameConfigFiles()
    {
        Root = Path.Combine(Path.GetTempPath(), "cy-config-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(Root, "spawns"));
        ConfigPath = Path.Combine(Root, "game.json");
        SpawnPath = Path.Combine(Root, "spawns", "live.json");
        WriteSpawn(SpawnJson(80, 1));
        WriteConfig(ConfigJson(1));
    }

    public string Root { get; }
    public string ConfigPath { get; }
    public string SpawnPath { get; }

    public void WriteConfig(string json)
    {
        File.WriteAllText(ConfigPath, json);
    }

    public void WriteSpawn(string json)
    {
        File.WriteAllText(SpawnPath, json);
    }

    public static string ConfigJson(int expRate)
    {
        return "{\n  \"expRate\": " + expRate + ",\n  \"spawnConfig\": \"spawns/live.json\"\n}\n";
    }

    public static string SpawnJson(int maxHp, int count)
    {
        return "{\n  \"maps\": [\n    {\n      \"id\": \"test\",\n      \"spawns\": [\n        {\n          \"id\": \"camp\",\n          \"x\": 0,\n          \"z\": 0,\n          \"count\": " + count + ",\n          \"enemy\": { \"name\": \"Dummy\", \"level\": 1, \"maxHp\": " + maxHp + ", \"baseAttack\": 8, \"damageRate\": 1 }\n        }\n      ]\n    }\n  ]\n}\n";
    }

    public void Dispose()
    {
        if (Directory.Exists(Root))
        {
            Directory.Delete(Root, true);
        }
    }
}
