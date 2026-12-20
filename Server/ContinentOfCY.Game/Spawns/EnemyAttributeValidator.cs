namespace ContinentOfCY.Game;

public static class EnemyAttributeValidator
{
    public static void Validate(string mapId, string spawnId, EnemyAttributes enemy)
    {
        var spawn = new SpawnLabel(mapId, spawnId);
        RequireName(spawn, enemy.Name);
        RequireLevel(spawn, enemy.Level);
        RequireHealth(spawn, enemy.MaxHp);
        RequireAttack(spawn, enemy);
        RequireCombatStats(spawn, enemy);
        EnemyRangeValidator.Validate(mapId, spawnId, enemy);
    }

    private static void RequireName(SpawnLabel spawn, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw spawn.Fail("needs an enemy name.");
        }
    }

    private static void RequireLevel(SpawnLabel spawn, int level)
    {
        if (level < 1)
        {
            throw spawn.Fail("needs enemy level of at least 1.");
        }
    }

    private static void RequireHealth(SpawnLabel spawn, int maxHp)
    {
        if (maxHp < 1)
        {
            throw spawn.Fail("needs enemy maxHp greater than 0.");
        }
    }

    private static void RequireAttack(SpawnLabel spawn, EnemyAttributes enemy)
    {
        if (enemy.BaseAttack < 0 || enemy.DamageRate < 0f)
        {
            throw spawn.Fail("cannot have negative baseAttack or damageRate.");
        }
    }

    private static void RequireCombatStats(SpawnLabel spawn, EnemyAttributes enemy)
    {
        if (HasNegativeCombatStat(enemy))
        {
            throw spawn.Fail(
                "cannot have negative maxMp, defense, defenseRate, magicDefense, itemRate, or moneyRate.");
        }
    }

    private static bool HasNegativeCombatStat(EnemyAttributes enemy)
    {
        return enemy.MaxMp < 0
            || enemy.Defense < 0
            || enemy.DefenseRate < 0
            || enemy.MagicDefense < 0
            || enemy.ItemRate < 0f
            || enemy.MoneyRate < 0f;
    }
}
