using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class ChasePath
{
    private readonly WalkGrid _grid;
    private readonly PathFinder _paths;
    private readonly List<Waypoint> _found = new();

    public ChasePath(WalkGrid grid, PathFinder paths)
    {
        _grid = grid;
        _paths = paths;
    }

    public WalkGrid Grid => _grid;

    public void Toward(WorldEntity mover, Waypoint goal, PathCursor cursor)
    {
        if (GridSight.Clear(_grid, new Waypoint(mover.X, mover.Z), goal))
        {
            cursor.ClearPath();
            AggroSteer.Toward(mover, goal.X, goal.Z);
            return;
        }

        Follow(mover, goal, cursor);
    }

    private void Follow(WorldEntity mover, Waypoint goal, PathCursor cursor)
    {
        var query = new PathQuery(new Waypoint(mover.X, mover.Z), goal);
        if (!_paths.TryFind(query, _found))
        {
            AggroSteer.Hold(mover);
            return;
        }

        cursor.Replace(_found);
        PathFollower.Aim(mover, cursor);
    }
}
