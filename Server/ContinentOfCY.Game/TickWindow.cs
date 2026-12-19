namespace ContinentOfCY.Game;

public sealed class TickWindow
{
    private readonly List<double> _samples = new();
    private int _onlinePlayers;
    private int _lateTicks;
    private long _memoryBytes;

    public void Add(double tickMs, int onlinePlayers, long memoryBytes)
    {
        _samples.Add(tickMs);
        _onlinePlayers = onlinePlayers;
        _memoryBytes = memoryBytes;
        if (LagRules.IsLate(tickMs))
        {
            _lateTicks++;
        }
    }

    public TickReport Take()
    {
        var report = Build();
        Clear();
        return report;
    }

    private TickReport Build()
    {
        return new TickReport(_onlinePlayers, _samples.Count, _lateTicks, _memoryBytes / (1024d * 1024d))
        {
            AvgMs = TickMath.Average(_samples),
            MaxMs = TickMath.Max(_samples),
            P95Ms = TickMath.Percentile95(_samples)
        };
    }

    private void Clear()
    {
        _samples.Clear();
        _lateTicks = 0;
    }
}
