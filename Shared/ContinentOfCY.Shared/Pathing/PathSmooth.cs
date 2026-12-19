using System.Collections.Generic;

namespace ContinentOfCY.Shared.Pathing
{
    public static class PathSmooth
    {
        public static void Pull(WalkGrid grid, Waypoint start, List<Waypoint> path, List<Waypoint> pulled)
        {
            pulled.Clear();
            if (path.Count <= 1)
            {
                pulled.AddRange(path);
                CopyBack(path, pulled);
                return;
            }

            WritePulled(grid, start, path, pulled);
            CopyBack(path, pulled);
        }

        private static void WritePulled(WalkGrid grid, Waypoint start, List<Waypoint> path, List<Waypoint> pulled)
        {
            var anchor = start;
            var index = 0;
            while (index < path.Count)
            {
                var farthest = FarthestVisible(grid, anchor, path, index);
                pulled.Add(path[farthest]);
                anchor = path[farthest];
                index = farthest + 1;
            }
        }

        private static int FarthestVisible(WalkGrid grid, Waypoint anchor, List<Waypoint> path, int index)
        {
            for (var i = path.Count - 1; i > index; i--)
            {
                if (GridSight.Clear(grid, anchor, path[i]))
                {
                    return i;
                }
            }

            return index;
        }

        private static void CopyBack(List<Waypoint> path, List<Waypoint> pulled)
        {
            path.Clear();
            path.AddRange(pulled);
        }
    }
}
