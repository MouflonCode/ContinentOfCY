namespace ContinentOfCY.Game;

public sealed class TickStats
{
    private readonly object _gate = new();
    private readonly TickWindow _window = new();

    public void Record(double tickMs, int onlinePlayers)
    {
        lock (_gate)
        {
            _window.Add(tickMs, onlinePlayers, Environment.WorkingSet);
        }
    }

    public TickReport Take()
    {
        lock (_gate)
        {
            return _window.Take();
        }
    }
}
