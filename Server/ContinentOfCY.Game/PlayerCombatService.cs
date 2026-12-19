using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class PlayerCombatService
{
    private readonly GameWorld _world;
    private readonly CombatLockBook _locks;
    private readonly CombatFire _fire;
    private readonly CombatChase _chase;
    private readonly List<int> _active = new();

    public PlayerCombatService(GameWorld world, CombatLockBook locks, CombatFire fire, CombatChase chase)
    {
        _world = world;
        _locks = locks;
        _fire = fire;
        _chase = chase;
    }

    public void SetStance(WorldEntity attacker, byte stance)
    {
        if (WeaponStance.IsKnown(stance))
        {
            attacker.WeaponStance = stance;
        }
    }

    public bool TryLock(WorldEntity attacker, AttackIntent intent)
    {
        if (!CanLock(attacker, intent, out var skillId) || !_locks.TryGet(attacker, out var combatLock))
        {
            return false;
        }

        combatLock.TargetId = intent.TargetId;
        combatLock.SkillId = skillId;
        combatLock.Active = true;
        combatLock.Chase.ClearPath();
        _world.Moves.Halt(attacker);
        return true;
    }

    public void Cancel(WorldEntity attacker)
    {
        if (!_locks.TryGet(attacker, out var combatLock))
        {
            return;
        }

        combatLock.Active = false;
        combatLock.Chase.ClearPath();
    }

    public void Tick(long nowMs, float deltaSeconds, List<CombatEvent> hits, List<ProjectileEvent> shots)
    {
        var tick = new CombatTick(nowMs, deltaSeconds, hits, shots);
        _locks.CopyActive(_active);
        foreach (var id in _active)
        {
            TickOne(id, tick);
        }
    }

    private bool CanLock(WorldEntity attacker, AttackIntent intent, out int skillId)
    {
        skillId = StandardAttack.Resolve(intent.SkillId, attacker.WeaponStance);
        return attacker.Present
            && attacker.Hp > 0
            && SkillCatalog.IsKnown(skillId)
            && ValidTarget(attacker, intent.TargetId);
    }

    private bool ValidTarget(WorldEntity attacker, int targetId)
    {
        var target = _world.Find(targetId);
        return CombatResolver.CanHurt(target) && Interest.IsNearby(attacker, target!);
    }

    private void TickOne(int attackerId, CombatTick tick)
    {
        if (!TryLiveLock(attackerId, out var attacker, out var combatLock))
        {
            return;
        }

        Advance(attacker, combatLock, tick);
    }

    private bool TryLiveLock(int attackerId, out WorldEntity attacker, out CombatLock combatLock)
    {
        attacker = _world.Find(attackerId)!;
        combatLock = null!;
        return attacker != null && _locks.TryGet(attacker, out combatLock) && combatLock.Active;
    }

    private void Advance(WorldEntity attacker, CombatLock combatLock, CombatTick tick)
    {
        if (!TryReady(attacker, combatLock, out var target, out var skill))
        {
            Drop(attacker, combatLock);
            return;
        }

        RefreshStandard(attacker, combatLock);
        if (!SkillCatalog.TryGet(combatLock.SkillId, out skill))
        {
            Drop(attacker, combatLock);
            return;
        }

        _chase.Steer(attacker, target, skill, combatLock);
        CombatAim.Turn(attacker, target, skill, tick.DeltaSeconds);
        var fired = _fire.TryFire(attacker, target, skill, tick);
        DropIfDone(attacker, combatLock, skill, fired);
    }

    private static void RefreshStandard(WorldEntity attacker, CombatLock combatLock)
    {
        if (SkillCatalog.IsStandard(combatLock.SkillId))
        {
            combatLock.SkillId = StandardAttack.SkillFor(attacker.WeaponStance);
        }
    }

    private bool TryReady(WorldEntity attacker, CombatLock combatLock, out WorldEntity target, out SkillDef skill)
    {
        target = _world.Find(combatLock.TargetId)!;
        skill = null!;
        return attacker.Present
            && attacker.Hp > 0
            && CombatResolver.CanHurt(target)
            && Interest.IsNearby(attacker, target)
            && SkillCatalog.TryGet(combatLock.SkillId, out skill);
    }

    private void DropIfDone(WorldEntity attacker, CombatLock combatLock, SkillDef skill, bool fired)
    {
        if (fired && !skill.RepeatWhileLocked)
        {
            Drop(attacker, combatLock);
        }
    }

    private void Drop(WorldEntity attacker, CombatLock combatLock)
    {
        combatLock.Active = false;
        combatLock.Chase.ClearPath();
        AggroSteer.Hold(attacker);
    }
}
