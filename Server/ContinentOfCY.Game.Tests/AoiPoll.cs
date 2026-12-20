namespace ContinentOfCY.Game.Tests;

internal sealed class AoiPoll
{
    private readonly CrowdScene _scene;
    private readonly GameSession _session;
    private readonly HashSet<int> _known;
    private readonly AoiLookup _lookup;
    private readonly AoiLists _lists = new();

    private AoiPoll(CrowdScene scene, GameSession session, HashSet<int> before)
    {
        _scene = scene;
        _session = session;
        _lookup = new AoiLookup(scene.World);
        _lookup.CaptureEntities();
        _known = KeepVisible(before);
    }

    public static Dictionary<int, HashSet<int>> Snapshot(CrowdScene scene)
    {
        var known = new Dictionary<int, HashSet<int>>();
        foreach (var session in scene.Sessions)
        {
            known[session.Entity.Id] = CopyKnown(session);
        }

        return known;
    }

    public static HashSet<int> Next(CrowdScene scene, GameSession session, HashSet<int> before)
    {
        return new AoiPoll(scene, session, before).Finish();
    }

    public static HashSet<int> CopyKnown(GameSession session)
    {
        lock (session.Known)
        {
            return new HashSet<int>(session.Known);
        }
    }

    private HashSet<int> Finish()
    {
        Trim();
        Enter();
        Trim();
        return _known;
    }

    private HashSet<int> KeepVisible(HashSet<int> before)
    {
        var known = new HashSet<int>(before);
        known.RemoveWhere(id => !AoiView.ShouldKeep(_session, _lookup.Find(id)));
        return known;
    }

    private void Trim()
    {
        var ids = new List<int>(_known);
        while (AoiCrowd.CountTownPlayers(_lookup, ids) > CrowdLimits.VisiblePlayers)
        {
            DropFarthest(ids);
        }
    }

    private void DropFarthest(List<int> ids)
    {
        var dropId = AoiCrowd.FarthestUnpinned(_session, _lookup, ids);
        if (dropId == 0)
        {
            ids.Clear();
            return;
        }

        _known.Remove(dropId);
        ids.Remove(dropId);
    }

    private void Enter()
    {
        _scene.World.QueryNearby(_session.Entity, Interest.LeaveRadius, _lists.Nearby);
        AoiNearby.KeepVisible(_lookup, _session.Entity, _lists.Nearby);
        EnterMonsters();
        EnterPin();
        EnterFieldPlayers();
        EnterTownPlayers();
    }

    private void EnterMonsters()
    {
        foreach (var id in _lists.Nearby)
        {
            OfferMonster(id);
        }
    }

    private void OfferMonster(int id)
    {
        if (CanSeeMonster(_lookup.Find(id)))
        {
            _known.Add(id);
        }
    }

    private bool CanSeeMonster(WorldEntity? entity)
    {
        return IsMonster(entity) && Interest.CanEnter(_session.Entity, entity!);
    }

    private static bool IsMonster(WorldEntity? entity)
    {
        return entity != null && !AoiCrowd.IsPlayer(entity);
    }

    private void EnterPin()
    {
        var pin = AoiCrowd.LockTargetId(_session, _scene.World);
        if (CanPin(_lookup.Find(pin)))
        {
            _known.Add(pin);
        }
    }

    private bool CanPin(WorldEntity? entity)
    {
        return entity != null
            && Interest.CanEnter(_session.Entity, entity)
            && AoiCrowd.MaySpawn(_session, _lookup, entity, TownCount());
    }

    private void EnterFieldPlayers()
    {
        foreach (var id in _lists.Nearby)
        {
            OfferFieldPlayer(id);
        }
    }

    private void OfferFieldPlayer(int id)
    {
        if (CanSeeFieldPlayer(_lookup.Find(id)))
        {
            _known.Add(id);
        }
    }

    private bool CanSeeFieldPlayer(WorldEntity? entity)
    {
        return AoiCrowd.IsFieldPlayer(entity) && Interest.CanEnter(_session.Entity, entity!);
    }

    private void EnterTownPlayers()
    {
        foreach (var rank in RankUnknownTown())
        {
            OfferRanked(rank.Id);
        }

        SwapCloserTown();
    }

    private void SwapCloserTown()
    {
        CopySwapLists();
        while (TrySwapTown())
        {
        }
    }

    private bool TrySwapTown()
    {
        var pick = AoiTownSwap.Find(_session, _lookup, _lists);
        if (!pick.Found)
        {
            return false;
        }

        _known.Remove(pick.LeaveId);
        _lists.ForgetKnown(pick.LeaveId);
        _known.Add(pick.EnterId);
        _lists.RememberKnown(pick.EnterId);
        return true;
    }

    private void CopySwapLists()
    {
        _lists.Known.Clear();
        _lists.KnownSet.Clear();
        foreach (var id in _known)
        {
            _lists.RememberKnown(id);
        }
    }

    private void OfferRanked(int entityId)
    {
        if (AoiCrowd.HasFreeSlot(TownCount()))
        {
            _known.Add(entityId);
        }
    }

    private List<CrowdRank> RankUnknownTown()
    {
        var ranks = new List<CrowdRank>();
        foreach (var id in _lists.Nearby)
        {
            AddUnknownTown(id, ranks);
        }

        ranks.Sort();
        return ranks;
    }

    private void AddUnknownTown(int entityId, List<CrowdRank> ranks)
    {
        var entity = _lookup.Find(entityId);
        if (!CanRankTown(entity))
        {
            return;
        }

        ranks.Add(new CrowdRank(entityId, Interest.DistanceSquared(_session.Entity, entity!)));
    }

    private bool CanRankTown(WorldEntity? entity)
    {
        return IsUnknownTownPlayer(entity) && Interest.CanEnter(_session.Entity, entity!);
    }

    private bool IsUnknownTownPlayer(WorldEntity? entity)
    {
        return entity != null && !_known.Contains(entity.Id) && AoiCrowd.IsTownPlayer(entity);
    }

    private int TownCount()
    {
        return AoiCrowd.CountTownPlayers(_lookup, _known);
    }
}
