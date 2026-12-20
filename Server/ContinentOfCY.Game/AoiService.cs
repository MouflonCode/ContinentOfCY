using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class AoiService
{
    private readonly GameWorld _world;
    private readonly ObserverBook _observers;
    private readonly AoiLists _tick = new();
    private readonly AoiTick _pulse;
    private readonly AoiCellScan _scan;
    private readonly object _gate = new();
    private bool _tickQuery;

    public AoiService(GameWorld world, ObserverBook observers, MoveRelay moves)
    {
        _world = world;
        _observers = observers;
        Moves = moves;
        Lookup = new AoiLookup(world);
        _pulse = new AoiTick(world, observers, this);
        _scan = new AoiCellScan(world);
    }

    public MoveRelay Moves { get; }

    internal AoiLookup Lookup { get; }

    internal PayloadScratch TickPayloads => _tick.Payloads;

    public void Sync(List<GameSession> sessions)
    {
        Sync(sessions, true);
    }

    public void Sync(List<GameSession> sessions, bool enter)
    {
        lock (_gate)
        {
            Lookup.Capture(sessions);
            SyncTick(sessions, enter);
        }
    }

    private void SyncTick(List<GameSession> sessions, bool enter)
    {
        _tickQuery = true;
        _scan.Begin();
        try
        {
            _world.RunAoiTick(() => _pulse.Sync(sessions, _tick, enter));
        }
        finally
        {
            _tickQuery = false;
        }
    }

    public async Task NotifyJoinAsync(GameSession joined, CancellationToken cancellationToken)
    {
        var lists = OffTickLists();
        lock (_gate)
        {
            Lookup.Capture(lists.Sessions);
            OfferJoined(joined, lists);
        }

        await SessionSend.FlushAllAsync(lists.Sessions, lists.Flushes, cancellationToken);
    }

    public async Task NotifyLeaveAsync(GameSession left, CancellationToken cancellationToken)
    {
        var lists = OffTickLists();
        lock (_gate)
        {
            Lookup.Capture(lists.Sessions);
            ForgetWatching(left, lists);
            DropLeft(left, lists);
        }

        await SessionSend.FlushAllAsync(lists.Sessions, lists.Flushes, cancellationToken);
    }

    public void EnqueueVisibleWorld(GameSession session)
    {
        lock (_gate)
        {
            Lookup.CaptureEntities();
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

    private void QueryEnter(GameSession session, AoiLists lists)
    {
        if (_tickQuery)
        {
            _scan.CopyNearby(session.Entity, lists.Nearby);
        }
        else
        {
            _world.QueryNearby(session.Entity, Interest.LeaveRadius, lists.Nearby);
        }

        AoiNearby.KeepVisible(Lookup, session.Entity, lists.Nearby);
    }

    internal void EnterNearby(GameSession session, AoiLists lists)
    {
        lists.ClearQueries();
        lists.CopyKnown(session);
        QueryEnter(session, lists);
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
            OfferMonster(session, id, lists);
        }
    }

    private void EnterFieldPlayers(GameSession session, AoiLists lists)
    {
        foreach (var id in lists.Nearby)
        {
            OfferFieldPlayer(session, id, lists);
        }
    }

    private void OfferFieldPlayer(GameSession session, int id, AoiLists lists)
    {
        var entity = Lookup.Find(id);
        if (AoiCrowd.IsFieldPlayer(entity))
        {
            Offer(session, entity!, lists, TownCount(lists));
        }
    }

    private void FillTownSlots(GameSession session, AoiLists lists)
    {
        var knownTown = TownCount(lists);
        if (!AoiCrowd.HasFreeSlot(knownTown))
        {
            SwapCloserTown(session, lists);
            return;
        }

        AoiCrowd.RankUnknownPlayers(session, Lookup, lists);
        OfferRanked(session, lists, knownTown);
    }

    private void SwapCloserTown(GameSession session, AoiLists lists)
    {
        lists.CopyKnown(session);
        while (TrySwapTown(session, lists))
        {
        }
    }

    private bool TrySwapTown(GameSession session, AoiLists lists)
    {
        var pick = AoiTownSwap.Find(session, Lookup, lists);
        if (!pick.Found)
        {
            return false;
        }

        Drop(session, pick.LeaveId, lists);
        return AdmitSwap(session, lists, pick.EnterId);
    }

    private bool AdmitSwap(GameSession session, AoiLists lists, int enterId)
    {
        var knownTown = TownCount(lists);
        if (OfferTownPlayer(session, enterId, lists, knownTown) == knownTown)
        {
            return false;
        }

        lists.RememberKnown(enterId);
        return true;
    }

    private void OfferRanked(GameSession session, AoiLists lists, int knownTown)
    {
        foreach (var rank in lists.Ranks)
        {
            knownTown = OfferTownPlayer(session, rank.Id, lists, knownTown);
            if (!AoiCrowd.HasFreeSlot(knownTown))
            {
                return;
            }
        }
    }

    private void OfferMonster(GameSession session, int id, AoiLists lists)
    {
        var entity = Lookup.Find(id);
        if (entity != null && !AoiCrowd.IsPlayer(entity))
        {
            Offer(session, entity, lists, 0);
        }
    }

    internal void OfferPinned(GameSession session, AoiLists lists)
    {
        var pin = Lookup.LockTargetId(session);
        if (pin != 0)
        {
            OfferNearby(session, pin, lists);
        }
    }

    private void OfferNearby(GameSession session, int id, AoiLists lists)
    {
        var entity = Lookup.Find(id);
        if (entity != null)
        {
            Offer(session, entity, lists, TownCount(lists));
        }
    }

    private int OfferTownPlayer(GameSession session, int id, AoiLists lists, int knownTown)
    {
        var entity = Lookup.Find(id);
        if (entity == null)
        {
            return knownTown;
        }

        return Offer(session, entity, lists, knownTown) ? knownTown + 1 : knownTown;
    }

    internal bool LeaveFar(GameSession session, AoiLists lists)
    {
        lists.CopyKnown(session);
        var dropped = false;
        for (var i = lists.Known.Count - 1; i >= 0; i--)
        {
            dropped |= DropIfFar(session, lists.Known[i], lists);
        }

        return dropped;
    }

    private bool DropIfFar(GameSession session, int id, AoiLists lists)
    {
        if (AoiView.ShouldKeep(session, Lookup.Find(id)))
        {
            return false;
        }

        Drop(session, id, lists);
        return true;
    }

    internal void TrimPlayers(GameSession session, AoiLists lists)
    {
        while (OverCap(lists.Known))
        {
            DropFarthest(session, lists);
        }
    }

    private bool OverCap(List<int> known)
    {
        return AoiCrowd.CountTownPlayers(Lookup, known) > CrowdLimits.VisiblePlayers;
    }

    private void DropFarthest(GameSession session, AoiLists lists)
    {
        var dropId = AoiCrowd.FarthestUnpinned(session, Lookup, lists.Known);
        if (dropId == 0)
        {
            lists.Known.Clear();
            lists.KnownSet.Clear();
            return;
        }

        Drop(session, dropId, lists);
    }

    private void OfferJoined(GameSession joined, AoiLists lists)
    {
        foreach (var session in lists.Sessions)
        {
            lists.CopyKnown(session);
            Offer(session, joined.Entity, lists, TownCount(lists));
        }
    }

    private void DropLeft(GameSession left, AoiLists lists)
    {
        foreach (var session in lists.Sessions)
        {
            Drop(session, left.Entity.Id, lists);
        }

        _observers.DropOrigin(left.Entity.Id);
    }

    private void ForgetWatching(GameSession left, AoiLists lists)
    {
        lists.CopyKnown(left);
        foreach (var id in lists.Known)
        {
            Forget(left, id);
        }
    }

    private bool Offer(GameSession session, WorldEntity entity, AoiLists lists, int knownTown)
    {
        if (!CanOffer(session, entity, lists, knownTown))
        {
            return false;
        }

        Remember(session, entity.Id);
        lists.RememberKnown(entity.Id);
        SessionSend.Enqueue(session, Opcode.EntitySpawn, lists.Payloads.WriteSpawn(entity));
        TrimIfPlayer(session, entity, lists);
        return true;
    }

    private bool CanOffer(GameSession session, WorldEntity entity, AoiLists lists, int knownTown)
    {
        if (!AoiView.ShouldSpawn(session, entity, lists.KnownSet))
        {
            return false;
        }

        return AoiCrowd.MaySpawn(session, Lookup, entity, knownTown);
    }

    private void TrimIfPlayer(GameSession session, WorldEntity entity, AoiLists lists)
    {
        if (AoiCrowd.IsPlayer(entity))
        {
            TrimPlayers(session, lists);
        }
    }

    internal void DropKnown(GameSession session, int entityId, PayloadScratch payloads)
    {
        Drop(session, entityId, payloads);
    }

    private void Drop(GameSession session, int entityId, AoiLists lists)
    {
        if (!Drop(session, entityId, lists.Payloads))
        {
            return;
        }

        lists.ForgetKnown(entityId);
    }

    private bool Drop(GameSession session, int entityId, PayloadScratch payloads)
    {
        if (session.Entity.Id == entityId || !Forget(session, entityId))
        {
            return false;
        }

        SessionSend.Enqueue(session, Opcode.EntityDespawn, payloads.WriteDespawn(entityId));
        return true;
    }

    private int TownCount(AoiLists lists)
    {
        return AoiCrowd.CountTownPlayers(Lookup, lists.Known);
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
}
