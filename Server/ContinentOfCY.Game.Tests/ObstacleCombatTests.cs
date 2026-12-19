using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class ObstacleCombatTests
{
    [Fact]
    public void WallBlocksClearShot()
    {
        var grid = new WalkGrid();
        Assert.False(GridSight.Clear(grid, new Waypoint(0f, 0f), new Waypoint(4f, 4f)));
        Assert.True(GridSight.Clear(grid, new Waypoint(0f, 0f), new Waypoint(8f, 0f)));
    }

    [Fact]
    public void BowLockDoesNotFireThroughWall()
    {
        var scene = WalledDummy();
        scene.Combat.SetStance(scene.Player, WeaponStance.Bow);
        scene.World.FaceDummy(scene.Player);
        scene.World.Lock(scene.Player, SkillId.BasicAttack);
        scene.World.Tick();
        Assert.Empty(scene.World.Shots);
        Assert.Empty(scene.World.Hits);
    }

    [Fact]
    public void BowLockWalksToFiringStandThenShoots()
    {
        var scene = WalledDummy();
        scene.Combat.SetStance(scene.Player, WeaponStance.Bow);
        scene.World.Lock(scene.Player, SkillId.BasicAttack);
        scene.World.Advance(80);
        Assert.Contains(scene.World.Shots, shot => shot.SkillId == SkillId.StandardRanged);
        var grid = new WalkGrid();
        Assert.True(AttackStand.CanFire(
            grid,
            new Waypoint(scene.Player.X, scene.Player.Z),
            new Waypoint(scene.World.Dummy.X, scene.World.Dummy.Z),
            SkillCatalog.RangedRange));
    }

    [Fact]
    public void AttackStandAgreesForSameStart()
    {
        var grid = new WalkGrid();
        var from = new Waypoint(0f, 0f);
        var target = new Waypoint(4f, 4f);
        Assert.True(AttackStand.TryFind(grid, from, target, SkillCatalog.RangedRange, out var first));
        Assert.True(AttackStand.TryFind(grid, from, target, SkillCatalog.RangedRange, out var second));
        Assert.Equal(first.X, second.X);
        Assert.Equal(first.Z, second.Z);
        Assert.True(AttackStand.CanFire(grid, first, target, SkillCatalog.RangedRange));
    }

    [Fact]
    public void MeleeCannotHitThroughWall()
    {
        var scene = new CombatWorld();
        scene.PlaceDummy(2.8f, 2.5f);
        var player = scene.AddPlayer(1.2f, 2.5f);
        scene.Lock(player, SkillId.BasicAttack);
        scene.Tick();
        Assert.Empty(scene.Hits);
        Assert.Equal(80, scene.Dummy.Hp);
    }

    [Fact]
    public void MonsterCannotStrikeThroughWall()
    {
        var scene = new AggroWorld(new AggroSetup { MonsterX = 2.8f, MonsterZ = 2.5f, AggroRadius = 6f });
        var player = scene.AddPlayer(new CharacterInfo { Id = 1, Name = "Hero", X = 1.2f, Z = 2.5f });
        scene.Tick();
        Assert.Empty(scene.Hits);
        Assert.Equal(100, player.Hp);
    }

    [Fact]
    public void ChasingDummyWalksAroundWall()
    {
        var scene = new AggroWorld(new AggroSetup { MonsterX = 4f, MonsterZ = 4f, AggroRadius = 6f });
        var player = scene.AddPlayer(new CharacterInfo { Id = 1, Name = "Hero", X = 0f, Z = 0f });
        var before = Distance(scene.Monster, player);
        TickMany(scene, 30);
        Assert.Equal(AggroMode.Chase, scene.Mode());
        Assert.True(Distance(scene.Monster, player) < before);
        Assert.False(scene.Monster.X == 4f && scene.Monster.Z == 4f);
    }

    private static WalledScene WalledDummy()
    {
        var world = new CombatWorld();
        world.PlaceDummy(4f, 4f);
        var player = world.AddPlayer(0f, 0f);
        return new WalledScene(world, player);
    }

    private readonly record struct WalledScene(CombatWorld World, WorldEntity Player)
    {
        public PlayerCombatService Combat => World.Combat;
    }

    private static void TickMany(AggroWorld scene, int count)
    {
        for (var i = 0; i < count; i++)
        {
            scene.Tick();
        }
    }

    private static float Distance(WorldEntity a, WorldEntity b)
    {
        var dx = a.X - b.X;
        var dz = a.Z - b.Z;
        return MathF.Sqrt((dx * dx) + (dz * dz));
    }
}
