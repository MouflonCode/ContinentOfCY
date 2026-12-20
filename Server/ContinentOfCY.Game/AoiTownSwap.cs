namespace ContinentOfCY.Game;

public static class AoiTownSwap
{
    public static TownSwapPick Find(GameSession session, AoiLookup lookup, AoiLists lists)
    {
        if (AoiCrowd.HasFreeSlot(AoiCrowd.CountTownPlayers(lookup, lists.Known)))
        {
            return default;
        }

        var pick = new TownSwapPick(
            NearestUnknown(session, lookup, lists),
            AoiCrowd.FarthestUnpinned(session, lookup, lists.Known));
        return CloserUnknown(session, lookup, pick) ? pick : default;
    }

    private static int NearestUnknown(GameSession session, AoiLookup lookup, AoiLists lists)
    {
        var nearest = new TownNearest();
        foreach (var id in lists.Nearby)
        {
            nearest.Consider(session, lookup, id, lists.KnownSet);
        }

        return nearest.Id;
    }

    private static bool CloserUnknown(GameSession session, AoiLookup lookup, TownSwapPick pick)
    {
        var enter = lookup.Find(pick.EnterId);
        var leave = lookup.Find(pick.LeaveId);
        if (enter == null || leave == null)
        {
            return false;
        }

        return Interest.DistanceSquared(session.Entity, enter)
            < Interest.DistanceSquared(session.Entity, leave);
    }

    private sealed class TownNearest
    {
        public int Id { get; private set; }
        private float _distance = float.MaxValue;

        public void Consider(
            GameSession session,
            AoiLookup lookup,
            int entityId,
            HashSet<int> known)
        {
            var entity = lookup.Find(entityId);
            if (!CanSwapIn(session, entity, known))
            {
                return;
            }

            TakeIfCloser(session, entity!, entityId);
        }

        private void TakeIfCloser(GameSession session, WorldEntity entity, int entityId)
        {
            var distance = Interest.DistanceSquared(session.Entity, entity);
            if (distance >= _distance)
            {
                return;
            }

            Id = entityId;
            _distance = distance;
        }

        private static bool CanSwapIn(GameSession session, WorldEntity? entity, HashSet<int> known)
        {
            return AoiCrowd.IsTownPlayer(entity) && AoiView.ShouldSpawn(session, entity!, known);
        }
    }
}
