namespace ContinentOfCY.Game;

public sealed class ExpPartyBook : IExpParties
{
    public bool TryCopyMembers(int playerId, List<int> memberIds)
    {
        memberIds.Clear();
        return false;
    }
}
