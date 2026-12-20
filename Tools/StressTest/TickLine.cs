namespace StressTest;

public sealed class TickLine
{
    public int OnlinePlayers { get; init; }
    public int Ticks { get; init; }
    public int LateTicks { get; init; }
    public double AvgMs { get; init; }
    public double MaxMs { get; init; }
    public double P95Ms { get; init; }
    public double MemoryMb { get; init; }
    public bool Lagging { get; init; }
    public double AoiMs { get; init; }
    public double MoveMs { get; init; }
    public double FlushMs { get; init; }
}
