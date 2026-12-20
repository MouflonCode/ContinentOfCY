using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class CombatFire
{
    private readonly CombatSettings _settings;
    private readonly PresenceService _presence;
    private readonly AggroService _aggro;
    private readonly CombatDelivery _delivery;
    private readonly ICombatRoll _roll;

    public CombatFire(
        CombatSettings settings,
        PresenceService presence,
        AggroService aggro,
        CombatDelivery delivery,
        ICombatRoll? roll = null)
    {
        _settings = settings;
        _presence = presence;
        _aggro = aggro;
        _delivery = delivery;
        _roll = roll ?? CombatRoll.Shared;
    }

    public bool TryFire(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatTick tick)
    {
        if (!CanFire(attacker, target, skill, tick.NowMs))
        {
            return false;
        }

        attacker.NextAttackMs = tick.NowMs + _settings.CooldownMs(attacker, skill.Id);
        Deliver(attacker, target, skill, tick);
        return true;
    }

    private bool CanFire(WorldEntity attacker, WorldEntity target, SkillDef skill, long nowMs)
    {
        return CombatTiming.IsReady(nowMs, attacker.NextAttackMs)
            && CombatAim.Ready(attacker, target, skill)
            && CombatResolver.CanStrike(attacker, target, skill.Range, _delivery.Grid);
    }

    private void Deliver(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatTick tick)
    {
        if (skill.Delivery == SkillDelivery.Line)
        {
            _delivery.Lines.Strike(attacker, target, skill, tick);
            return;
        }

        if (skill.Delivery == SkillDelivery.Projectile)
        {
            Launch(attacker, target, skill, tick);
            return;
        }

        Strike(attacker, target, skill, tick);
    }

    private void Strike(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatTick tick)
    {
        var hit = CombatHit.TryApply(attacker, target, skill, Apply(tick));
        if (hit != null)
        {
            tick.Hits.Add(hit);
        }
    }

    private void Launch(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatTick tick)
    {
        var travelMs = CombatLaunch.TravelMs(attacker, target, skill);
        _delivery.Projectiles.Add(new ProjectileShot
        {
            AttackerId = attacker.Id,
            TargetId = target.Id,
            SkillId = skill.Id,
            ArriveMs = tick.NowMs + travelMs
        });
        tick.Shots.Add(CombatLaunch.Shot(attacker, target, skill, travelMs));
    }

    private CombatApply Apply(CombatTick tick)
    {
        return new CombatApply(_presence, _aggro, _delivery.Grid, tick.NowMs, _roll);
    }
}
