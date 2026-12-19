namespace ContinentOfCY.Game;

public static class SpawnConfigValidator
{
    public static void Validate(SpawnCatalog catalog)
    {
        RequireMaps(catalog);
        RequireUniqueMapIds(catalog);
        RequireLiveMap(catalog);
        ValidateMaps(catalog);
        RequireLiveCap(catalog);
    }

    private static void RequireMaps(SpawnCatalog catalog)
    {
        if (catalog.Maps.Count == 0)
        {
            throw new SpawnConfigException("Spawn config must list at least one map.");
        }
    }

    private static void RequireUniqueMapIds(SpawnCatalog catalog)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var map in catalog.Maps)
        {
            RequireMapId(map.Id);
            if (!seen.Add(map.Id))
            {
                throw new SpawnConfigException($"Spawn config repeats map id '{map.Id}'.");
            }
        }
    }

    private static void RequireMapId(string mapId)
    {
        if (string.IsNullOrWhiteSpace(mapId))
        {
            throw new SpawnConfigException("Spawn config map id is required.");
        }
    }

    private static void RequireLiveMap(SpawnCatalog catalog)
    {
        if (catalog.FindMap(SpawnLimits.LiveMapId) == null)
        {
            throw new SpawnConfigException($"Spawn config must include the live map '{SpawnLimits.LiveMapId}'.");
        }
    }

    private static void ValidateMaps(SpawnCatalog catalog)
    {
        foreach (var map in catalog.Maps)
        {
            MapSpawnValidator.Validate(map);
        }
    }

    private static void RequireLiveCap(SpawnCatalog catalog)
    {
        var live = catalog.FindMap(SpawnLimits.LiveMapId);
        if (live != null && live.LiveCount() > SpawnLimits.MaxLiveEnemies)
        {
            throw new SpawnConfigException(
                $"Live enemy count {live.LiveCount()} exceeds the cap of {SpawnLimits.MaxLiveEnemies}.");
        }
    }
}
