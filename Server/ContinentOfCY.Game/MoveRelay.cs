using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class MoveRelay
{
    private readonly GameWorld _world;
    private readonly ObserverBook _observers;
    private readonly List<int> _ids = new();
    private readonly Dictionary<int, GameSession> _live = new();
    private readonly Dictionary<int, int> _pins = new();

    public MoveRelay(GameWorld world, ObserverBook observers)
    {
        _world = world;
        _observers = observers;
    }

    public void Bind(List<GameSession> sessions)
    {
        _live.Clear();
        _pins.Clear();
        foreach (var session in sessions)
        {
            BindSession(session);
        }
    }

    private void BindSession(GameSession session)
    {
        _live[session.Entity.Id] = session;
        RememberPin(session);
    }

    private void RememberPin(GameSession session)
    {
        var pin = AoiCrowd.LockTargetId(session, _world);
        if (pin != 0)
        {
            _pins[session.Entity.Id] = pin;
        }
    }

    public void Enqueue(MovePulse pulse)
    {
        SendSelf(pulse);
        _observers.CopyObservers(pulse.Origin.Id, _ids);
        foreach (var observerId in _ids)
        {
            SendObserver(pulse, observerId);
        }
    }

    public bool ShouldSend(GameSession session, MovePulse pulse)
    {
        return pulse.Stop
            || IsSelf(session, pulse.Origin)
            || IsLockTarget(session, pulse.Origin)
            || IsNear(session, pulse.Origin)
            || FarDue(session, pulse);
    }

    public void Forget(GameSession session, int originId)
    {
        session.LastMoveTick.TryRemove(originId, out _);
    }

    private void SendSelf(MovePulse pulse)
    {
        var session = Find(pulse.Origin.Id);
        if (session != null)
        {
            Send(session, pulse);
        }
    }

    private void SendObserver(MovePulse pulse, int observerId)
    {
        var session = Find(observerId);
        if (session != null && ShouldSend(session, pulse))
        {
            Send(session, pulse);
        }
    }

    private GameSession? Find(int entityId)
    {
        if (_live.TryGetValue(entityId, out var session))
        {
            return session;
        }

        return _world.FindSession(entityId);
    }

    private static void Send(GameSession session, MovePulse pulse)
    {
        SessionSend.Enqueue(session, Opcode.EntityMove, pulse.Payload);
        session.LastMoveTick[pulse.Origin.Id] = pulse.Tick;
    }

    private bool IsLockTarget(GameSession session, WorldEntity origin)
    {
        if (_live.Count == 0)
        {
            return AoiCrowd.IsPinned(session, _world, origin.Id);
        }

        return _pins.TryGetValue(session.Entity.Id, out var pin) && pin == origin.Id;
    }

    private static bool IsSelf(GameSession session, WorldEntity origin)
    {
        return session.Entity.Id == origin.Id;
    }

    private static bool IsNear(GameSession session, WorldEntity origin)
    {
        return CrowdLimits.FullRate(session.Entity, origin);
    }

    private static bool FarDue(GameSession session, MovePulse pulse)
    {
        return !session.LastMoveTick.TryGetValue(pulse.Origin.Id, out var last)
            || CrowdLimits.FarDue(pulse.Tick, last);
    }
}
