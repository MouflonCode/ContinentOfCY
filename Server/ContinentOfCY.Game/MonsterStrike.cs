using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class MonsterStrike
{
    public static CombatEvent? TryHit(
        WorldEntity monster,
        WorldEntity target,
        CombatSettings settings,
        long nowMs)
    {
        if (!CanSwing(monster, target, nowMs))
        {
            return null;
        }

        var damage = MonsterDamage.Amount(monster);
        if (damage <= 0)
        {
            return null;
        }

        monster.NextAttackMs = nowMs + settings.CooldownMs(monster, SkillId.BasicAttack);
        target.Hp = MonsterDamage.RemainingHp(target, damage);
        return HitEvent(monster, target, damage);
    }

    private static bool CanSwing(WorldEntity monster, WorldEntity target, long nowMs)
    {
        return AggroRules.IsPlayerTarget(target)
            && AggroRules.InStrikeRange(monster, target)
            && CombatTiming.IsReady(nowMs, monster.NextAttackMs);
    }

    private static CombatEvent HitEvent(WorldEntity monster, WorldEntity target, int damage)
    {
        return new CombatEvent
        {
            AttackerId = monster.Id,
            TargetId = target.Id,
            Damage = damage,
            TargetHp = target.Hp,
            SkillId = SkillId.BasicAttack
        };
    }
}
