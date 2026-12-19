using System;

namespace ContinentOfCY.Shared.Pathing
{
    public sealed class WalkGrid
    {
        public const float CellSize = 1f;
        private readonly bool[] _blocked;

        public WalkGrid()
        {
            Width = CellCount();
            Height = Width;
            _blocked = new bool[CellTotal];
            ObstacleCatalog.Block(this);
        }

        public int Width { get; }
        public int Height { get; }
        public int CellTotal => Width * Height;

        public bool Walkable(GridCoord cell)
        {
            return InBounds(cell) && !_blocked[Index(cell)];
        }

        public bool InBounds(GridCoord cell)
        {
            return cell.X >= 0 && cell.Z >= 0 && cell.X < Width && cell.Z < Height;
        }

        public void MarkBlocked(GridCoord cell)
        {
            if (InBounds(cell))
            {
                _blocked[Index(cell)] = true;
            }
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
            var shifted = MapLimits.Clamp(value) + MapLimits.Bound;
            var cell = (int)Math.Floor(shifted / CellSize);
            if (cell < 0)
            {
                return 0;
            }

            if (cell > Width - 1)
            {
                return Width - 1;
            }

            return cell;
        }

        private static float AxisWorld(int cell)
        {
            return (cell * CellSize) - MapLimits.Bound + (CellSize * 0.5f);
        }

        private static int CellCount()
        {
            return (int)Math.Ceiling((MapLimits.Bound * 2f) / CellSize) + 1;
        }
    }
}
