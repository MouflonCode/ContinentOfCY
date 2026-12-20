using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class LineFire
{
    private readonly GameWorld _world;
    private readonly WalkGrid _grid;
    private readonly PresenceService _presence;
    private readonly AggroService _aggro;
    private readonly ICombatRoll _roll;
    private readonly List<int> _nearby = new();
    private readonly List<LineCandidate> _hits = new();

    public LineFire(
        GameWorld world,
        WalkGrid grid,
        PresenceService presence,
        AggroService aggro,
        ICombatRoll? roll = null)
    {
        _world = world;
        _grid = grid;
        _presence = presence;
        _aggro = aggro;
        _roll = roll ?? CombatRoll.Shared;
    }

    public void Strike(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatTick tick)
    {
        var sweep = Build(attacker, target, skill);
        Collect(sweep);
        Apply(sweep, tick);
        tick.Shots.Add(CombatLaunch.Shot(attacker, target, skill, 180));
    }

    private LineSweep Build(WorldEntity attacker, WorldEntity target, SkillDef skill)
    {
        LineCast.Segment(_grid, CombatResolver.Point(attacker), CombatResolver.Point(target), skill.Range, out var start, out var end);
        return new LineSweep(attacker, skill, start, end);
    }

    private void Collect(LineSweep sweep)
    {
        _hits.Clear();
        _world.QueryAt(CombatResolver.Point(sweep.Attacker), sweep.Skill.Range + sweep.Skill.Width + LineOverlap.BodyRadius, _nearby);
        foreach (var id in _nearby)
        {
            Consider(sweep, id);
        }

        _hits.Sort(CompareAlong);
    }

    private void Consider(LineSweep sweep, int id)
    {
        var monster = _world.Find(id);
        if (!sweep.CanHit(monster))
        {
            return;
        }

        _hits.Add(new LineCandidate(monster!, LineOverlap.Along(Point(monster!), Point(sweep.Start), Point(sweep.End))));
    }

    private void Apply(LineSweep sweep, CombatTick tick)
    {
        var pierce = sweep.Skill.Pierce < 1 ? 1 : sweep.Skill.Pierce;
        var apply = new CombatApply(_presence, _aggro, _grid, tick.NowMs, _roll);
        for (var i = 0; i < _hits.Count && i < pierce; i++)
        {
            HitOne(sweep, _hits[i].Monster, apply, tick);
        }
    }

    private static void HitOne(LineSweep sweep, WorldEntity monster, CombatApply apply, CombatTick tick)
    {
        var hit = CombatHit.TryDamage(sweep.Attacker, monster, sweep.Skill, apply);
        if (hit != null)
        {
            tick.Hits.Add(hit);
        }
    }

    private static int CompareAlong(LineCandidate a, LineCandidate b)
    {
        return a.Along.CompareTo(b.Along);
    }

    private static CombatPoint Point(WorldEntity entity)
    {
        return new CombatPoint(entity.X, entity.Z);
    }

    private static CombatPoint Point(Waypoint point)
    {
        return new CombatPoint(point.X, point.Z);
    }

    private readonly record struct LineCandidate(WorldEntity Monster, float Along);

    private readonly record struct LineSweep(WorldEntity Attacker, SkillDef Skill, Waypoint Start, Waypoint End)
    {
        public bool CanHit(WorldEntity? monster)
        {
            return monster != null
                && monster.Kind == EntityKind.Monster
                && monster.Id != Attacker.Id
                && CombatResolver.CanHurt(monster)
                && LineOverlap.Hits(Point(monster), Point(Start), Point(End), Skill.Width);
        }
    }
}
