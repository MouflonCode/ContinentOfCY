using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public static class MonsterStrike
{
    public static CombatEvent? TryHit(WorldEntity monster, WorldEntity target, CombatSettings settings, MonsterSwing swing)
    {
        if (!CanSwing(monster, target, swing))
        {
            return null;
        }

        var damage = MonsterDamage.Amount(monster);
        if (damage <= 0)
        {
            return null;
        }

        monster.NextAttackMs = swing.NowMs + settings.CooldownMs(monster, SkillId.BasicAttack);
        target.Hp = MonsterDamage.RemainingHp(target, damage);
        return HitEvent(monster, target, damage);
    }

    private static bool CanSwing(WorldEntity monster, WorldEntity target, MonsterSwing swing)
    {
        return AggroRules.IsPlayerTarget(target)
            && AggroRules.CanStrike(monster, target, swing.Grid)
            && CombatTiming.IsReady(swing.NowMs, monster.NextAttackMs);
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

public readonly record struct MonsterSwing(WalkGrid Grid, long NowMs);
