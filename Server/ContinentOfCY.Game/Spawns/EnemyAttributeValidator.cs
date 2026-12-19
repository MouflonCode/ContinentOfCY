namespace ContinentOfCY.Game;

public static class EnemyAttributeValidator
{
    public static void Validate(string mapId, string spawnId, EnemyAttributes enemy)
    {
        RequireName(mapId, spawnId, enemy.Name);
        RequireLevel(mapId, spawnId, enemy.Level);
        RequireHealth(mapId, spawnId, enemy.MaxHp);
        RequireAttack(mapId, spawnId, enemy);
        EnemyRangeValidator.Validate(mapId, spawnId, enemy);
    }

    private static void RequireName(string mapId, string spawnId, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new SpawnConfigException($"Spawn '{spawnId}' on map '{mapId}' needs an enemy name.");
        }
    }

    private static void RequireLevel(string mapId, string spawnId, int level)
    {
        if (level < 1)
        {
            throw new SpawnConfigException($"Spawn '{spawnId}' on map '{mapId}' needs enemy level of at least 1.");
        }
    }

    private static void RequireHealth(string mapId, string spawnId, int maxHp)
    {
        if (maxHp < 1)
        {
            throw new SpawnConfigException($"Spawn '{spawnId}' on map '{mapId}' needs enemy maxHp greater than 0.");
        }
    }

    private static void RequireAttack(string mapId, string spawnId, EnemyAttributes enemy)
    {
        if (enemy.BaseAttack < 0 || enemy.DamageRate < 0f)
        {
            throw new SpawnConfigException(
                $"Spawn '{spawnId}' on map '{mapId}' cannot have negative baseAttack or damageRate.");
        }
    }
}
