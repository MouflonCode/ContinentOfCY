namespace ContinentOfCY.Game;

public sealed class TickReport
{
    public TickReport(int onlinePlayers, int ticks, int lateTicks, double memoryMb)
    {
        OnlinePlayers = onlinePlayers;
        Ticks = ticks;
        LateTicks = lateTicks;
        MemoryMb = memoryMb;
    }

    public int OnlinePlayers { get; }
    public int Ticks { get; }
    public int LateTicks { get; }
    public double MemoryMb { get; }
    public double AvgMs { get; set; }
    public double MaxMs { get; set; }
    public double P95Ms { get; set; }
    public double AoiMs { get; set; }
    public double MoveMs { get; set; }
    public double FlushMs { get; set; }
    public bool Lagging => LagRules.IsLagging(this);
}
