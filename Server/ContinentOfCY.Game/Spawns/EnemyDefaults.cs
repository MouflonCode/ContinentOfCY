namespace ContinentOfCY.Game;

public static class EnemyDefaults
{
    public const float AggroRadius = 6f;
    public const float LeashRadius = 12f;
    public const float HomeRadius = 16f;
    public const float MoveSpeed = 3.5f;
    public const float MaxAggroRadius = Interest.Radius;

    public static void Fill(EnemyAttributes enemy)
    {
        enemy.AggroRadius = Pick(enemy.AggroRadius, AggroRadius);
        enemy.LeashRadius = Pick(enemy.LeashRadius, LeashRadius);
        enemy.HomeRadius = Pick(enemy.HomeRadius, HomeRadius);
        enemy.MoveSpeed = Pick(enemy.MoveSpeed, MoveSpeed);
    }

    private static float Pick(float value, float fallback)
    {
        return value > 0f ? value : fallback;
    }
}
