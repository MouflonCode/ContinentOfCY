namespace ContinentOfCY.Game;

public static class MonsterDamage
{
    public static int Amount(WorldEntity monster)
    {
        var scaled = monster.BaseAttack * monster.DamageRate;
        if (scaled <= 0f)
        {
            return 0;
        }

        return Math.Max(1, (int)MathF.Round(scaled));
    }

    public static int RemainingHp(WorldEntity target, int damage)
    {
        return Math.Max(0, target.Hp - damage);
    }
}
