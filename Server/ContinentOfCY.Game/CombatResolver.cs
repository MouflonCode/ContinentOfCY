using ContinentOfCY.Shared.Combat;

namespace ContinentOfCY.Game;

public static class CombatResolver
{
    public const float AttackRange = 2.5f;
    public const int BasicDamage = 12;

    public static bool TryHit(WorldEntity attacker, WorldEntity target, SkillDef skill, out int damage)
    {
        damage = 0;
        if (!CanHurt(target) || !Within(attacker, target, skill.Range))
        {
            return false;
        }

        return Apply(target, skill.Damage, out damage);
    }

    public static bool TryDamage(WorldEntity target, int amount, out int damage)
    {
        damage = 0;
        if (!CanHurt(target))
        {
            return false;
        }

        return Apply(target, amount, out damage);
    }

    private static bool Apply(WorldEntity target, int amount, out int damage)
    {
        damage = amount < 1 ? 1 : amount;
        target.Hp = Math.Max(0, target.Hp - damage);
        return true;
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
}
