namespace ContinentOfCY.Game;

public sealed class AlwaysHitRoll : ICombatRoll
{
    public static AlwaysHitRoll Instance { get; } = new();

    public int NextInclusive(int max)
    {
        return max < 0 ? 0 : max;
    }

    public int NextPercent()
    {
        return 0;
    }
}
