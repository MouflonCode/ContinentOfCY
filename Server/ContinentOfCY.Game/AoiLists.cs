namespace ContinentOfCY.Game;

public sealed class AoiLists
{
    public List<int> Nearby { get; } = new();
    public List<int> Known { get; } = new();
    public HashSet<int> KnownSet { get; } = new();
    public List<CrowdRank> Ranks { get; } = new();
    public List<GameSession> Sessions { get; } = new();
    public List<Task> Flushes { get; } = new();
    public PayloadScratch Payloads { get; } = new();

    public void ClearQueries()
    {
        Nearby.Clear();
        Ranks.Clear();
    }

    public void CopyKnown(GameSession session)
    {
        Known.Clear();
        KnownSet.Clear();
        lock (session.Known)
        {
            CopyIds(session.Known);
        }
    }

    public void RememberKnown(int entityId)
    {
        if (!KnownSet.Add(entityId))
        {
            return;
        }

        Known.Add(entityId);
    }

    public void ForgetKnown(int entityId)
    {
        if (!KnownSet.Remove(entityId))
        {
            return;
        }

        Known.Remove(entityId);
    }

    private void CopyIds(HashSet<int> known)
    {
        foreach (var id in known)
        {
            Known.Add(id);
            KnownSet.Add(id);
        }
    }
}
