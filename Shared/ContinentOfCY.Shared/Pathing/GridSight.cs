using System;

namespace ContinentOfCY.Shared.Pathing
{
    public static class GridSight
    {
        private const float SampleStep = 0.5f;

        public static bool Clear(WalkGrid grid, Waypoint from, Waypoint to)
        {
            var dx = to.X - from.X;
            var dz = to.Z - from.Z;
            var distance = (float)Math.Sqrt((dx * dx) + (dz * dz));
            if (distance <= 0.001f)
            {
                return Walkable(grid, from.X, from.Z);
            }

            return SamplesClear(grid, from, dx, dz, distance);
        }

        private static bool SamplesClear(WalkGrid grid, Waypoint from, float dx, float dz, float distance)
        {
            var steps = Math.Max(1, (int)Math.Ceiling(distance / SampleStep));
            for (var i = 0; i <= steps; i++)
            {
                if (!SampleWalkable(grid, from, dx, dz, i, steps))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool SampleWalkable(WalkGrid grid, Waypoint from, float dx, float dz, int index, int steps)
        {
            var t = index / (float)steps;
            return Walkable(grid, from.X + (dx * t), from.Z + (dz * t));
        }

        private static bool Walkable(WalkGrid grid, float x, float z)
        {
            return grid.Walkable(grid.ToCell(x, z));
        }
    }
}
