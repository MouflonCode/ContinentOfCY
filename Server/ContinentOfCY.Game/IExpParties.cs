namespace ContinentOfCY.Game;

public interface IExpParties
{
    bool TryCopyMembers(int playerId, List<int> memberIds);
}
