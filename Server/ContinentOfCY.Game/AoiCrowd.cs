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

    public static int CountTownPlayers(GameWorld world, IEnumerable<int> known)
    {
        var count = 0;
        foreach (var id in known)
        {
            count += TownBit(world.Find(id));
        }

        return count;
    }

    public static bool HasFreeSlot(int knownTownPlayers)
    {
        return knownTownPlayers < CrowdLimits.VisiblePlayers;
    }

    public static bool MaySpawn(GameSession session, GameWorld world, WorldEntity entity, int knownTownPlayers)
    {
        if (!IsTownPlayer(entity))
        {
            return true;
        }

        return HasFreeSlot(knownTownPlayers) || IsPinned(session, world, entity.Id);
    }

    public static int FarthestUnpinned(GameSession session, GameWorld world, List<int> known)
    {
        var pin = LockTargetId(session, world);
        var farthestId = 0;
        var farthest = -1f;
        foreach (var id in known)
        {
            var farther = RankDrop(session, world, id, new CrowdRank(pin, farthest));
            farthestId = farther.Id != 0 ? farther.Id : farthestId;
            farthest = farther.Id != 0 ? farther.DistanceSquared : farthest;
        }

        return farthestId;
    }

    public static void RankUnknownPlayers(
        GameSession session,
        GameWorld world,
        List<int> nearby,
        List<CrowdRank> into)
    {
        into.Clear();
        foreach (var id in nearby)
        {
            AddUnknownTownPlayer(session, world, id, into);
        }

        into.Sort();
    }

    private static CrowdRank RankDrop(
        GameSession session,
        GameWorld world,
        int entityId,
        CrowdRank drop)
    {
        var entity = world.Find(entityId);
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
        GameWorld world,
        int entityId,
        List<CrowdRank> into)
    {
        var entity = world.Find(entityId);
        if (!CanAdmit(session, entity))
        {
            return;
        }

        into.Add(new CrowdRank(entityId, Interest.DistanceSquared(session.Entity, entity!)));
    }

    private static bool CanAdmit(GameSession session, WorldEntity? entity)
    {
        return IsTownPlayer(entity)
            && AoiView.ShouldSpawn(session, entity!);
    }

    private static int TownBit(WorldEntity? entity)
    {
        return IsTownPlayer(entity) ? 1 : 0;
    }
}
