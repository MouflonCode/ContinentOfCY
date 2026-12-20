using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class AoiCrowd
{
    public static bool IsPlayer(WorldEntity? entity)
    {
        return entity != null && entity.Kind == EntityKind.Player;
    }

    public static bool IsTownPlayer(WorldEntity? entity)
    {
        return IsPlayer(entity) && SafeZone.Contains(entity!);
    }

    public static bool IsFieldPlayer(WorldEntity? entity)
    {
        return IsPlayer(entity) && !SafeZone.Contains(entity!);
    }

    public static int LockTargetId(GameSession session, GameWorld world)
    {
        if (!world.Locks.TryGet(session.Entity, out var combatLock) || !combatLock.Active)
        {
            return 0;
        }

        return combatLock.TargetId;
    }

    public static bool IsPinned(GameSession session, GameWorld world, int entityId)
    {
        return entityId != 0 && LockTargetId(session, world) == entityId;
    }

    public static int CountTownPlayers(AoiLookup lookup, IEnumerable<int> known)
    {
        var count = 0;
        foreach (var id in known)
        {
            count += TownBit(lookup.Find(id));
        }

        return count;
    }

    public static bool HasFreeSlot(int knownTownPlayers)
    {
        return knownTownPlayers < CrowdLimits.VisiblePlayers;
    }

    public static bool MaySpawn(
        GameSession session,
        AoiLookup lookup,
        WorldEntity entity,
        int knownTownPlayers)
    {
        if (!IsTownPlayer(entity))
        {
            return true;
        }

        return HasFreeSlot(knownTownPlayers) || lookup.IsPinned(session, entity.Id);
    }

    public static int FarthestUnpinned(GameSession session, AoiLookup lookup, List<int> known)
    {
        var pin = lookup.LockTargetId(session);
        var farthestId = 0;
        var farthest = -1f;
        foreach (var id in known)
        {
            var farther = RankDrop(session, lookup, id, new CrowdRank(pin, farthest));
            farthestId = farther.Id != 0 ? farther.Id : farthestId;
            farthest = farther.Id != 0 ? farther.DistanceSquared : farthest;
        }

        return farthestId;
    }

    public static void RankUnknownPlayers(GameSession session, AoiLookup lookup, AoiLists lists)
    {
        lists.Ranks.Clear();
        foreach (var id in lists.Nearby)
        {
            AddUnknownTownPlayer(session, lookup, id, lists);
        }

        lists.Ranks.Sort();
    }

    private static CrowdRank RankDrop(
        GameSession session,
        AoiLookup lookup,
        int entityId,
        CrowdRank drop)
    {
        var entity = lookup.Find(entityId);
        if (!CanDrop(entity, entityId, drop.Id))
        {
            return default;
        }

        var distance = Interest.DistanceSquared(session.Entity, entity!);
        return distance > drop.DistanceSquared ? new CrowdRank(entityId, distance) : default;
    }

    private static bool CanDrop(WorldEntity? entity, int entityId, int pin)
    {
        return IsTownPlayer(entity) && entityId != pin;
    }

    private static void AddUnknownTownPlayer(
        GameSession session,
        AoiLookup lookup,
        int entityId,
        AoiLists lists)
    {
        var entity = lookup.Find(entityId);
        if (!CanAdmit(session, entity, lists.KnownSet))
        {
            return;
        }

        lists.Ranks.Add(new CrowdRank(entityId, Interest.DistanceSquared(session.Entity, entity!)));
    }

    private static bool CanAdmit(GameSession session, WorldEntity? entity, HashSet<int> known)
    {
        return IsTownPlayer(entity)
            && AoiView.ShouldSpawn(session, entity!, known);
    }

    private static int TownBit(WorldEntity? entity)
    {
        return IsTownPlayer(entity) ? 1 : 0;
    }
}
