namespace ContinentOfCY.Game;

internal readonly struct CellKey
{
    public CellKey(int x, int z)
    {
        X = x;
        Z = z;
    }

    public int X { get; }
    public int Z { get; }

    public long Packed => ((long)X << 32) ^ (uint)Z;
}
