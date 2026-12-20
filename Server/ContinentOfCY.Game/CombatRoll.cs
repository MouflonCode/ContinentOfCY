namespace ContinentOfCY.Game;

public sealed class CombatRoll : ICombatRoll
{
    public static CombatRoll Shared { get; } = new();

    private readonly Random _random = new();

    public int NextInclusive(int max)
    {
        if (max <= 0)
        {
            return 0;
        }

        return _random.Next(max + 1);
    }

    public int NextPercent()
    {
        return _random.Next(100);
    }
}
