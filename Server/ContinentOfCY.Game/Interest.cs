using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class Interest
{
    public const float Radius = 40f;
    public const float LeaveRadius = 46f;
    public const float CellSize = 10f;

    public static bool IsNearby(WorldEntity a, WorldEntity b)
    {
        return Within(a, b, EnterOf(b));
    }

    public static bool IsVisible(WorldEntity viewer, WorldEntity entity)
    {
        return entity.Present && Within(viewer, entity, LeaveOf(entity));
    }

    public static bool CanEnter(WorldEntity viewer, WorldEntity entity)
    {
        return entity.Present && entity.Id != viewer.Id && IsNearby(viewer, entity);
    }

    public static float EnterOf(WorldEntity entity)
    {
        return TownPlayer(entity) ? CrowdLimits.TownEnterRadius : Radius;
    }

    public static float LeaveOf(WorldEntity entity)
    {
        return TownPlayer(entity) ? CrowdLimits.TownLeaveRadius : LeaveRadius;
    }

    public static bool Within(WorldEntity a, WorldEntity b, float radius)
    {
        return DistanceSquared(a, b) <= radius * radius;
    }

    public static float DistanceSquared(WorldEntity a, WorldEntity b)
    {
        var dx = a.X - b.X;
        var dz = a.Z - b.Z;
        return (dx * dx) + (dz * dz);
    }

    private static bool TownPlayer(WorldEntity entity)
    {
        return entity.Kind == EntityKind.Player && SafeZone.Contains(entity);
    }
}
