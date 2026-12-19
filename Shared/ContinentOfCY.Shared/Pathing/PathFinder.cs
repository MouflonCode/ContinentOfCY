using System.Collections.Generic;

namespace ContinentOfCY.Shared.Pathing
{
    public sealed class PathFinder
    {
        public const int NodeBudget = 4096;
        private readonly WalkGrid _grid;
        private readonly PathSearch _search;
        private readonly List<GridCoord> _cells = new List<GridCoord>();
        private readonly List<Waypoint> _pulled = new List<Waypoint>();

        public PathFinder(WalkGrid grid)
        {
            _grid = grid;
            _search = new PathSearch(grid);
        }

        public bool TryFind(PathQuery query, List<Waypoint> path)
        {
            path.Clear();
            if (!TryOpen(query.Start, out var startPoint) || !TryOpen(ClampedGoal(query.Goal), out var goal))
            {
                return false;
            }

            var start = _grid.ToCell(startPoint.X, startPoint.Z);
            if (SameCell(start, _grid.ToCell(goal.X, goal.Z)))
            {
                path.Add(goal);
                return true;
            }

            if (!_search.TryFind(start, _grid.ToCell(goal.X, goal.Z), NodeBudget, _cells))
            {
                return false;
            }

            WriteWaypoints(goal, path);
            PathSmooth.Pull(_grid, query.Start, path, _pulled);
            return path.Count > 0;
        }

        private void WriteWaypoints(Waypoint goal, List<Waypoint> path)
        {
            for (var i = 1; i < _cells.Count - 1; i++)
            {
                path.Add(_grid.ToWorld(_cells[i]));
            }

            path.Add(goal);
        }

        private bool TryOpen(Waypoint point, out Waypoint open)
        {
            return GridOpen.TryNearest(_grid, point.X, point.Z, out open);
        }

        private static Waypoint ClampedGoal(Waypoint goal)
        {
            return new Waypoint(MapLimits.Clamp(goal.X), MapLimits.Clamp(goal.Z));
        }

        private static bool SameCell(GridCoord start, GridCoord goal)
        {
            return start.X == goal.X && start.Z == goal.Z;
        }
    }
}
