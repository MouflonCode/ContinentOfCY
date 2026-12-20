namespace ContinentOfCY.Game;

public readonly struct TickSample
{
    public TickSample(double tickMs, double aoiMs, double moveMs, double flushMs, int onlinePlayers)
    {
        TickMs = tickMs;
        AoiMs = aoiMs;
        MoveMs = moveMs;
        FlushMs = flushMs;
        OnlinePlayers = onlinePlayers;
    }

    public double TickMs { get; }
    public double AoiMs { get; }
    public double MoveMs { get; }
    public double FlushMs { get; }
    public int OnlinePlayers { get; }
}
