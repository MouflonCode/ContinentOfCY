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

    public HashShift Upsert(WorldEntity entity)
    {
        return MoveHash(entity);
    }

    public HashShift MoveHash(WorldEntity entity)
    {
        var key = Key(entity);
        if (AlreadyPlaced(entity, key))
        {
            return HashShift.Idle(entity.Id);
        }

        var kind = ShiftKind(entity);
        Detach(entity);
        Attach(entity, key);
        return new HashShift(entity.Id, kind);
    }

    public HashShift Remove(WorldEntity entity)
    {
        if (!Detach(entity))
        {
            return HashShift.Idle(entity.Id);
        }

        return new HashShift(entity.Id, HashShiftKind.Removed);
    }

    public void Query(WorldEntity viewer, float radius, List<int> into)
    {
        QueryAt(new Waypoint(viewer.X, viewer.Z), radius, into);
    }

    public void QueryAt(Waypoint origin, float radius, List<int> into)
    {
        into.Clear();
        var min = KeyAt(new Waypoint(origin.X - radius, origin.Z - radius));
        var max = KeyAt(new Waypoint(origin.X + radius, origin.Z + radius));
        CollectBox(min, max, into);
    }

    private void CollectBox(CellKey min, CellKey max, List<int> into)
    {
        for (var z = min.Z; z <= max.Z; z++)
        {
            CollectRow(min, max, z, into);
        }
    }

    private void CollectRow(CellKey min, CellKey max, int z, List<int> into)
    {
        for (var x = min.X; x <= max.X; x++)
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

    private void Attach(WorldEntity entity, CellKey key)
    {
        Cell(key).Add(entity.Id);
        _placed[entity.Id] = key.Packed;
    }

    private bool Detach(WorldEntity entity)
    {
        if (!_placed.Remove(entity.Id, out var packed))
        {
            return false;
        }

        DropFromCell(packed, entity);
        return true;
    }

    private void DropFromCell(long packed, WorldEntity entity)
    {
        if (_cells.TryGetValue(packed, out var ids))
        {
            ids.Remove(entity.Id);
        }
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

    private HashShiftKind ShiftKind(WorldEntity entity)
    {
        return _placed.ContainsKey(entity.Id) ? HashShiftKind.Moved : HashShiftKind.Placed;
    }

    private bool AlreadyPlaced(WorldEntity entity, CellKey key)
    {
        return _placed.TryGetValue(entity.Id, out var previous) && previous == key.Packed;
    }

    private CellKey Key(WorldEntity entity)
    {
        return KeyAt(new Waypoint(entity.X, entity.Z));
    }

    private CellKey KeyAt(Waypoint point)
    {
        return new CellKey(CellAxis(point.X), CellAxis(point.Z));
    }

    private int CellAxis(float value)
    {
        return (int)MathF.Floor(value / _cellSize);
    }
}
