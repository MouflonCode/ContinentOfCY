using System;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Shared.Combat
{
    public static class LineCast
    {
        public static void Segment(WalkGrid grid, Waypoint from, Waypoint toward, float range, out Waypoint start, out Waypoint end)
        {
            start = from;
            end = Clip(grid, from, FarPoint(from, toward, range));
        }

        public static Waypoint Clip(WalkGrid grid, Waypoint from, Waypoint to)
        {
            var dx = to.X - from.X;
            var dz = to.Z - from.Z;
            var distance = (float)Math.Sqrt((dx * dx) + (dz * dz));
            if (distance <= 0.001f)
            {
                return from;
            }

            return LastClear(grid, from, dx, dz, distance);
        }

        private static Waypoint FarPoint(Waypoint from, Waypoint toward, float range)
        {
            var dx = toward.X - from.X;
            var dz = toward.Z - from.Z;
            var distance = (float)Math.Sqrt((dx * dx) + (dz * dz));
            if (distance <= 0.001f)
            {
                return new Waypoint(from.X, from.Z + range);
            }

            var scale = range / distance;
            return new Waypoint(from.X + (dx * scale), from.Z + (dz * scale));
        }

        private static Waypoint LastClear(WalkGrid grid, Waypoint from, float dx, float dz, float distance)
        {
            var steps = Math.Max(1, (int)Math.Ceiling(distance / 0.5f));
            var last = from;
            for (var i = 1; i <= steps; i++)
            {
                var sample = Sample(from, dx, dz, i, steps);
                if (!grid.Walkable(grid.ToCell(sample.X, sample.Z)))
                {
                    return last;
                }

                last = sample;
            }

            return last;
        }

        private static Waypoint Sample(Waypoint from, float dx, float dz, int index, int steps)
        {
            var t = index / (float)steps;
            return new Waypoint(from.X + (dx * t), from.Z + (dz * t));
        }
    }
}
