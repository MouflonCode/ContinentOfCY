namespace ContinentOfCY.Game;

public static class CrowdLimits
{
    public const int VisiblePlayers = 64;
    public const float FullRateRadius = 16f;
    public const float TownFullRateRadius = 8f;
    public const float TownEnterRadius = 22f;
    public const float TownLeaveRadius = 26f;
    public const int FarMovePeriod = 2;

    public static bool FullRate(WorldEntity viewer, WorldEntity origin)
    {
        return Interest.Within(viewer, origin, RateRadius(origin));
    }

    public static float RateRadius(WorldEntity origin)
    {
        return SafeZone.Contains(origin) ? TownFullRateRadius : FullRateRadius;
    }

    public static bool FarDue(int tick, int lastTick)
    {
        return tick - lastTick >= FarMovePeriod;
    }
}
