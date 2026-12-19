namespace ContinentOfCY.Game;

public sealed class CombatLockBook
{
    private readonly Dictionary<int, CombatLock> _locks = new();
    private readonly object _gate = new();

    public void Add(WorldEntity entity)
    {
        lock (_gate)
        {
            _locks[entity.Id] = new CombatLock();
        }
    }

    public void Remove(WorldEntity entity)
    {
        lock (_gate)
        {
            _locks.Remove(entity.Id);
        }
    }

    public bool TryGet(WorldEntity entity, out CombatLock combatLock)
    {
        lock (_gate)
        {
            return _locks.TryGetValue(entity.Id, out combatLock!);
        }
    }

    public void CopyActive(List<int> into)
    {
        lock (_gate)
        {
            into.Clear();
            foreach (var pair in _locks)
            {
                AddIfActive(into, pair);
            }
        }
    }

    private static void AddIfActive(List<int> into, KeyValuePair<int, CombatLock> pair)
    {
        if (pair.Value.Active)
        {
            into.Add(pair.Key);
        }
    }
}
