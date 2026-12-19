namespace ContinentOfCY.Game;

public static class SpawnPointValidator
{
    public static void Validate(string mapId, SpawnPoint spawn)
    {
        RequireCount(mapId, spawn);
        RequireRadius(mapId, spawn);
        RequireRoamRadius(mapId, spawn);
        RequireBounds(mapId, spawn);
        EnemyAttributeValidator.Validate(mapId, spawn.Id, spawn.Enemy);
    }

    private static void RequireCount(string mapId, SpawnPoint spawn)
    {
        if (spawn.Count < 1)
        {
            throw new SpawnConfigException($"Spawn '{spawn.Id}' on map '{mapId}' must have count of at least 1.");
        }
    }

    private static void RequireRadius(string mapId, SpawnPoint spawn)
    {
        if (spawn.Radius < 0f)
        {
            throw new SpawnConfigException($"Spawn '{spawn.Id}' on map '{mapId}' cannot have a negative radius.");
        }
    }

    private static void RequireRoamRadius(string mapId, SpawnPoint spawn)
    {
        if (spawn.RoamRadius < 0f)
        {
            throw new SpawnConfigException($"Spawn '{spawn.Id}' on map '{mapId}' cannot have a negative roam radius.");
        }
    }

    private static void RequireBounds(string mapId, SpawnPoint spawn)
    {
        if (!InsideMap(spawn.X) || !InsideMap(spawn.Z))
        {
            throw new SpawnConfigException(
                $"Spawn '{spawn.Id}' on map '{mapId}' is outside the map bounds.");
        }
    }

    private static bool InsideMap(float value)
    {
        return MapBounds.Inside(value);
    }
}
