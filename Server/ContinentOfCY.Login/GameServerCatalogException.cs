namespace ContinentOfCY.Login;

public sealed class GameServerCatalogException : Exception
{
    public GameServerCatalogException(string message)
        : base(message)
    {
    }
}
