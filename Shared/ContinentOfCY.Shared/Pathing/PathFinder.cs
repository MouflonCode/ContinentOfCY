using System.Collections.Generic;

namespace ContinentOfCY.Shared.Pathing
{
    public sealed class PathFinder
    {
        public const int NodeBudget = 4096;
        private readonly WalkGrid _grid;
        private readonly PathSearch _search;
        private readonly List<GridCoord> _cells = new List<GridCoord>();

        public PathFinder(WalkGrid grid)
        {
            _grid = grid;
            _search = new PathSearch(grid);
        }

        public bool TryFind(PathQuery query, List<Waypoint> path)
        {
            path.Clear();
            var start = _grid.ToCell(query.Start.X, query.Start.Z);
            var goal = ClampedGoal(query.Goal);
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
