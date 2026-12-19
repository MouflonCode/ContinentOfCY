namespace ContinentOfCY.Game;

public static class LiveMaps
{
    public static bool IsHosted(string mapId)
    {
        return mapId == SpawnLimits.LiveMapId;
    }
}
