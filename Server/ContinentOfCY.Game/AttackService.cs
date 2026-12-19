using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class AttackService
{
    private readonly GameWorld _world;
    private readonly CombatSettings _settings;

    public AttackService(GameWorld world, CombatSettings settings)
    {
        _world = world;
        _settings = settings;
    }

    public CombatEvent? TryAttack(WorldEntity attacker, AttackIntent intent, long nowMs)
    {
        if (!CanSwing(attacker, intent, nowMs))
        {
            return null;
        }

        var target = _world.Find(intent.TargetId);
        if (target == null || !CombatResolver.TryHit(attacker, target, out var damage))
        {
            return null;
        }

        attacker.NextAttackMs = nowMs + _settings.CooldownMs(attacker, intent.SkillId);
        return HitEvent(attacker, target, damage);
    }

    private bool CanSwing(WorldEntity attacker, AttackIntent intent, long nowMs)
    {
        return SkillCatalog.IsKnown(intent.SkillId)
            && CombatTiming.IsReady(nowMs, attacker.NextAttackMs);
    }

    private static CombatEvent HitEvent(WorldEntity attacker, WorldEntity target, int damage)
    {
        return new CombatEvent
        {
            AttackerId = attacker.Id,
            TargetId = target.Id,
            Damage = damage,
            TargetHp = target.Hp
        };
    }
}
