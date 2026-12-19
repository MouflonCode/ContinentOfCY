namespace ContinentOfCY.Game;

public static class Interest
{
    public const float Radius = 40f;
    public const float LeaveRadius = 46f;

    public static bool IsNearby(WorldEntity a, WorldEntity b)
    {
        return Within(a, b, Radius);
    }

    public static bool IsVisible(WorldEntity viewer, WorldEntity entity)
    {
        return entity.Present && Within(viewer, entity, LeaveRadius);
    }

    public static bool CanEnter(WorldEntity viewer, WorldEntity entity)
    {
        return entity.Present && entity.Id != viewer.Id && IsNearby(viewer, entity);
    }

    private static bool Within(WorldEntity a, WorldEntity b, float radius)
    {
        var dx = a.X - b.X;
        var dz = a.Z - b.Z;
        return (dx * dx) + (dz * dz) <= radius * radius;
    }
}
