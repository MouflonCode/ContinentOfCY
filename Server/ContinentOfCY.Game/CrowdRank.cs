namespace ContinentOfCY.Game;

public readonly struct CrowdRank : IComparable<CrowdRank>
{
    public CrowdRank(int id, float distanceSquared)
    {
        Id = id;
        DistanceSquared = distanceSquared;
    }

    public int Id { get; }
    public float DistanceSquared { get; }

    public int CompareTo(CrowdRank other)
    {
        return DistanceSquared.CompareTo(other.DistanceSquared);
    }
}
