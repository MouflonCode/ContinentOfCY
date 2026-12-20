using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class AoiCellWake
{
    private readonly GameWorld _world;
    private readonly AoiLookup _lookup;
    private readonly HashSet<long> _woke = new();
    private readonly List<int> _nearby = new();

    public AoiCellWake(GameWorld world, AoiLookup lookup)
    {
        _world = world;
        _lookup = lookup;
    }

    public void Begin()
    {
        _woke.Clear();
    }

    public void Wake(WorldEntity entity, HashSet<int> wake)
    {
        WakeSelf(entity.Id, wake);
        WakeCell(entity, wake);
    }

    private void WakeCell(WorldEntity entity, HashSet<int> wake)
    {
        var radius = Interest.LeaveOf(entity);
        if (!_woke.Add(Key(entity, radius)))
        {
            return;
        }

        QueryCell(entity, radius);
        foreach (var id in _nearby)
        {
            WakeSelf(id, wake);
        }
    }

    private void QueryCell(WorldEntity entity, float radius)
    {
        _world.QueryAtTick(Center(entity), radius + Interest.CellSize, _nearby);
    }

    private void WakeSelf(int entityId, HashSet<int> wake)
    {
        if (_lookup.FindSession(entityId) != null)
        {
            wake.Add(entityId);
        }
    }

    private static long Key(WorldEntity entity, float radius)
    {
        return Cell(entity) ^ ((long)radius << 1);
    }

    private static long Cell(WorldEntity entity)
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
