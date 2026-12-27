using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class CombatHit
{
    public static CombatEvent? TryApply(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatApply apply)
    {
        if (!CombatResolver.CanStrike(attacker, target, skill.Range, apply.Grid))
        {
            return null;
        }

        return Land(attacker, target, skill, apply);
    }

    public static CombatEvent? TryLand(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatApply apply)
    {
        return TryDamage(attacker, target, skill, apply);
    }

    public static CombatEvent? TryDamage(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatApply apply)
    {
        if (!CombatResolver.CanHurt(target))
        {
            return null;
        }

        return Land(attacker, target, skill, apply);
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

    private static CombatEvent? Land(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatApply apply)
    {
        var amount = PvmStrike.Resolve(attacker, target, skill, apply.Roll);
        if (amount < 1)
        {
            return Miss(attacker, target, skill, apply);
        }

        return Hurt(new CombatLand(attacker, target, skill, apply), amount);
    }

    private static CombatEvent Miss(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatApply apply)
    {
        apply.Aggro.NoteHit(target, attacker);
        return Event(attacker, target, skill.Id, 0);
    }

    private static CombatEvent? Hurt(CombatLand land, int amount)
    {
        var damage = CombatResolver.TryDamage(land.Target, amount);
        if (damage == null)
        {
            return null;
        }

        Note(land.Attacker, land.Target, land.Apply);
        return Event(land.Attacker, land.Target, land.Skill.Id, damage.Value);
    }

    private readonly record struct CombatLand(
        WorldEntity Attacker,
        WorldEntity Target,
        SkillDef Skill,
        CombatApply Apply);

    private static void Note(WorldEntity attacker, WorldEntity target, CombatApply apply)
    {
        NoteKiller(attacker, target);
        apply.Presence.NoteDeath(target, apply.NowMs);
        apply.Aggro.NoteHit(target, attacker);
    }

    private static void NoteKiller(WorldEntity attacker, WorldEntity target)
    {
        if (attacker.Kind == EntityKind.Player && target.Kind == EntityKind.Monster)
        {
            target.LastHitPlayerId = attacker.Id;
        }
    }
}
