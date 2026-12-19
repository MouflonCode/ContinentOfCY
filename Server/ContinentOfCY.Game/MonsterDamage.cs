using ContinentOfCY.Shared.Messages;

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
        var remaining = target.Hp - damage;
        if (target.Kind == EntityKind.Player)
        {
            return Math.Max(AggroRules.MinPlayerHp, remaining);
        }

        return Math.Max(0, remaining);
    }
}
