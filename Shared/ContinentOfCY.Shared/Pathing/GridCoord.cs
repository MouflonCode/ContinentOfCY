namespace ContinentOfCY.Shared.Pathing
{
    public readonly struct GridCoord
    {
        public GridCoord(int x, int z)
        {
            X = x;
            Z = z;
        }

        public int X { get; }
        public int Z { get; }
    }
}
