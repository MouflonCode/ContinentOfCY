using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class PvmStrike
{
    public static int Resolve(WorldEntity attacker, WorldEntity target, SkillDef skill, ICombatRoll roll)
    {
        if (target.Kind != EntityKind.Monster)
        {
            return skill.Damage;
        }

        if (!Hits(attacker, target, skill, roll))
        {
            return 0;
        }

        return DamageAfterDefense(skill.Damage, target.Defense);
    }

    public static int DamageAfterDefense(int amount, int defense)
    {
        var reduced = amount - Math.Max(0, defense);
        return reduced < 1 ? 1 : reduced;
    }

    private static bool Hits(WorldEntity attacker, WorldEntity target, SkillDef skill, ICombatRoll roll)
    {
        var defenseRate = EvadeRate(target, skill);
        var attackRate = attacker.AttackRate;
        var attackRoll = roll.NextInclusive(PvmHit.AttackRollMax(attackRate));
        return PvmHit.Succeeds(attackRate, defenseRate, attackRoll, roll.NextPercent());
    }

    private static int EvadeRate(WorldEntity target, SkillDef skill)
    {
        return skill.Kind == SkillKind.Magic ? target.MagicDefense : target.DefenseRate;
    }
}
