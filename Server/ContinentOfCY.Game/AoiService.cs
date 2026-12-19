using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class AoiService
{
    private readonly GameWorld _world;
    private readonly AoiLists _tick = new();
    private readonly object _gate = new();

    public AoiService(GameWorld world)
    {
        _world = world;
    }

    public void Sync(List<GameSession> sessions)
    {
        lock (_gate)
        {
            foreach (var session in sessions)
            {
                SyncSession(session, _tick);
            }
        }
    }

    public async Task NotifyJoinAsync(GameSession joined, CancellationToken cancellationToken)
    {
        var lists = OffTickLists();
        foreach (var session in lists.Sessions)
        {
            Offer(session, joined.Entity, lists.Payloads);
        }

        await SessionSend.FlushAllAsync(lists.Sessions, lists.Flushes, cancellationToken);
    }

    public async Task NotifyLeaveAsync(GameSession left, CancellationToken cancellationToken)
    {
        var lists = OffTickLists();
        foreach (var session in lists.Sessions)
        {
            Drop(session, left.Entity.Id, lists.Payloads);
        }

        await SessionSend.FlushAllAsync(lists.Sessions, lists.Flushes, cancellationToken);
    }

    public void EnqueueVisibleWorld(GameSession session)
    {
        lock (_gate)
        {
            SyncSession(session, _tick);
        }
    }

    private AoiLists OffTickLists()
    {
        var lists = new AoiLists();
        _world.CopySessions(lists.Sessions);
        return lists;
    }

    private void SyncSession(GameSession session, AoiLists lists)
    {
        EnterNearby(session, lists);
        LeaveFar(session, lists);
    }

    private void EnterNearby(GameSession session, AoiLists lists)
    {
        lists.ClearQueries();
        _world.QueryNearby(session.Entity, Interest.LeaveRadius, lists.Nearby);
        foreach (var id in lists.Nearby)
        {
            OfferNearby(session, id, lists.Payloads);
        }
    }

    private void OfferNearby(GameSession session, int id, PayloadScratch payloads)
    {
        var entity = _world.Find(id);
        if (entity != null)
        {
            Offer(session, entity, payloads);
        }
    }

    private void LeaveFar(GameSession session, AoiLists lists)
    {
        CopyKnown(session, lists.Known);
        foreach (var id in lists.Known)
        {
            if (!AoiView.ShouldKeep(session, _world.Find(id)))
            {
                Drop(session, id, lists.Payloads);
            }
        }
    }

    private static void Offer(GameSession session, WorldEntity entity, PayloadScratch payloads)
    {
        if (!AoiView.ShouldSpawn(session, entity))
        {
            return;
        }

        Remember(session, entity.Id);
        SessionSend.Enqueue(session, Opcode.EntitySpawn, payloads.WriteSpawn(entity));
    }

    private static void Drop(GameSession session, int entityId, PayloadScratch payloads)
    {
        if (session.Entity.Id == entityId || !Forget(session, entityId))
        {
            return;
        }

        SessionSend.Enqueue(session, Opcode.EntityDespawn, payloads.WriteDespawn(entityId));
    }

    private static void Remember(GameSession session, int entityId)
    {
        lock (session.Known)
        {
            session.Known.Add(entityId);
        }
    }

    private static bool Forget(GameSession session, int entityId)
    {
        lock (session.Known)
        {
            return session.Known.Remove(entityId);
        }
    }

    private static void CopyKnown(GameSession session, List<int> into)
    {
        into.Clear();
        lock (session.Known)
        {
            into.AddRange(session.Known);
        }
    }
}
