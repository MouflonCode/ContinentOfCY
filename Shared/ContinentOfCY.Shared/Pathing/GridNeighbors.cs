namespace ContinentOfCY.Shared.Pathing
{
    public static class GridNeighbors
    {
        private static readonly int[] StepX = { -1, 0, 1, -1, 1, -1, 0, 1 };
        private static readonly int[] StepZ = { -1, -1, -1, 0, 0, 1, 1, 1 };

        public static int Count => StepX.Length;

        public static GridCoord At(GridCoord origin, int index)
        {
            return new GridCoord(origin.X + StepX[index], origin.Z + StepZ[index]);
        }

        public static float Cost(int index)
        {
            return StepX[index] == 0 || StepZ[index] == 0 ? 1f : 1.4142135f;
        }
    }
}
