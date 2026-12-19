using System.Collections.Generic;
using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Pathing;
using UnityEngine;

public sealed class LocalChase
{
    private readonly WalkGrid _grid = new WalkGrid();
    private readonly PathFinder _paths;
    private readonly List<Waypoint> _found = new List<Waypoint>();

    public LocalChase()
    {
        _paths = new PathFinder(_grid);
    }

    public bool TryPredict(LocalChaseQuery query, List<Vector3> path)
    {
        path.Clear();
        var from = Point(query.Self);
        var aim = Point(query.Target);
        if (AttackStand.CanFire(_grid, from, aim, query.Skill.Range))
        {
            query.Hold();
            return true;
        }

        if (!AttackStand.TryFind(_grid, from, aim, query.Skill.Range, out var stand))
        {
            query.Hold();
            return true;
        }

        return Walk(from, stand, query, path);
    }

    private bool Walk(Waypoint from, Waypoint stand, LocalChaseQuery query, List<Vector3> path)
    {
        query.Goal = new Vector3(stand.X, 1f, stand.Z);
        if (GridSight.Clear(_grid, from, stand))
        {
            query.Direct = true;
            return true;
        }

        return BuildPath(from, stand, path);
    }

    private bool BuildPath(Waypoint from, Waypoint stand, List<Vector3> path)
    {
        if (!_paths.TryFind(new PathQuery(from, stand), _found))
        {
            return false;
        }

        Write(path);
        return path.Count > 0;
    }

    private void Write(List<Vector3> path)
    {
        path.Clear();
        for (var i = 0; i < _found.Count; i++)
        {
            path.Add(new Vector3(_found[i].X, 1f, _found[i].Z));
        }
    }

    private static Waypoint Point(Vector3 point)
    {
        return new Waypoint(point.x, point.z);
    }
}

public sealed class LocalChaseQuery
{
    public LocalChaseQuery(Vector3 self, Vector3 target, SkillDef skill)
    {
        Self = self;
        Target = target;
        Skill = skill;
        Goal = target;
    }

    public Vector3 Self { get; }
    public Vector3 Target { get; }
    public SkillDef Skill { get; }
    public Vector3 Goal { get; set; }
    public bool HoldStill { get; private set; }
    public bool Direct { get; set; }

    public void Hold()
    {
        HoldStill = true;
    }
}
