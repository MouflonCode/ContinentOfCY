using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public static class CombatResolver
{
    public const float AttackRange = 2.5f;
    public const int BasicDamage = 12;

    public static int? TryHit(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatApply apply)
    {
        if (!CanStrike(attacker, target, skill.Range, apply.Grid))
        {
            return null;
        }

        return Apply(target, skill.Damage);
    }

    public static int? TryDamage(WorldEntity target, int amount)
    {
        if (!CanHurt(target))
        {
            return null;
        }

        return Apply(target, amount);
    }

    public static bool CanStrike(WorldEntity attacker, WorldEntity target, float range, WalkGrid grid)
    {
        return CanHurt(target)
            && Within(attacker, target, range)
            && CombatSight.Clear(grid, Point(attacker), Point(target));
    }

    public static bool CanHurt(WorldEntity? target)
    {
        return target != null && target.Present && target.Hp > 0;
    }

    public static bool Within(WorldEntity attacker, WorldEntity target, float range)
    {
        var dx = attacker.X - target.X;
        var dz = attacker.Z - target.Z;
        return (dx * dx) + (dz * dz) <= range * range;
    }

    public static Waypoint Point(WorldEntity entity)
    {
        return new Waypoint(entity.X, entity.Z);
    }

    private static int Apply(WorldEntity target, int amount)
    {
        var damage = amount < 1 ? 1 : amount;
        target.Hp = Math.Max(0, target.Hp - damage);
        return damage;
    }
}
