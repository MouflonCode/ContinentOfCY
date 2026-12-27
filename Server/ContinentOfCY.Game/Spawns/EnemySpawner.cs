namespace ContinentOfCY.Game;

public static class EnemySpawner
{
    public static List<WorldEntity> CreateLive(SpawnCatalog catalog)
    {
        return CreateLive(catalog, SpawnLimits.FirstMonsterId);
    }

    public static List<WorldEntity> CreateLive(SpawnCatalog catalog, int firstId)
    {
        var enemies = new List<WorldEntity>();
        var nextId = firstId;
        foreach (var map in catalog.Maps)
        {
            nextId = AddHostedMap(enemies, map, nextId);
        }

        return enemies;
    }

    private static int AddHostedMap(List<WorldEntity> enemies, MapSpawns map, int nextId)
    {
        if (!LiveMaps.IsHosted(map.Id))
        {
            return nextId;
        }

        foreach (var spawn in map.Spawns)
        {
            nextId = AddSpawn(enemies, spawn, nextId);
        }

        return nextId;
    }

    private static int AddSpawn(List<WorldEntity> enemies, SpawnPoint spawn, int nextId)
    {
        for (var index = 0; index < spawn.Count; index++)
        {
            enemies.Add(EnemyFactory.Create(nextId, spawn, index));
            nextId++;
        }

        return nextId;
    }
}
