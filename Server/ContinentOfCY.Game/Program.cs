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
var world = CreateWorld();
var observers = new ObserverBook();
var broadcaster = new GameBroadcaster(world, observers);
var join = new JoinService(connectionString, key);
var combat = CombatSettings.FromEnv();
var grid = new WalkGrid();
var roam = new RoamService(world, new PathFinder(grid));
var playerMoves = new PlayerMoveService(world, new PathFinder(grid));
var chasePath = new ChasePath(grid, new PathFinder(grid));
var aggro = new AggroService(world, roam, combat, chasePath);
var presence = new PresenceService(world, PresenceSettings.FromEnv(), roam, aggro);
var moveRelay = new MoveRelay(world, observers);
var aoi = new AoiService(world, observers, moveRelay);
var projectiles = new ProjectileService(world, presence, aggro, grid);
var lines = new LineFire(world, grid, presence, aggro);
var fire = new CombatFire(combat, presence, aggro, new CombatDelivery(projectiles, lines, grid));
var chase = new CombatChase(world, chasePath);
var playerCombat = new PlayerCombatService(world, world.Locks, fire, chase);
var gate = new WorldGate(broadcaster, aoi, new JoinReply(combat));
var handler = new GameClientHandler(world, gate, join, playerCombat);
var movers = new WorldMovers(aggro, roam, playerMoves, playerCombat, projectiles);
var loop = new GameLoop(world, broadcaster, presence, movers, aoi);
var host = new GameHost(handler, port, name);
var heartbeat = new GameServerHeartbeat(
    new GameServerRegistry(connectionString),
    world,
    new GameServerIdentity { Key = key, Name = name, Host = advertiseHost, Port = port });
var reporter = new TickReporter(loop.Ticks, TickStatsSettings.FromEnv());

using var cts = new CancellationTokenSource();
_ = loop.RunAsync(cts.Token);
_ = heartbeat.RunAsync(cts.Token);
_ = reporter.RunAsync(cts.Token);
await host.RunAsync(cts.Token);

static GameWorld CreateWorld()
{
    try
    {
        return new GameWorld(SpawnConfigLoader.Load(SpawnConfigPath.Resolve()));
    }
    catch (SpawnConfigException ex)
    {
        Console.WriteLine(ex.Message);
        Environment.Exit(1);
        throw;
    }
}
