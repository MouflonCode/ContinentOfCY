using ContinentOfCY.Shared.World;

namespace ContinentOfCY.Game;

public static class SafeZone
{
    public static bool Contains(float x, float z)
    {
        return TownBounds.Contains(x, z);
    }

    public static bool Contains(WorldEntity entity)
    {
        return Contains(entity.X, entity.Z);
    }
}
