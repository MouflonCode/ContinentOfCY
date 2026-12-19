namespace ContinentOfCY.Persistence.Entities;

public sealed class GameServerEntity
{
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public int OnlinePlayers { get; set; }
    public DateTime LastSeenUtc { get; set; }
}
