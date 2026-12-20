namespace ContinentOfCY.Game;

public static class AoiNearby
{
    public static void KeepVisible(AoiLookup lookup, WorldEntity viewer, List<int> ids)
    {
        new AoiCompact(lookup, viewer, ids, NearbyRadius.LeaveOfBody()).Run();
    }

    public static void KeepWithin(AoiLookup lookup, WorldEntity origin, float radius, List<int> ids)
    {
        new AoiCompact(lookup, origin, ids, NearbyRadius.Fixed(radius)).Run();
    }
}
