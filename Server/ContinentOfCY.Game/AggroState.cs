namespace ContinentOfCY.Game;

public enum AggroMode : byte
{
    Roam = 0,
    Chase = 1,
    Return = 2
}

public sealed class AggroState
{
    public PathCursor Walk { get; } = new();
    public AggroMode Mode { get; set; }
    public int TargetId { get; set; }
    public int CandidateId { get; set; }
    public float CandidateDistSq { get; set; } = float.MaxValue;

    public bool Busy => Mode != AggroMode.Roam;

    public void ClearOffer()
    {
        CandidateId = 0;
        CandidateDistSq = float.MaxValue;
    }

    public void Offer(int playerId, float distSq)
    {
        if (distSq >= CandidateDistSq)
        {
            return;
        }

        CandidateId = playerId;
        CandidateDistSq = distSq;
    }

    public void Chase(int playerId)
    {
        Mode = AggroMode.Chase;
        TargetId = playerId;
        Walk.ClearPath();
        ClearOffer();
    }

    public void BeginReturn()
    {
        Mode = AggroMode.Return;
        TargetId = 0;
        Walk.ClearPath();
        ClearOffer();
    }

    public void Drop()
    {
        Mode = AggroMode.Roam;
        TargetId = 0;
        Walk.ClearPath();
        ClearOffer();
    }
}
