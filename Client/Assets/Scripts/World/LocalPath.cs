using System.Collections.Generic;
using ContinentOfCY.Shared.Pathing;
using UnityEngine;

public sealed class LocalPath
{
    private readonly PathFinder _paths = new PathFinder(new WalkGrid());
    private readonly List<Waypoint> _found = new List<Waypoint>();

    public bool TryBuild(Vector3 start, Vector3 goal, List<Vector3> path)
    {
        path.Clear();
        var query = new PathQuery(new Waypoint(start.x, start.z), new Waypoint(goal.x, goal.z));
        if (!_paths.TryFind(query, _found))
        {
            return false;
        }

        Write(path);
        return path.Count > 0;
    }

    private void Write(List<Vector3> path)
    {
        for (var i = 0; i < _found.Count; i++)
        {
            path.Add(new Vector3(_found[i].X, 1f, _found[i].Z));
        }
    }
}
