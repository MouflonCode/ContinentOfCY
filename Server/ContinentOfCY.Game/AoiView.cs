namespace ContinentOfCY.Game;

public static class AoiView
{
    public static bool ShouldSpawn(GameSession session, WorldEntity entity)
    {
        return Interest.CanEnter(session.Entity, entity) && !GameBroadcaster.Knows(session, entity.Id);
    }

    public static bool ShouldSpawn(GameSession session, WorldEntity entity, HashSet<int> known)
    {
        return Interest.CanEnter(session.Entity, entity) && !known.Contains(entity.Id);
    }

    public static bool ShouldKeep(GameSession session, WorldEntity? entity)
    {
        return entity != null && Interest.IsVisible(session.Entity, entity);
    }
}
