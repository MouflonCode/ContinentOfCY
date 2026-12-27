namespace ContinentOfCY.Game.Tests;

internal sealed class StubParties : IExpParties
{
    private readonly int[] _ids;

    public StubParties(params int[] ids)
    {
        _ids = ids;
    }

    public bool TryCopyMembers(int playerId, List<int> memberIds)
    {
        memberIds.Clear();
        memberIds.AddRange(_ids);
        return true;
    }
}
