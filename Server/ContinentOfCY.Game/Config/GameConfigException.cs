namespace ContinentOfCY.Game;

public sealed class GameConfigException : Exception
{
    public GameConfigException(string message)
        : base(message)
    {
    }
}
