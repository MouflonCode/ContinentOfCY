using ContinentOfCY.Game;
using ContinentOfCY.Persistence;
using ContinentOfCY.Shared.Pathing;

var connectionString = Env.Get(
    "CY_DB",
    "Host=127.0.0.1;Port=5432;Database=continentofcy;Username=cy;Password=cy");
var port = Env.GetInt("GAME_PORT", 7201);
var name = Env.Get("GAME_SERVER_NAME", "Lorencia-1");
var advertiseHost = Env.Get("GAME_SERVER_HOST", "127.0.0.1");

await DatabaseBootstrap.EnsureCreatedAsync(connectionString, CancellationToken.None);
var key = GameServerKeyStore.Resolve();
ItemCatalogStartup.Load();
var loaded = LoadConfig();
var world = new GameWorld(loaded.Spawns);
var observers = new ObserverBook();
var broadcaster = new GameBroadcaster(world, observers);
var join = new JoinService(connectionString, key);
var combat = CombatSettings.FromEnv();
var exp = ExpSettings.FromEnv();
var presenceSettings = PresenceSettings.FromEnv();
var tickSettings = TickStatsSettings.FromEnv();
var live = new LiveGameConfig(combat, presenceSettings, exp, tickSettings);
live.Apply(loaded.Values);
var grid = new WalkGrid();
var roam = new RoamService(world, new PathFinder(grid));
var playerMoves = new PlayerMoveService(world, new PathFinder(grid));
var chasePath = new ChasePath(grid, new PathFinder(grid));
var aggro = new AggroService(world, roam, combat, chasePath);
var presence = new PresenceService(
    world,
    presenceSettings,
    roam,
    aggro,
    new KillExpService(world, new ExpPartyBook(), exp));
var moveRelay = new MoveRelay(world, observers);
var aoi = new AoiService(world, observers, moveRelay);
var projectiles = new ProjectileService(world, presence, aggro, grid);
var lines = new LineFire(world, grid, presence, aggro);
var fire = new CombatFire(combat, presence, aggro, new CombatDelivery(projectiles, lines, grid));
var chase = new CombatChase(world, chasePath);
var playerCombat = new PlayerCombatService(world, world.Locks, fire, chase);
var gate = new WorldGate(broadcaster, aoi, new JoinReply(combat), new ChatService(world));
var handler = new GameClientHandler(world, gate, join, playerCombat);
var movers = new WorldMovers(aggro, roam, playerMoves, playerCombat, projectiles);
var reload = new ConfigReload(
    new ConfigWatch(GameConfigPath.Resolve(), loaded.Values.SpawnConfig),
    live,
    new LiveSpawnWorld(world, aggro, roam));
var loop = new GameLoop(world, broadcaster, presence, movers, aoi);
loop.UseReload(reload);
var host = new GameHost(handler, port, name);
var heartbeat = new GameServerHeartbeat(
    new GameServerRegistry(connectionString),
    world,
    new GameServerIdentity { Key = key, Name = name, Host = advertiseHost, Port = port });
var reporter = new TickReporter(loop.Ticks, tickSettings);

using var cts = new CancellationTokenSource();
_ = loop.RunAsync(cts.Token);
_ = heartbeat.RunAsync(cts.Token);
_ = reporter.RunAsync(cts.Token);
await host.RunAsync(cts.Token);

static LoadedGameConfig LoadConfig()
{
    try
    {
        return GameConfigLoader.LoadStartup(GameConfigPath.Resolve());
    }
    catch (Exception ex) when (ex is GameConfigException or SpawnConfigException)
    {
        Console.WriteLine(ex.Message);
        Environment.Exit(1);
        throw;
    }
}
