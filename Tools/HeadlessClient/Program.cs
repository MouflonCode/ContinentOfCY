using HeadlessClient;

var options = new BotOptions
{
    LoginHost = Environment.GetEnvironmentVariable("LOGIN_HOST") ?? "127.0.0.1",
    LoginPort = int.TryParse(Environment.GetEnvironmentVariable("LOGIN_PORT"), out var loginPort) ? loginPort : 7100,
    BotCount = int.TryParse(Environment.GetEnvironmentVariable("BOT_COUNT"), out var bots) ? bots : 4,
    GameServerName = Environment.GetEnvironmentVariable("GAME_SERVER_NAME") ?? "Lorencia-1",
    GameHost = Environment.GetEnvironmentVariable("GAME_HOST") ?? string.Empty,
    UsernamePrefix = Environment.GetEnvironmentVariable("BOT_PREFIX") ?? "bot",
    Chat = Environment.GetEnvironmentVariable("BOT_CHAT") != "0",
    Quiet = Environment.GetEnvironmentVariable("BOT_QUIET") == "1",
    WalkRadius = float.TryParse(Environment.GetEnvironmentVariable("WALK_RADIUS"), out var walkRadius) ? walkRadius : 5f,
    WalkHoldSeconds = int.TryParse(Environment.GetEnvironmentVariable("WALK_HOLD_SECONDS"), out var walkHold) ? walkHold : 1,
    KeepInTown = Environment.GetEnvironmentVariable("KEEP_IN_TOWN") == "1"
};

using var cts = new CancellationTokenSource();
var tasks = Enumerable.Range(1, options.BotCount)
    .Select(i => new BotSession(options, i).RunAsync(cts.Token));
await Task.WhenAll(tasks);
