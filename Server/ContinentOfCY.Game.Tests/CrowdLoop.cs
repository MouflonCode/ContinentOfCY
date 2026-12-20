using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game.Tests;

internal sealed class CrowdLoop
{
    public CrowdLoop(CrowdScene scene)
    {
        Scene = scene;
        var grid = new WalkGrid();
        var roam = new RoamService(scene.World, new PathFinder(grid));
        var settings = new CombatSettings(800, 250);
        var chasePath = new ChasePath(grid, new PathFinder(grid));
        var aggro = new AggroService(scene.World, roam, settings, chasePath);
        var presence = new PresenceService(scene.World, new PresenceSettings(2000, 5000), roam, aggro);
        var playerMoves = new PlayerMoveService(scene.World, new PathFinder(grid));
        var roll = AlwaysHitRoll.Instance;
        var projectiles = new ProjectileService(scene.World, presence, aggro, grid, roll);
        var fire = new CombatFire(
            settings,
            presence,
            aggro,
            new CombatDelivery(projectiles, new LineFire(scene.World, grid, presence, aggro, roll), grid),
            roll);
        var combat = new PlayerCombatService(scene.World, scene.World.Locks, fire, new CombatChase(scene.World, chasePath));
        var movers = new WorldMovers(aggro, roam, playerMoves, combat, projectiles);
        Loop = new GameLoop(scene.World, scene.Broadcaster, presence, movers, scene.Aoi);
    }

    public CrowdScene Scene { get; }
    public GameLoop Loop { get; }
}
