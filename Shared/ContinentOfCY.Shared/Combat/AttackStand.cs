using System;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Shared.Combat
{
    public static class AttackStand
    {
        public static bool CanFire(WalkGrid grid, Waypoint from, Waypoint target, float range)
        {
            return CombatSight.CanHit(grid, from, target, range);
        }

        public static bool TryFind(WalkGrid grid, Waypoint from, Waypoint target, float range, out Waypoint stand)
        {
            if (CanFire(grid, from, target, range))
            {
                stand = from;
                return true;
            }

            return TrySearch(grid, from, target, range, out stand);
        }

        private static bool TrySearch(WalkGrid grid, Waypoint from, Waypoint target, float range, out Waypoint stand)
        {
            stand = from;
            var best = float.MaxValue;
            var found = false;
            var origin = grid.ToCell(target.X, target.Z);
            var radius = (int)Math.Ceiling(range / WalkGrid.CellSize) + 1;
            for (var dz = -radius; dz <= radius; dz++)
            {
                found |= SearchRow(grid, from, target, range, origin, dz, radius, ref stand, ref best);
            }

            return found;
        }

        private static bool SearchRow(
            WalkGrid grid,
            Waypoint from,
            Waypoint target,
            float range,
            GridCoord origin,
            int dz,
            int radius,
            ref Waypoint stand,
            ref float best)
        {
            var found = false;
            for (var dx = -radius; dx <= radius; dx++)
            {
                found |= Consider(grid, from, target, range, new GridCoord(origin.X + dx, origin.Z + dz), ref stand, ref best);
            }

            return found;
        }

        private static bool Consider(
            WalkGrid grid,
            Waypoint from,
            Waypoint target,
            float range,
            GridCoord cell,
            ref Waypoint stand,
            ref float best)
        {
            if (!grid.Walkable(cell))
            {
                return false;
            }

            var candidate = grid.ToWorld(cell);
            if (!CanFire(grid, candidate, target, range))
            {
                return false;
            }

            return KeepNearer(from, candidate, ref stand, ref best);
        }

        private static bool KeepNearer(Waypoint from, Waypoint candidate, ref Waypoint stand, ref float best)
        {
            var distance = DistanceSq(from, candidate);
            if (distance >= best)
            {
                return false;
            }

            best = distance;
            stand = candidate;
            return true;
        }

        private static float DistanceSq(Waypoint a, Waypoint b)
        {
            var dx = a.X - b.X;
            var dz = a.Z - b.Z;
            return (dx * dx) + (dz * dz);
        }
    }
}
