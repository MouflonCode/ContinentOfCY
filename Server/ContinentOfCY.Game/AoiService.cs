using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class AoiService
{
    private readonly GameWorld _world;
    private readonly ObserverBook _observers;
    private readonly AoiLists _tick = new();
    private readonly AoiTick _pulse;
    private readonly object _gate = new();

    public AoiService(GameWorld world, ObserverBook observers, MoveRelay moves)
    {
        _world = world;
        _observers = observers;
        Moves = moves;
        _pulse = new AoiTick(world, observers, this);
    }

    public MoveRelay Moves { get; }

    internal PayloadScratch TickPayloads => _tick.Payloads;

    public void Sync(List<GameSession> sessions)
    {
        lock (_gate)
        {
            _pulse.Sync(sessions, _tick);
        }
    }

    public async Task NotifyJoinAsync(GameSession joined, CancellationToken cancellationToken)
    {
        var lists = OffTickLists();
        lock (_gate)
        {
            OfferJoined(joined, lists);
        }

        await SessionSend.FlushAllAsync(lists.Sessions, lists.Flushes, cancellationToken);
    }

    public async Task NotifyLeaveAsync(GameSession left, CancellationToken cancellationToken)
    {
        var lists = OffTickLists();
        lock (_gate)
        {
            ForgetWatching(left, lists);
            DropLeft(left, lists);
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
        LeaveFar(session, lists);
        TrimPlayers(session, lists);
        EnterNearby(session, lists);
    }

    internal void EnterNearby(GameSession session, AoiLists lists)
    {
        lists.ClearQueries();
        _world.QueryNearby(session.Entity, Interest.LeaveRadius, lists.Nearby);
        EnterMonsters(session, lists);
        EnterPlayers(session, lists);
    }

    private void EnterPlayers(GameSession session, AoiLists lists)
    {
        OfferPinned(session, lists);
        EnterFieldPlayers(session, lists);
        FillTownSlots(session, lists);
    }

    private void EnterMonsters(GameSession session, AoiLists lists)
    {
        foreach (var id in lists.Nearby)
        {
            OfferMonster(session, id, lists.Payloads);
        }
    }

    private void EnterFieldPlayers(GameSession session, AoiLists lists)
    {
        foreach (var id in lists.Nearby)
        {
            OfferFieldPlayer(session, id, lists.Payloads);
        }
    }

    private void OfferFieldPlayer(GameSession session, int id, PayloadScratch payloads)
    {
        var entity = _world.Find(id);
        if (AoiCrowd.IsFieldPlayer(entity))
        {
            Offer(session, entity!, payloads, KnownPlayers.TownCount(session, _world));
        }
    }

    private void FillTownSlots(GameSession session, AoiLists lists)
    {
        var knownTown = KnownPlayers.TownCount(session, _world);
        if (!AoiCrowd.HasFreeSlot(knownTown))
        {
            return;
        }

        AoiCrowd.RankUnknownPlayers(session, _world, lists.Nearby, lists.Ranks);
        OfferRanked(session, lists, knownTown);
    }

    private void OfferRanked(GameSession session, AoiLists lists, int knownTown)
    {
        foreach (var rank in lists.Ranks)
        {
            knownTown = OfferTownPlayer(session, rank.Id, lists.Payloads, knownTown);
            if (!AoiCrowd.HasFreeSlot(knownTown))
            {
                return;
            }
        }
    }

    private void OfferMonster(GameSession session, int id, PayloadScratch payloads)
    {
        var entity = _world.Find(id);
        if (entity != null && !AoiCrowd.IsPlayer(entity))
        {
            Offer(session, entity, payloads, 0);
        }
    }

    internal void OfferPinned(GameSession session, AoiLists lists)
    {
        var pin = AoiCrowd.LockTargetId(session, _world);
        if (pin != 0)
        {
            OfferNearby(session, pin, lists.Payloads);
        }
    }

    private void OfferNearby(GameSession session, int id, PayloadScratch payloads)
    {
        var entity = _world.Find(id);
        if (entity != null)
        {
            Offer(session, entity, payloads, KnownPlayers.TownCount(session, _world));
        }
    }

    private int OfferTownPlayer(GameSession session, int id, PayloadScratch payloads, int knownTown)
    {
        var entity = _world.Find(id);
        if (entity == null)
        {
            return knownTown;
        }

        return Offer(session, entity, payloads, knownTown) ? knownTown + 1 : knownTown;
    }

    internal bool LeaveFar(GameSession session, AoiLists lists)
    {
        CopyKnown(session, lists.Known);
        var dropped = false;
        foreach (var id in lists.Known)
        {
            dropped |= DropIfFar(session, id, lists.Payloads);
        }

        return dropped;
    }

    private bool DropIfFar(GameSession session, int id, PayloadScratch payloads)
    {
        if (AoiView.ShouldKeep(session, _world.Find(id)))
        {
            return false;
        }

        Drop(session, id, payloads);
        return true;
    }

    internal void TrimPlayers(GameSession session, AoiLists lists)
    {
        CopyKnown(session, lists.Known);
        while (OverCap(lists.Known))
        {
            DropFarthest(session, lists);
        }
    }

    private bool OverCap(List<int> known)
    {
        return AoiCrowd.CountTownPlayers(_world, known) > CrowdLimits.VisiblePlayers;
    }

    private void DropFarthest(GameSession session, AoiLists lists)
    {
        var dropId = AoiCrowd.FarthestUnpinned(session, _world, lists.Known);
        if (dropId == 0)
        {
            lists.Known.Clear();
            return;
        }

        Drop(session, dropId, lists.Payloads);
        lists.Known.Remove(dropId);
    }

    private void OfferJoined(GameSession joined, AoiLists lists)
    {
        foreach (var session in lists.Sessions)
        {
            Offer(session, joined.Entity, lists.Payloads, KnownPlayers.TownCount(session, _world));
        }
    }

    private void DropLeft(GameSession left, AoiLists lists)
    {
        foreach (var session in lists.Sessions)
        {
            Drop(session, left.Entity.Id, lists.Payloads);
        }

        _observers.DropOrigin(left.Entity.Id);
    }

    private void ForgetWatching(GameSession left, AoiLists lists)
    {
        CopyKnown(left, lists.Known);
        foreach (var id in lists.Known)
        {
            Forget(left, id);
        }
    }

    private bool Offer(GameSession session, WorldEntity entity, PayloadScratch payloads, int knownTown)
    {
        if (!CanOffer(session, entity, knownTown))
        {
            return false;
        }

        Remember(session, entity.Id);
        SessionSend.Enqueue(session, Opcode.EntitySpawn, payloads.WriteSpawn(entity));
        TrimIfPlayer(session, entity);
        return true;
    }

    private bool CanOffer(GameSession session, WorldEntity entity, int knownTown)
    {
        if (!AoiView.ShouldSpawn(session, entity))
        {
            return false;
        }

        return AoiCrowd.MaySpawn(session, _world, entity, knownTown);
    }

    private void TrimIfPlayer(GameSession session, WorldEntity entity)
    {
        if (AoiCrowd.IsPlayer(entity))
        {
            TrimPlayers(session, _tick);
        }
    }

    internal void DropKnown(GameSession session, int entityId, PayloadScratch payloads)
    {
        Drop(session, entityId, payloads);
    }

    private void Drop(GameSession session, int entityId, PayloadScratch payloads)
    {
        if (session.Entity.Id == entityId || !Forget(session, entityId))
        {
            return;
        }

        SessionSend.Enqueue(session, Opcode.EntityDespawn, payloads.WriteDespawn(entityId));
    }

    private void Remember(GameSession session, int entityId)
    {
        lock (session.Known)
        {
            if (!session.Known.Add(entityId))
            {
                return;
            }
        }

        _observers.Remember(new EntityPair(entityId, session.Entity.Id));
    }

    private bool Forget(GameSession session, int entityId)
    {
        if (!RemoveKnown(session, entityId))
        {
            return false;
        }

        _observers.Forget(new EntityPair(entityId, session.Entity.Id));
        Moves.Forget(session, entityId);
        return true;
    }

    private static bool RemoveKnown(GameSession session, int entityId)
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
