using System.Collections.Concurrent;

namespace ContinentOfCY.Game;

public sealed class ObserverBook
{
    private readonly Dictionary<int, HashSet<int>> _observers = new();
    private readonly ConcurrentDictionary<int, int[]> _snap = new();
    private readonly object _gate = new();

    public void Remember(EntityPair pair)
    {
        lock (_gate)
        {
            RememberLocked(pair);
        }
    }

    public void Forget(EntityPair pair)
    {
        lock (_gate)
        {
            ForgetLocked(pair);
        }
    }

    public void CopyObservers(int originId, List<int> into)
    {
        into.Clear();
        if (_snap.TryGetValue(originId, out var observers))
        {
            into.AddRange(observers);
        }
    }

    public void DropOrigin(int originId)
    {
        lock (_gate)
        {
            _observers.Remove(originId);
            _snap.TryRemove(originId, out _);
        }
    }

    public bool Observes(EntityPair pair)
    {
        return _snap.TryGetValue(pair.FirstId, out var observers) && Contains(observers, pair.SecondId);
    }

    private void RememberLocked(EntityPair pair)
    {
        var observers = ObserversLocked(pair.FirstId);
        if (observers.Add(pair.SecondId))
        {
            PublishLocked(pair.FirstId, observers);
        }
    }

    private HashSet<int> ObserversLocked(int originId)
    {
        if (_observers.TryGetValue(originId, out var observers))
        {
            return observers;
        }

        observers = new HashSet<int>();
        _observers[originId] = observers;
        return observers;
    }

    private void ForgetLocked(EntityPair pair)
    {
        if (!_observers.TryGetValue(pair.FirstId, out var observers))
        {
            return;
        }

        observers.Remove(pair.SecondId);
        PublishOrDropLocked(pair.FirstId, observers);
    }

    private void PublishOrDropLocked(int originId, HashSet<int> observers)
    {
        if (observers.Count == 0)
        {
            DropEmptyLocked(originId);
            return;
        }

        PublishLocked(originId, observers);
    }

    private void DropEmptyLocked(int originId)
    {
        _observers.Remove(originId);
        _snap.TryRemove(originId, out _);
    }

    private void PublishLocked(int originId, HashSet<int> observers)
    {
        _snap[originId] = CopyIds(observers);
    }

    private static int[] CopyIds(HashSet<int> observers)
    {
        var ids = new int[observers.Count];
        observers.CopyTo(ids);
        return ids;
    }

    private static bool Contains(int[] observers, int observerId)
    {
        foreach (var id in observers)
        {
            if (id == observerId)
            {
                return true;
            }
        }

        return false;
    }
}
