namespace ContinentOfCY.Game;

public sealed class AoiLookup
{
    private readonly GameWorld _world;
    private readonly Dictionary<int, WorldEntity> _entities = new();
    private readonly Dictionary<int, GameSession> _sessions = new();
    private readonly Dictionary<int, int> _pins = new();
    private readonly List<WorldEntity> _scratch = new();
    private bool _pinsReady;

    public AoiLookup(GameWorld world)
    {
        _world = world;
    }

    public GameWorld World => _world;

    public void Capture(List<GameSession> sessions)
    {
        CaptureEntities();
        CaptureSessions(sessions);
        CapturePins(sessions);
    }

    public void CaptureEntities()
    {
        _entities.Clear();
        _pinsReady = false;
        _pins.Clear();
        _world.CopyEntities(_scratch);
        foreach (var entity in _scratch)
        {
            _entities[entity.Id] = entity;
        }
    }

    public int LockTargetId(GameSession session)
    {
        return _pinsReady ? SnapPin(session.Entity.Id) : LivePin(session);
    }

    public bool IsPinned(GameSession session, int entityId)
    {
        return entityId != 0 && LockTargetId(session) == entityId;
    }

    public WorldEntity? Find(int id)
    {
        return _entities.TryGetValue(id, out var entity) ? entity : null;
    }

    public GameSession? FindSession(int entityId)
    {
        return _sessions.TryGetValue(entityId, out var session) ? session : null;
    }

    private void CaptureSessions(List<GameSession> sessions)
    {
        _sessions.Clear();
        foreach (var session in sessions)
        {
            _sessions[session.Entity.Id] = session;
        }
    }

    private void CapturePins(List<GameSession> sessions)
    {
        _pins.Clear();
        foreach (var session in sessions)
        {
            RememberPin(session);
        }

        _pinsReady = true;
    }

    private void RememberPin(GameSession session)
    {
        var pin = LivePin(session);
        if (pin != 0)
        {
            _pins[session.Entity.Id] = pin;
        }
    }

    private int SnapPin(int entityId)
    {
        return _pins.TryGetValue(entityId, out var pin) ? pin : 0;
    }

    private int LivePin(GameSession session)
    {
        return AoiCrowd.LockTargetId(session, _world);
    }
}
