namespace ContinentOfCY.Game;

public sealed class TickWindow
{
    private readonly List<double> _samples = new();
    private readonly List<double> _aoi = new();
    private readonly List<double> _move = new();
    private readonly List<double> _flush = new();
    private int _onlinePlayers;
    private int _lateTicks;
    private long _memoryBytes;

    public void Add(TickSample sample, long memoryBytes)
    {
        _samples.Add(sample.TickMs);
        _aoi.Add(sample.AoiMs);
        _move.Add(sample.MoveMs);
        _flush.Add(sample.FlushMs);
        _onlinePlayers = sample.OnlinePlayers;
        _memoryBytes = memoryBytes;
        if (LagRules.IsLate(sample.TickMs))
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
            P95Ms = TickMath.Percentile95(_samples),
            AoiMs = TickMath.Average(_aoi),
            MoveMs = TickMath.Average(_move),
            FlushMs = TickMath.Average(_flush)
        };
    }

    private void Clear()
    {
        _samples.Clear();
        _aoi.Clear();
        _move.Clear();
        _flush.Clear();
        _lateTicks = 0;
    }
}
