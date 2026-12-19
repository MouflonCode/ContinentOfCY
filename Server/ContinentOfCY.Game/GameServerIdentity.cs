namespace ContinentOfCY.Game;

public sealed class GameServerIdentity
{
    public string Key { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Host { get; init; } = string.Empty;
    public int Port { get; init; }
}
