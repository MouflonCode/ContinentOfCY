using ContinentOfCY.Game;
using ContinentOfCY.Persistence;

var connectionString = Env.Get(
    "CY_DB",
    "Host=127.0.0.1;Port=5432;Database=continentofcy;Username=cy;Password=cy");
var port = Env.GetInt("GAME_PORT", 7201);
var gameServerId = Env.GetInt("GAME_SERVER_ID", 1);
var name = Env.Get("GAME_SERVER_NAME", "Lorencia-1");

await DatabaseBootstrap.EnsureCreatedAsync(connectionString, CancellationToken.None);
var world = new GameWorld();
var broadcaster = new GameBroadcaster(world);
var join = new JoinService(connectionString, gameServerId);
var combat = CombatSettings.FromEnv();
var presence = new PresenceService(world, PresenceSettings.FromEnv());
var attacks = new AttackService(world, combat, presence);
var handler = new GameClientHandler(world, broadcaster, join, attacks, combat);
var loop = new GameLoop(world, broadcaster, presence);
var host = new GameHost(handler, port, name);

using var cts = new CancellationTokenSource();
_ = loop.RunAsync(cts.Token);
await host.RunAsync(cts.Token);
