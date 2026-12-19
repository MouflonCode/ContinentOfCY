namespace ContinentOfCY.Game;

public static class PathFollower
{
    private const float ArriveDistance = 0.05f;

    public static void Aim(WorldEntity entity, RoamState roam)
    {
        AdvanceArrived(entity, roam);
        if (!roam.HasPath)
        {
            Hold(entity);
            return;
        }

        var waypoint = roam.Path[roam.Index];
        entity.DestX = waypoint.X;
        entity.DestZ = waypoint.Z;
    }

    public static bool Arrived(WorldEntity entity)
    {
        var dx = entity.DestX - entity.X;
        var dz = entity.DestZ - entity.Z;
        return (dx * dx) + (dz * dz) <= ArriveDistance * ArriveDistance;
    }

    private static void AdvanceArrived(WorldEntity entity, RoamState roam)
    {
        while (roam.HasPath && AtWaypoint(entity, roam.Path[roam.Index]))
        {
            roam.Index++;
        }
    }

    private static bool AtWaypoint(WorldEntity entity, Waypoint waypoint)
    {
        var dx = waypoint.X - entity.X;
        var dz = waypoint.Z - entity.Z;
        return (dx * dx) + (dz * dz) <= ArriveDistance * ArriveDistance;
    }

    private static void Hold(WorldEntity entity)
    {
        entity.DestX = entity.X;
        entity.DestZ = entity.Z;
    }
}
