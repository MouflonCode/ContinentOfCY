using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public static class MapBounds
{
    public static float Clamp(float value)
    {
        return MapLimits.Clamp(value);
    }

    public static bool Contains(float x, float z)
    {
        return Inside(x) && Inside(z);
    }

    public static bool Inside(float value)
    {
        return value >= -MapLimits.Bound && value <= MapLimits.Bound;
    }
}
