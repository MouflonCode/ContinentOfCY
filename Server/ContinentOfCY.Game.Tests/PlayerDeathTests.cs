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
        var slain = KillFieldHero(1000);
        Assert.Equal(0, slain.Player.Hp);
        Assert.Equal(50f, slain.Player.X);
        Assert.Equal(50f, slain.Player.Z);
        Assert.True(slain.Player.Present);
    }

    [Fact]
    public void DeadPlayerRespawnsInTownWithFullHealth()
    {
        var slain = KillFieldHero(3000);
        Assert.Equal(slain.Player.MaxHp, slain.Player.Hp);
        AssertWalkableTown(slain.Player.X, slain.Player.Z);
        Assert.Equal(0, slain.Player.DiedAtMs);
        Assert.Single(slain.World.Presence.PlayerRespawns);
    }

    [Fact]
    public void TownRespawnsUseMoreThanOneWalkablePoint()
    {
        var grid = new WalkGrid();
        var random = new Random(7);
        var first = SafeRespawn.Pick(grid, random);
        var foundOther = false;
        for (var i = 0; i < 24; i++)
        {
            var next = SafeRespawn.Pick(grid, random);
            AssertWalkableTown(next.X, next.Z);
            foundOther = foundOther || next.X != first.X || next.Z != first.Z;
        }

        Assert.True(foundOther);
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

    private static SlainHero KillFieldHero(long tickMs)
    {
        var world = World();
        var player = FieldHero(world);
        Kill(world, player, 1000);
        world.Presence.Tick(tickMs);
        return new SlainHero(world, player);
    }

    [Fact]
    public void LeaveWhileDeadSavesWalkableTownPoint()
    {
        var player = new WorldEntity { Kind = EntityKind.Player, Hp = 0, X = 40f, Z = -30f };
        var point = PlayerDeath.SavePoint(player);
        AssertWalkableTown(point.X, point.Z);
    }

    [Fact]
    public void TownSpawnStaysInsideTheCurrentSafeArea()
    {
        var spawn = SafeAreas.NearestRespawn();
        Assert.Equal(0f, spawn.X);
        Assert.Equal(0f, spawn.Z);
        Assert.True(TownBounds.Contains(spawn.X, spawn.Z));
    }

    private static void AssertWalkableTown(float x, float z)
    {
        Assert.True(SafeRespawn.IsWalkableTown(new WalkGrid(), x, z));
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

    private readonly record struct SlainHero(DeathWorld World, WorldEntity Player);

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
