namespace ContinentOfCY.Game;

public static class RoamClock
{
    public const int ThinkGapMs = 1600;
    public const int StaggerMs = 50;
    public const int StaggerSlots = 20;

    public static long FirstThinkMs(int entityId)
    {
        return (entityId % StaggerSlots) * StaggerMs;
    }

    public static long NextThinkMs(long nowMs, int entityId)
    {
        return nowMs + ThinkGapMs + ((entityId % StaggerSlots) * StaggerMs);
    }
}
