namespace ContinentOfCY.Game;

public sealed class AlwaysMissRoll : ICombatRoll
{
    public int NextInclusive(int max)
    {
        return 0;
    }

    public int NextPercent()
    {
        return 99;
    }
}
