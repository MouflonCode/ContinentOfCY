namespace ContinentOfCY.Game;

public static class MapBounds
{
    public static float Clamp(float value)
    {
        return Math.Clamp(value, -SpawnLimits.MapBound, SpawnLimits.MapBound);
    }

    public static bool Contains(float x, float z)
    {
        return Inside(x) && Inside(z);
    }

    public static bool Inside(float value)
    {
        return value >= -SpawnLimits.MapBound && value <= SpawnLimits.MapBound;
    }
}
