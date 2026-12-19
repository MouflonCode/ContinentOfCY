namespace ContinentOfCY.Game;

public static class MapSpawnValidator
{
    public static void Validate(MapSpawns map)
    {
        RequireSpawns(map);
        RequireUniqueSpawnIds(map);
        foreach (var spawn in map.Spawns)
        {
            SpawnPointValidator.Validate(map.Id, spawn);
        }
    }

    private static void RequireSpawns(MapSpawns map)
    {
        if (map.Spawns.Count == 0)
        {
            throw new SpawnConfigException($"Map '{map.Id}' must list at least one spawn point.");
        }
    }

    private static void RequireUniqueSpawnIds(MapSpawns map)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var spawn in map.Spawns)
        {
            RequireSpawnId(map.Id, spawn.Id);
            if (!seen.Add(spawn.Id))
            {
                throw new SpawnConfigException($"Map '{map.Id}' repeats spawn id '{spawn.Id}'.");
            }
        }
    }

    private static void RequireSpawnId(string mapId, string spawnId)
    {
        if (string.IsNullOrWhiteSpace(spawnId))
        {
            throw new SpawnConfigException($"Map '{mapId}' has a spawn point without an id.");
        }
    }
}
