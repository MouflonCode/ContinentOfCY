using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Shared.Combat
{
    public static class CombatSight
    {
        public static bool CanHit(WalkGrid grid, Waypoint from, Waypoint to, float range)
        {
            return CombatRange.Within(Point(from), Point(to), range) && Clear(grid, from, to);
        }

        public static bool Clear(WalkGrid grid, Waypoint from, Waypoint to)
        {
            return GridSight.Clear(grid, from, to);
        }

        public static Waypoint Point(float x, float z)
        {
            return new Waypoint(x, z);
        }

        private static CombatPoint Point(Waypoint point)
        {
            return new CombatPoint(point.X, point.Z);
        }
    }
}
