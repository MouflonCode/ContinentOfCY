using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class SpatialHash
{
    private readonly Dictionary<long, List<int>> _cells = new();
    private readonly Dictionary<int, long> _placed = new();
    private readonly float _cellSize;

    public SpatialHash(float cellSize)
    {
        _cellSize = cellSize;
    }

    public void Upsert(WorldEntity entity)
    {
        var key = Key(entity);
        if (AlreadyPlaced(entity, key))
        {
            return;
        }

        Remove(entity);
        Cell(key).Add(entity.Id);
        _placed[entity.Id] = key.Packed;
    }

    public void Remove(WorldEntity entity)
    {
        if (!_placed.Remove(entity.Id, out var packed))
        {
            return;
        }

        if (_cells.TryGetValue(packed, out var ids))
        {
            ids.Remove(entity.Id);
        }
    }

    public void Query(WorldEntity viewer, float radius, List<int> into)
    {
        QueryAt(new Waypoint(viewer.X, viewer.Z), radius, into);
    }

    public void QueryAt(Waypoint origin, float radius, List<int> into)
    {
        into.Clear();
        var min = KeyAt(origin.X - radius, origin.Z - radius);
        var max = KeyAt(origin.X + radius, origin.Z + radius);
        CollectBox(min, max, into);
    }

    private void CollectBox(CellKey min, CellKey max, List<int> into)
    {
        for (var z = min.Z; z <= max.Z; z++)
        {
            CollectRow(min.X, max.X, z, into);
        }
    }

    private void CollectRow(int minX, int maxX, int z, List<int> into)
    {
        for (var x = minX; x <= maxX; x++)
        {
            CollectCell(new CellKey(x, z), into);
        }
    }

    private void CollectCell(CellKey key, List<int> into)
    {
        if (!_cells.TryGetValue(key.Packed, out var ids))
        {
            return;
        }

        into.AddRange(ids);
    }

    private List<int> Cell(CellKey key)
    {
        if (_cells.TryGetValue(key.Packed, out var ids))
        {
            return ids;
        }

        ids = new List<int>();
        _cells[key.Packed] = ids;
        return ids;
    }

    private bool AlreadyPlaced(WorldEntity entity, CellKey key)
    {
        return _placed.TryGetValue(entity.Id, out var previous) && previous == key.Packed;
    }

    private CellKey Key(WorldEntity entity)
    {
        return KeyAt(entity.X, entity.Z);
    }

    private CellKey KeyAt(float x, float z)
    {
        return new CellKey(CellAxis(x), CellAxis(z));
    }

    private int CellAxis(float value)
    {
        return (int)MathF.Floor(value / _cellSize);
    }
}
