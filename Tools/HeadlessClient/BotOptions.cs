namespace HeadlessClient;

public sealed class BotOptions
{
    public string LoginHost { get; set; } = "127.0.0.1";
    public int LoginPort { get; set; } = 7100;
    public int BotCount { get; set; } = 1;
    public string GameServerName { get; set; } = "Lorencia-1";
    public string GameHost { get; set; } = string.Empty;
    public string Password { get; set; } = "botpass";
    public string UsernamePrefix { get; set; } = "bot";
    public bool Chat { get; set; } = true;
    public bool Quiet { get; set; }
    public float WalkOriginX { get; set; }
    public float WalkOriginZ { get; set; }
    public float WalkRadius { get; set; } = 5f;
    public int WalkHoldSeconds { get; set; } = 1;
    public bool KeepInTown { get; set; }
}
