namespace ContinentOfCY.Game;

public sealed class AggroBook
{
    private readonly List<int> _ids = new();
    private readonly HashSet<int> _set = new();

    public void Remember(int monsterId)
    {
        if (!_set.Add(monsterId))
        {
            return;
        }

        _ids.Add(monsterId);
    }

    public void Forget(int monsterId)
    {
        if (!_set.Remove(monsterId))
        {
            return;
        }

        _ids.Remove(monsterId);
    }

    public void Copy(List<int> into)
    {
        into.Clear();
        into.AddRange(_ids);
    }
}
