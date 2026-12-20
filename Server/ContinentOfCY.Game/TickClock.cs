using System.Diagnostics;

namespace ContinentOfCY.Game;

public static class TickClock
{
    public static long Stamp()
    {
        return Stopwatch.GetTimestamp();
    }

    public static double ElapsedMs(long started)
    {
        return (Stopwatch.GetTimestamp() - started) * 1000d / Stopwatch.Frequency;
    }
}
