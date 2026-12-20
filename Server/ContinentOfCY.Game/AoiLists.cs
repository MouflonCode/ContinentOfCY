namespace ContinentOfCY.Game;

public sealed class AoiLists
{
    public List<int> Nearby { get; } = new();
    public List<int> Known { get; } = new();
    public List<CrowdRank> Ranks { get; } = new();
    public List<GameSession> Sessions { get; } = new();
    public List<Task> Flushes { get; } = new();
    public PayloadScratch Payloads { get; } = new();

    public void ClearQueries()
    {
        Nearby.Clear();
        Known.Clear();
        Ranks.Clear();
    }
}
