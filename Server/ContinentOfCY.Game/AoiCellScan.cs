using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class AoiCellScan
{
    private readonly GameWorld _world;
    private readonly Dictionary<long, List<int>> _cells = new();
    private readonly List<int> _query = new();

    public AoiCellScan(GameWorld world)
    {
        _world = world;
    }

    public void Begin()
    {
        _cells.Clear();
    }

    public void CopyNearby(WorldEntity viewer, List<int> into)
    {
        into.Clear();
        into.AddRange(CellIds(viewer));
    }

    private List<int> CellIds(WorldEntity viewer)
    {
        var key = Key(viewer);
        if (_cells.TryGetValue(key, out var ids))
        {
            return ids;
        }

        return QueryCell(viewer, key);
    }

    private List<int> QueryCell(WorldEntity viewer, long key)
    {
        _world.QueryAtTick(Center(viewer), Interest.LeaveRadius + Interest.CellSize, _query);
        var ids = CopyQuery();
        _cells[key] = ids;
        return ids;
    }

    private List<int> CopyQuery()
    {
        return new List<int>(_query);
    }

    private static long Key(WorldEntity entity)
    {
        return ((long)Axis(entity.X) << 32) ^ (uint)Axis(entity.Z);
    }

    private static Waypoint Center(WorldEntity entity)
    {
        return new Waypoint(Mid(entity.X), Mid(entity.Z));
    }

    private static float Mid(float value)
    {
        return (Axis(value) + 0.5f) * Interest.CellSize;
    }

    private static int Axis(float value)
    {
        return (int)MathF.Floor(value / Interest.CellSize);
    }
}
