namespace ContinentOfCY.Game;

public sealed class SessionExit
{
    private readonly GameWorld _world;
    private readonly WorldGate _gate;
    private readonly JoinService _join;

    public SessionExit(GameWorld world, WorldGate gate, JoinService join)
    {
        _world = world;
        _gate = gate;
        _join = join;
    }

    public async Task ReplacePreviousAsync(JoinTicket ticket, CancellationToken cancellationToken)
    {
        await LeaveAsync(_world.FindSession(ticket.Character.Id), cancellationToken);
        await LeaveAsync(FindAccount(ticket), cancellationToken);
    }

    public async Task LeaveAsync(GameSession? session, CancellationToken cancellationToken)
    {
        if (session == null || !_world.TryDetach(session))
        {
            return;
        }

        await NotifyLeaveAsync(session, cancellationToken);
        session.Connection.Close();
        await SaveAsync(session, cancellationToken);
    }

    private async Task NotifyLeaveAsync(GameSession session, CancellationToken cancellationToken)
    {
        try
        {
            await _gate.Aoi.NotifyLeaveAsync(session, cancellationToken);
        }
        catch (Exception)
        {
        }
    }

    private GameSession? FindAccount(JoinTicket ticket)
    {
        var sessions = new List<GameSession>();
        _world.CopySessions(sessions);
        foreach (var session in sessions)
        {
            if (session.AccountId == ticket.AccountId)
            {
                return session;
            }
        }

        return null;
    }

    private Task SaveAsync(GameSession session, CancellationToken cancellationToken)
    {
        var point = PlayerDeath.SavePoint(session.Entity);
        return _join.SavePositionAsync(
            session.Entity.CharacterId,
            point.X,
            point.Z,
            cancellationToken);
    }
}
