namespace ContinentOfCY.Game;

public interface ICombatRoll
{
    int NextInclusive(int max);
    int NextPercent();
}
