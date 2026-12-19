using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class CombatHit
{
    public static CombatEvent? TryApply(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatApply apply)
    {
        var damage = CombatResolver.TryHit(attacker, target, skill, apply);
        if (damage == null)
        {
            return null;
        }

        Note(attacker, target, apply);
        return Event(attacker, target, skill.Id, damage.Value);
    }

    public static CombatEvent? TryLand(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatApply apply)
    {
        return TryDamage(attacker, target, skill, apply);
    }

    public static CombatEvent? TryDamage(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatApply apply)
    {
        var damage = CombatResolver.TryDamage(target, skill.Damage);
        if (damage == null)
        {
            return null;
        }

        Note(attacker, target, apply);
        return Event(attacker, target, skill.Id, damage.Value);
    }

    public static CombatEvent Event(WorldEntity attacker, WorldEntity target, int skillId, int damage)
    {
        return new CombatEvent
        {
            AttackerId = attacker.Id,
            TargetId = target.Id,
            Damage = damage,
            TargetHp = target.Hp,
            SkillId = skillId
        };
    }

    private static void Note(WorldEntity attacker, WorldEntity target, CombatApply apply)
    {
        apply.Presence.NoteDeath(target, apply.NowMs);
        apply.Aggro.NoteHit(target, attacker);
    }
}
