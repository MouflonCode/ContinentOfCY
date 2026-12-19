using ContinentOfCY.Game;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class AggroServiceTests
{
    [Fact]
    public void NearbyPlayerStartsChase()
    {
        var scene = new AggroWorld(0f, 0f);
        scene.AddPlayer(1, 0f, 8f);
        scene.Tick(1000);
        Assert.Equal(AggroMode.Chase, scene.Mode());
        Assert.True(scene.Monster.DestZ > scene.Monster.Z);
    }

    [Fact]
    public void DistantPlayerDoesNotAggro()
    {
        var scene = new AggroWorld(0f, 0f);
        scene.AddPlayer(1, 0f, 16f);
        scene.Tick(1000);
        Assert.Equal(AggroMode.Roam, scene.Mode());
    }

    [Fact]
    public void ChaseClosesDistance()
    {
        var scene = new AggroWorld(0f, 0f);
        var player = scene.AddPlayer(1, 0f, 8f);
        var before = Distance(scene.Monster, player);
        for (var i = 0; i < 20; i++)
        {
            scene.Tick(1000 + (i * 50));
        }

        Assert.True(Distance(scene.Monster, player) < before);
    }

    [Fact]
    public void FleeingPlayerCausesReturnHome()
    {
        var scene = new AggroWorld(0f, 0f);
        var player = scene.AddPlayer(1, 0f, 8f);
        scene.Tick(1000);
        Assert.Equal(AggroMode.Chase, scene.Mode());

        player.Z = 30f;
        scene.World.MoveHash(player);
        scene.Tick(1100);
        Assert.Equal(AggroMode.Return, scene.Mode());
        Assert.Equal(scene.Monster.SpawnZ, scene.Monster.DestZ);
    }

    [Fact]
    public void MonsterReturnsNearSpawnThenRoams()
    {
        var scene = new AggroWorld(0f, 0f);
        var player = scene.AddPlayer(1, 0f, 8f);
        scene.Tick(1000);
        player.Z = 30f;
        scene.World.MoveHash(player);
        scene.Tick(1100);

        scene.Monster.X = 0.1f;
        scene.Monster.Z = 0.1f;
        scene.World.MoveHash(scene.Monster);
        scene.Tick(1200);
        Assert.Equal(AggroMode.Roam, scene.Mode());
    }

    [Fact]
    public void MonsterStrikesPlayerInRange()
    {
        var scene = new AggroWorld(0f, 0f);
        var player = scene.AddPlayer(1, 0f, 2f);
        scene.Tick(1000);
        Assert.Equal(AggroMode.Chase, scene.Mode());
        Assert.Single(scene.Hits);
        Assert.Equal(8, scene.Hits[0].Damage);
        Assert.Equal(92, player.Hp);
    }

    [Fact]
    public void NearestPlayerWinsAggro()
    {
        var scene = new AggroWorld(0f, 0f);
        scene.AddPlayer(1, 0f, 8f);
        var nearer = scene.AddPlayer(2, 0f, 4f);
        scene.Tick(1000);
        scene.World.TryAggro(scene.Monster.Id, out var aggro);
        Assert.Equal(nearer.Id, aggro.TargetId);
    }

    private static float Distance(WorldEntity a, WorldEntity b)
    {
        var dx = a.X - b.X;
        var dz = a.Z - b.Z;
        return MathF.Sqrt((dx * dx) + (dz * dz));
    }
}
