namespace ContinentOfCY.Game;

public static class EnemyRangeValidator
{
    public static void Validate(string mapId, string spawnId, EnemyAttributes enemy)
    {
        RequirePositive(mapId, spawnId, enemy.AggroRadius, "aggroRadius");
        RequirePositive(mapId, spawnId, enemy.LeashRadius, "leashRadius");
        RequirePositive(mapId, spawnId, enemy.HomeRadius, "homeRadius");
        RequirePositive(mapId, spawnId, enemy.MoveSpeed, "moveSpeed");
        RequireRangeOrder(mapId, spawnId, enemy);
        RequireAggroCap(mapId, spawnId, enemy.AggroRadius);
    }

    private static void RequireRangeOrder(string mapId, string spawnId, EnemyAttributes enemy)
    {
        if (enemy.LeashRadius < enemy.AggroRadius || enemy.HomeRadius < enemy.LeashRadius)
        {
            throw new SpawnConfigException(
                $"Spawn '{spawnId}' on map '{mapId}' needs leashRadius at least aggroRadius and homeRadius at least leashRadius.");
        }
    }

    private static void RequireAggroCap(string mapId, string spawnId, float aggroRadius)
    {
        if (aggroRadius > EnemyDefaults.MaxAggroRadius)
        {
            throw new SpawnConfigException(
                $"Spawn '{spawnId}' on map '{mapId}' cannot have aggroRadius above {EnemyDefaults.MaxAggroRadius}.");
        }
    }

    private static void RequirePositive(string mapId, string spawnId, float value, string field)
    {
        if (value <= 0f)
        {
            throw new SpawnConfigException($"Spawn '{spawnId}' on map '{mapId}' needs {field} greater than 0.");
        }
    }
}
