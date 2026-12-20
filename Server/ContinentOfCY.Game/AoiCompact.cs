namespace ContinentOfCY.Game;

internal sealed class AoiCompact
{
    private readonly AoiLookup _lookup;
    private readonly WorldEntity _origin;
    private readonly List<int> _ids;
    private readonly NearbyRadius _radius;

    public AoiCompact(AoiLookup lookup, WorldEntity origin, List<int> ids, NearbyRadius radius)
    {
        _lookup = lookup;
        _origin = origin;
        _ids = ids;
        _radius = radius;
    }

    public void Run()
    {
        var write = 0;
        for (var read = 0; read < _ids.Count; read++)
        {
            write = KeepOne(read, write);
        }

        DropTail(write);
    }

    private int KeepOne(int read, int write)
    {
        var entity = _lookup.Find(_ids[read]);
        if (!Keep(entity))
        {
            return write;
        }

        _ids[write] = _ids[read];
        return write + 1;
    }

    private bool Keep(WorldEntity? entity)
    {
        return entity != null && Interest.Within(_origin, entity, _radius.Of(entity));
    }

    private void DropTail(int write)
    {
        if (write < _ids.Count)
        {
            _ids.RemoveRange(write, _ids.Count - write);
        }
    }
}
