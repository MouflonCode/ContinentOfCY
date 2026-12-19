using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public static class RoamPicker
{
    public static Waypoint Next(WorldEntity entity, Random random)
    {
        var angle = random.NextSingle() * MathF.PI * 2f;
        var radius = MathF.Sqrt(random.NextSingle()) * entity.RoamRadius;
        var x = MapBounds.Clamp(entity.SpawnX + (MathF.Cos(angle) * radius));
        var z = MapBounds.Clamp(entity.SpawnZ + (MathF.Sin(angle) * radius));
        return new Waypoint(x, z);
    }
}
