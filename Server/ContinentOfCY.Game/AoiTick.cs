namespace ContinentOfCY.Game;

public sealed class AoiTick
{
    private readonly GameWorld _world;
    private readonly ObserverBook _observers;
    private readonly AoiService _aoi;
    private readonly List<HashShift> _shifts = new();
    private readonly List<int> _moved = new();
    private readonly List<int> _watchers = new();
    private readonly HashSet<int> _wake = new();
    private readonly AoiCellWake _cells;

    public AoiTick(GameWorld world, ObserverBook observers, AoiService aoi)
    {
        _world = world;
        _observers = observers;
        _aoi = aoi;
        _cells = new AoiCellWake(world, aoi.Lookup);
    }

    public void Sync(List<GameSession> sessions, AoiLists lists, bool enter)
    {
        Drain();
        _cells.Begin();
        WakeShifts();
        WakeMoved();
        LeaveAll(sessions, lists);
        EnterIfDue(sessions, lists, enter);
    }

    private void Drain()
    {
        _world.DrainAoi(_shifts, _moved);
    }

    private void EnterIfDue(List<GameSession> sessions, AoiLists lists, bool enter)
    {
        if (!enter)
        {
            return;
        }

        EnterWoken(sessions, lists);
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
        var session = _aoi.Lookup.FindSession(observerId);
        if (session == null)
        {
            return;
        }

        _aoi.DropKnown(session, originId, _aoi.TickPayloads);
        _wake.Add(observerId);
    }

    private void WakeEntity(int entityId)
    {
        var entity = _aoi.Lookup.Find(entityId);
        if (entity == null)
        {
            return;
        }

        _cells.Wake(entity, _wake);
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
