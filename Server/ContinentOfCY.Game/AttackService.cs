using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class AttackService
{
    private readonly GameWorld _world;
    private readonly CombatSettings _settings;
    private readonly PresenceService _presence;
    private readonly AggroService _aggro;

    public AttackService(GameWorld world, CombatSettings settings, PresenceService presence, AggroService aggro)
    {
        _world = world;
        _settings = settings;
        _presence = presence;
        _aggro = aggro;
    }

    public CombatEvent? TryAttack(WorldEntity attacker, AttackIntent intent, long nowMs)
    {
        if (!CanSwing(attacker, intent, nowMs))
        {
            return null;
        }

        if (!TryTarget(attacker, intent.TargetId, out var target, out var damage))
        {
            return null;
        }

        attacker.NextAttackMs = nowMs + _settings.CooldownMs(attacker, intent.SkillId);
        _presence.NoteDeath(target, nowMs);
        _aggro.NoteHit(target, attacker);
        return HitEvent(attacker, target, damage);
    }

    private bool CanSwing(WorldEntity attacker, AttackIntent intent, long nowMs)
    {
        return SkillCatalog.IsKnown(intent.SkillId)
            && CombatTiming.IsReady(nowMs, attacker.NextAttackMs);
    }

    private bool TryTarget(WorldEntity attacker, int targetId, out WorldEntity target, out int damage)
    {
        damage = 0;
        target = _world.Find(targetId)!;
        if (!CanReach(attacker, target))
        {
            return false;
        }

        return CombatResolver.TryHit(attacker, target, out damage);
    }

    private static bool CanReach(WorldEntity attacker, WorldEntity? target)
    {
        if (target == null)
        {
            return false;
        }

        return Interest.IsNearby(attacker, target);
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
