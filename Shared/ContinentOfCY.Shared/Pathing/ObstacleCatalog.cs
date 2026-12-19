namespace ContinentOfCY.Shared.Pathing
{
    public static class ObstacleCatalog
    {
        public const float DefaultHeight = 2.4f;

        public static readonly ObstacleBox[] Boxes =
        {
            new ObstacleBox(1.55f, 2.45f, 1.15f, 3.85f, DefaultHeight),
            new ObstacleBox(8.2f, 12.5f, -3.2f, -2.2f, DefaultHeight),
            new ObstacleBox(-6.4f, -5.4f, 6f, 11f, DefaultHeight)
        };

        public static void Block(WalkGrid grid)
        {
            for (var i = 0; i < Boxes.Length; i++)
            {
                BlockBox(grid, Boxes[i]);
            }
        }

        private static void BlockBox(WalkGrid grid, ObstacleBox box)
        {
            for (var z = 0; z < grid.Height; z++)
            {
                BlockRow(grid, box, z);
            }
        }

        private static void BlockRow(WalkGrid grid, ObstacleBox box, int z)
        {
            for (var x = 0; x < grid.Width; x++)
            {
                MarkIfCovered(grid, box, new GridCoord(x, z));
            }
        }

        private static void MarkIfCovered(WalkGrid grid, ObstacleBox box, GridCoord cell)
        {
            var world = grid.ToWorld(cell);
            if (box.OverlapsCell(world.X, world.Z, WalkGrid.CellSize * 0.5f))
            {
                grid.MarkBlocked(cell);
            }
        }
    }
}
