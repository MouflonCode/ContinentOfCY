using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class CombatHit
{
    public static CombatEvent? TryApply(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatApply apply)
    {
        if (!CombatResolver.TryHit(attacker, target, skill, out var damage))
        {
            return null;
        }

        Note(attacker, target, apply);
        return Event(attacker, target, skill.Id, damage);
    }

    public static CombatEvent? TryLand(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatApply apply)
    {
        if (!CombatResolver.TryDamage(target, skill.Damage, out var damage))
        {
            return null;
        }

        Note(attacker, target, apply);
        return Event(attacker, target, skill.Id, damage);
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
