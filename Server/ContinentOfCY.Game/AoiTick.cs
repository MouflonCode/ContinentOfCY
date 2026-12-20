namespace ContinentOfCY.Game;

public sealed class AoiTick
{
    private readonly GameWorld _world;
    private readonly ObserverBook _observers;
    private readonly AoiService _aoi;
    private readonly List<HashShift> _shifts = new();
    private readonly List<int> _moved = new();
    private readonly List<int> _nearby = new();
    private readonly List<int> _watchers = new();
    private readonly HashSet<int> _wake = new();

    public AoiTick(GameWorld world, ObserverBook observers, AoiService aoi)
    {
        _world = world;
        _observers = observers;
        _aoi = aoi;
    }

    public void Sync(List<GameSession> sessions, AoiLists lists)
    {
        Drain();
        WakeShifts();
        WakeMoved();
        LeaveAll(sessions, lists);
        EnterWoken(sessions, lists);
    }

    private void Drain()
    {
        _world.DrainAoi(_shifts, _moved);
        _wake.Clear();
    }

    private void WakeShifts()
    {
        foreach (var shift in _shifts)
        {
            WakeShift(shift);
        }
    }

    private void WakeMoved()
    {
        foreach (var id in _moved)
        {
            WakeEntity(id);
        }
    }

    private void WakeShift(HashShift shift)
    {
        if (shift.Kind == HashShiftKind.Removed)
        {
            DropWatchers(shift.Id);
            return;
        }

        WakeEntity(shift.Id);
    }

    private void DropWatchers(int originId)
    {
        _observers.CopyObservers(originId, _watchers);
        foreach (var observerId in _watchers)
        {
            DropWatcher(observerId, originId);
        }
    }

    private void DropWatcher(int observerId, int originId)
    {
        var session = _world.FindSession(observerId);
        if (session == null)
        {
            return;
        }

        _aoi.DropKnown(session, originId, _aoi.TickPayloads);
        _wake.Add(observerId);
    }

    private void WakeEntity(int entityId)
    {
        var entity = _world.Find(entityId);
        if (entity == null)
        {
            return;
        }

        WakeSelf(entityId);
        WakeNearby(entity);
    }

    private void WakeSelf(int entityId)
    {
        if (_world.FindSession(entityId) != null)
        {
            _wake.Add(entityId);
        }
    }

    private void WakeNearby(WorldEntity entity)
    {
        _world.QueryNearby(entity, Interest.LeaveRadius, _nearby);
        foreach (var id in _nearby)
        {
            WakeSelf(id);
        }
    }

    private void LeaveAll(List<GameSession> sessions, AoiLists lists)
    {
        foreach (var session in sessions)
        {
            LeaveSession(session, lists);
        }
    }

    private void LeaveSession(GameSession session, AoiLists lists)
    {
        if (_aoi.LeaveFar(session, lists))
        {
            _wake.Add(session.Entity.Id);
        }

        _aoi.TrimPlayers(session, lists);
        _aoi.OfferPinned(session, lists);
    }

    private void EnterWoken(List<GameSession> sessions, AoiLists lists)
    {
        foreach (var session in sessions)
        {
            EnterIfWoken(session, lists);
        }
    }

    private void EnterIfWoken(GameSession session, AoiLists lists)
    {
        if (_wake.Contains(session.Entity.Id))
        {
            _aoi.EnterNearby(session, lists);
        }
    }
}
