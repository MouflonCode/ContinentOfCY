using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class ProjectileService
{
    private readonly GameWorld _world;
    private readonly PresenceService _presence;
    private readonly AggroService _aggro;
    private readonly WalkGrid _grid;
    private readonly ICombatRoll _roll;
    private readonly List<ProjectileShot> _shots = new();

    public ProjectileService(
        GameWorld world,
        PresenceService presence,
        AggroService aggro,
        WalkGrid grid,
        ICombatRoll? roll = null)
    {
        _world = world;
        _presence = presence;
        _aggro = aggro;
        _grid = grid;
        _roll = roll ?? CombatRoll.Shared;
    }

    public void Add(ProjectileShot shot)
    {
        _shots.Add(shot);
    }

    public void Tick(long nowMs, List<CombatEvent> hits)
    {
        for (var i = _shots.Count - 1; i >= 0; i--)
        {
            LandIfDue(_shots[i], i, nowMs, hits);
        }
    }

    private void LandIfDue(ProjectileShot shot, int index, long nowMs, List<CombatEvent> hits)
    {
        if (nowMs < shot.ArriveMs)
        {
            return;
        }

        _shots.RemoveAt(index);
        TryLand(shot, nowMs, hits);
    }

    private void TryLand(ProjectileShot shot, long nowMs, List<CombatEvent> hits)
    {
        if (!TryActors(shot, out var attacker, out var target, out var skill))
        {
            return;
        }

        var hit = CombatHit.TryLand(attacker, target, skill, new CombatApply(_presence, _aggro, _grid, nowMs, _roll));
        if (hit != null)
        {
            hits.Add(hit);
        }
    }

    private bool TryActors(ProjectileShot shot, out WorldEntity attacker, out WorldEntity target, out SkillDef skill)
    {
        attacker = _world.Find(shot.AttackerId)!;
        target = _world.Find(shot.TargetId)!;
        skill = null!;
        return attacker != null
            && CombatResolver.CanHurt(target)
            && SkillCatalog.TryGet(shot.SkillId, out skill);
    }
}
