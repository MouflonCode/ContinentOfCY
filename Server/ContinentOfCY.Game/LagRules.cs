namespace ContinentOfCY.Game;

public static class LagRules
{
    public static bool IsLate(double tickMs)
    {
        return tickMs > TickBudget.TargetMs;
    }

    public static bool IsLagging(TickReport report)
    {
        if (report.Ticks <= 0)
        {
            return true;
        }

        return TickLag(report);
    }

    private static bool TickLag(TickReport report)
    {
        if (report.MaxMs > TickBudget.MaxMs || report.P95Ms > TickBudget.TargetMs)
        {
            return true;
        }

        return (double)report.LateTicks / report.Ticks > TickBudget.LateRatio;
    }
}
