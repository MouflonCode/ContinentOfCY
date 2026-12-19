namespace ContinentOfCY.Game;

public sealed class WalkGrid
{
    public const float CellSize = 1f;

    public WalkGrid()
    {
        Width = CellCount();
        Height = Width;
    }

    public int Width { get; }
    public int Height { get; }
    public int CellTotal => Width * Height;

    public bool Walkable(GridCoord cell)
    {
        return InBounds(cell);
    }

    public bool InBounds(GridCoord cell)
    {
        return cell.X >= 0 && cell.Z >= 0 && cell.X < Width && cell.Z < Height;
    }

    public GridCoord ToCell(float x, float z)
    {
        return new GridCoord(AxisCell(x), AxisCell(z));
    }

    public Waypoint ToWorld(GridCoord cell)
    {
        return new Waypoint(AxisWorld(cell.X), AxisWorld(cell.Z));
    }

    public int Index(GridCoord cell)
    {
        return (cell.Z * Width) + cell.X;
    }

    public GridCoord FromIndex(int index)
    {
        return new GridCoord(index % Width, index / Width);
    }

    private int AxisCell(float value)
    {
        var shifted = MapBounds.Clamp(value) + SpawnLimits.MapBound;
        var cell = (int)MathF.Floor(shifted / CellSize);
        return Math.Clamp(cell, 0, Width - 1);
    }

    private static float AxisWorld(int cell)
    {
        return (cell * CellSize) - SpawnLimits.MapBound + (CellSize * 0.5f);
    }

    private static int CellCount()
    {
        return (int)MathF.Ceiling((SpawnLimits.MapBound * 2f) / CellSize) + 1;
    }
}
