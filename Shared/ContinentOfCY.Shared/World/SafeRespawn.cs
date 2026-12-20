using System;
using System.Collections.Generic;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Shared.World
{
    public static class SafeRespawn
    {
        public static Waypoint Pick(WalkGrid grid, Random random)
        {
            var cells = WalkableCells(grid);
            if (cells.Count == 0)
            {
                return Fallback(grid);
            }

            return cells[random.Next(cells.Count)];
        }

        public static bool IsWalkableTown(WalkGrid grid, float x, float z)
        {
            return TownBounds.Contains(x, z) && grid.Walkable(grid.ToCell(x, z));
        }

        private static List<Waypoint> WalkableCells(WalkGrid grid)
        {
            var cells = new List<Waypoint>();
            for (var z = 0; z < grid.Height; z++)
            {
                AddRow(grid, cells, z);
            }

            return cells;
        }

        private static void AddRow(WalkGrid grid, List<Waypoint> cells, int z)
        {
            for (var x = 0; x < grid.Width; x++)
            {
                AddIfTownOpen(grid, cells, new GridCoord(x, z));
            }
        }

        private static void AddIfTownOpen(WalkGrid grid, List<Waypoint> cells, GridCoord cell)
        {
            if (!grid.Walkable(cell))
            {
                return;
            }

            var point = grid.ToWorld(cell);
            if (TownBounds.Contains(point.X, point.Z))
            {
                cells.Add(point);
            }
        }

        private static Waypoint Fallback(WalkGrid grid)
        {
            return GridOpen.NearestOrSame(grid, SafeAreas.TownSpawn());
        }
    }
}
