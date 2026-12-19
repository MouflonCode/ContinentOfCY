namespace ContinentOfCY.Game;

public static class Interest
{
    public const float Radius = 40f;

    public static bool IsNearby(WorldEntity a, WorldEntity b)
    {
        var dx = a.X - b.X;
        var dz = a.Z - b.Z;
        return (dx * dx) + (dz * dz) <= Radius * Radius;
    }
}
