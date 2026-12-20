using ContinentOfCY.Game;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;
using ContinentOfCY.Shared.World;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class PlayerDeathTests
{
    [Fact]
    public void MonsterStrikeCanDropPlayerHpToZero()
    {
        var scene = Camp();
        var player = scene.AddPlayer(Hero(1, 2f));
        player.Hp = 8;
        scene.Tick();
        Assert.Equal(0, player.Hp);
        Assert.Single(scene.Hits);
        Assert.Equal(0, scene.Hits[0].TargetHp);
    }

    [Fact]
    public void CombatHitNotesPlayerDeath()
    {
        var world = World();
        var player = FieldHero(world);
        player.Hp = 0;
        var deaths = new HitDeaths(world.World, world.Presence);
        deaths.Note(new[] { new CombatEvent { TargetId = player.Id, TargetHp = 0 } }, 1000);
        Assert.True(player.DiedAtMs > 0);
    }

    [Fact]
    public void DeadPlayerStaysDownDuringLinger()
    {
        var world = World();
        var player = FieldHero(world);
        Kill(world, player, 1000);
        world.Presence.Tick(1000);
        Assert.Equal(0, player.Hp);
        Assert.Equal(50f, player.X);
        Assert.Equal(50f, player.Z);
        Assert.True(player.Present);
    }

    [Fact]
    public void DeadPlayerRespawnsAtTownWithFullHealth()
    {
        var world = World();
        var player = FieldHero(world);
        Kill(world, player, 1000);
        world.Presence.Tick(3000);
        Assert.Equal(player.MaxHp, player.Hp);
        Assert.Equal(SafeAreas.TownSpawnX, player.X);
        Assert.Equal(SafeAreas.TownSpawnZ, player.Z);
        Assert.Equal(0, player.DiedAtMs);
        Assert.Single(world.Presence.PlayerRespawns);
    }

    [Fact]
    public void DeadPlayerIgnoresMoveUntilRespawn()
    {
        var world = World();
        var player = FieldHero(world);
        Kill(world, player, 1000);
        Assert.False(LivingBody.CanAct(player));
        world.Presence.Tick(3000);
        Assert.True(LivingBody.CanAct(player));
    }

    [Fact]
    public void LeaveWhileDeadSavesTownSpawn()
    {
        var player = new WorldEntity { Kind = EntityKind.Player, Hp = 0, X = 40f, Z = -30f };
        var point = PlayerDeath.SavePoint(player);
        Assert.Equal(SafeAreas.TownSpawnX, point.X);
        Assert.Equal(SafeAreas.TownSpawnZ, point.Z);
    }

    [Fact]
    public void TownSpawnIsTheCurrentSafeArea()
    {
        var spawn = SafeAreas.NearestRespawn();
        Assert.Equal(0f, spawn.X);
        Assert.Equal(0f, spawn.Z);
        Assert.True(TownBounds.Contains(spawn.X, spawn.Z));
    }

    private static AggroWorld Camp()
    {
        return new AggroWorld(new AggroSetup());
    }

    private static DeathWorld World()
    {
        return new DeathWorld();
    }

    private static WorldEntity FieldHero(DeathWorld world)
    {
        return world.AddPlayer(50f, 50f);
    }

    private static void Kill(DeathWorld world, WorldEntity player, long nowMs)
    {
        player.Hp = 0;
        world.Presence.NoteDeath(player, nowMs);
    }

    private static CharacterInfo Hero(int id, float z)
    {
        return new CharacterInfo
        {
            Id = id,
            Name = "Hero",
            Z = z
        };
    }

    private sealed class DeathWorld
    {
        public DeathWorld()
        {
            World = new GameWorld(Catalog());
            var grid = new WalkGrid();
            var roam = new RoamService(World, new PathFinder(grid));
            var aggro = new AggroService(World, roam, new CombatSettings(800, 250), new ChasePath(grid, new PathFinder(grid)));
            Presence = new PresenceService(World, new PresenceSettings(2000, 5000), roam, aggro);
        }

        public GameWorld World { get; }
        public PresenceService Presence { get; }

        public WorldEntity AddPlayer(float x, float z)
        {
            return World.AddPlayer(new CharacterInfo { Id = 7, Name = "Hero", X = x, Z = z });
        }

        private static SpawnCatalog Catalog()
        {
            return new SpawnCatalog
            {
                Maps =
                {
                    new MapSpawns { Id = "test", Spawns = { } }
                }
            };
        }
    }
}
