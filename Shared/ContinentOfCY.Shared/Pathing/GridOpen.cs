namespace ContinentOfCY.Shared.Pathing
{
    public static class GridOpen
    {
        public static bool TryNearest(WalkGrid grid, float x, float z, out Waypoint open)
        {
            var cell = grid.ToCell(x, z);
            if (grid.Walkable(cell))
            {
                open = new Waypoint(x, z);
                return true;
            }

            return TrySpiral(grid, cell, out open);
        }

        public static Waypoint NearestOrSame(WalkGrid grid, Waypoint point)
        {
            return TryNearest(grid, point.X, point.Z, out var open) ? open : point;
        }

        private static bool TrySpiral(WalkGrid grid, GridCoord origin, out Waypoint open)
        {
            var limit = grid.Width + grid.Height;
            for (var radius = 1; radius <= limit; radius++)
            {
                if (TryRadius(grid, origin, radius, out open))
                {
                    return true;
                }
            }

            open = default;
            return false;
        }

        private static bool TryRadius(WalkGrid grid, GridCoord origin, int radius, out Waypoint open)
        {
            for (var dz = -radius; dz <= radius; dz++)
            {
                for (var dx = -radius; dx <= radius; dx++)
                {
                    if (OnRing(dx, dz, radius) && TryCell(grid, origin.X + dx, origin.Z + dz, out open))
                    {
                        return true;
                    }
                }
            }

            open = default;
            return false;
        }

        private static bool TryCell(WalkGrid grid, int x, int z, out Waypoint open)
        {
            var cell = new GridCoord(x, z);
            if (!grid.Walkable(cell))
            {
                open = default;
                return false;
            }

            open = grid.ToWorld(cell);
            return true;
        }

        private static bool OnRing(int dx, int dz, int radius)
        {
            return Abs(dx) == radius || Abs(dz) == radius;
        }

        private static int Abs(int value)
        {
            return value < 0 ? -value : value;
        }
    }
}
