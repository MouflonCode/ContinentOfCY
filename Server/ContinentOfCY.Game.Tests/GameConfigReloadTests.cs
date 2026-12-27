using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class GameConfigReloadTests
{
    [Fact]
    public void LoadFileReadsExpRateAndSpawnPath()
    {
        using var files = new GameConfigFiles();
        var loaded = GameConfigLoader.LoadFile(files.ConfigPath);
        Assert.Equal(1, loaded.Values.ExpRate);
        Assert.Equal(Path.GetFullPath(files.SpawnPath), loaded.Values.SpawnConfig);
        Assert.Equal(80, FirstEnemy(loaded.Spawns).MaxHp);
    }

    [Fact]
    public void ReloadAppliesANewExpRateWithoutANewWorld()
    {
        using var files = new GameConfigFiles();
        using var scene = ReloadScene.Open(files);
        files.WriteConfig(GameConfigFiles.ConfigJson(10));
        scene.Reload.ApplyDue();
        Assert.Equal(10, scene.Exp.Rate);
        scene.KillDummy();
        Assert.Equal(80, scene.Killer.Experience);
        Assert.Equal(1, scene.World.OnlinePlayers);
    }

    [Fact]
    public void InvalidReloadKeepsTheLiveExpRate()
    {
        using var files = new GameConfigFiles();
        using var scene = ReloadScene.Open(files);
        files.WriteConfig("{");
        scene.Reload.ApplyDue();
        Assert.Equal(1, scene.Exp.Rate);
        scene.KillDummy();
        Assert.Equal(8, scene.Killer.Experience);
    }

    [Fact]
    public void SpawnReloadReplacesMonstersAndKeepsThePlayer()
    {
        using var files = new GameConfigFiles();
        using var scene = ReloadScene.Open(files);
        var oldId = scene.Dummy.Id;
        files.WriteSpawn(GameConfigFiles.SpawnJson(120, 2));
        scene.Reload.ApplyDue();
        Assert.Null(scene.World.Find(oldId));
        Assert.Same(scene.Killer, scene.World.Find(scene.Killer.Id));
        Assert.Equal(2, CountMonsters(scene.World));
        Assert.Equal(120, FirstLiveMonster(scene.World).MaxHp);
        Assert.Equal(1, scene.World.OnlinePlayers);
    }

    [Fact]
    public void InvalidSpawnReloadKeepsTheLiveMonsters()
    {
        using var files = new GameConfigFiles();
        using var scene = ReloadScene.Open(files);
        var oldId = scene.Dummy.Id;
        files.WriteSpawn("{");
        scene.Reload.ApplyDue();
        Assert.NotNull(scene.World.Find(oldId));
        Assert.Equal(80, scene.Dummy.MaxHp);
        Assert.Equal(1, CountMonsters(scene.World));
    }

    private static EnemyAttributes FirstEnemy(SpawnCatalog catalog)
    {
        return catalog.FindMap("test")!.Spawns[0].Enemy;
    }

    private static int CountMonsters(GameWorld world)
    {
        var ids = new List<int>();
        world.CopyMonsterIds(ids);
        return ids.Count;
    }

    private static WorldEntity FirstLiveMonster(GameWorld world)
    {
        var ids = new List<int>();
        world.CopyMonsterIds(ids);
        return world.Find(ids[0])!;
    }
}

internal sealed class ReloadScene : IDisposable
{
    private readonly LoopbackLink _link;
    private LiveSpawnWorld _spawns = null!;

    private ReloadScene(LoopbackLink link)
    {
        _link = link;
    }

    public GameWorld World { get; private set; } = null!;
    public PresenceService Presence { get; private set; } = null!;
    public ConfigReload Reload { get; private set; } = null!;
    public ExpSettings Exp { get; private set; } = null!;
    public WorldEntity Killer { get; private set; } = null!;
    public WorldEntity Dummy { get; private set; } = null!;

    public static ReloadScene Open(GameConfigFiles files)
    {
        var loaded = GameConfigLoader.LoadFile(files.ConfigPath);
        var world = new GameWorld(loaded.Spawns);
        var killer = world.AddPlayer(new CharacterInfo { Id = 1, Name = "Hero", Level = 1, X = 0f, Z = 0f });
        var link = LoopbackLink.Open();
        world.Attach(new GameSession(link.Connection, killer, 1));
        var scene = new ReloadScene(link);
        scene.Bind(world, killer, loaded, files);
        return scene;
    }

    private void Bind(GameWorld world, WorldEntity killer, LoadedGameConfig loaded, GameConfigFiles files)
    {
        World = world;
        Killer = killer;
        Exp = new ExpSettings(loaded.Values.ExpRate);
        Presence = CreatePresence(world);
        Reload = new ConfigReload(new ConfigWatch(files.ConfigPath, loaded.Values.SpawnConfig), Live(Exp), _spawns);
        Dummy = FirstMonster(world);
        Place(world, Dummy);
    }

    private PresenceService CreatePresence(GameWorld world)
    {
        var grid = new WalkGrid();
        var roam = new RoamService(world, new PathFinder(grid));
        var combat = new CombatSettings(800, 250);
        var aggro = new AggroService(world, roam, combat, new ChasePath(grid, new PathFinder(grid)));
        _spawns = new LiveSpawnWorld(world, aggro, roam);
        return new PresenceService(
            world,
            new PresenceSettings(2000, 5000),
            roam,
            aggro,
            new KillExpService(world, new ExpPartyBook(), Exp));
    }

    private static LiveGameConfig Live(ExpSettings exp)
    {
        return new LiveGameConfig(
            new CombatSettings(800, 250),
            new PresenceSettings(2000, 5000),
            exp,
            new TickStatsSettings(false));
    }

    public void Dispose()
    {
        _link.Dispose();
    }

    public void KillDummy()
    {
        Dummy.Hp = 0;
        Dummy.LastHitPlayerId = Killer.Id;
        Presence.NoteDeath(Dummy, 1000);
    }

    private static WorldEntity FirstMonster(GameWorld world)
    {
        var ids = new List<int>();
        world.CopyMonsterIds(ids);
        return world.Find(ids[0])!;
    }

    private static void Place(GameWorld world, WorldEntity dummy)
    {
        dummy.X = 0f;
        dummy.Z = 0f;
        dummy.SpawnX = 0f;
        dummy.SpawnZ = 0f;
        world.MoveHash(dummy);
    }
}
