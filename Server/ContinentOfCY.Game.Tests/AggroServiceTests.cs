using System;
using ContinentOfCY.Game;
using ContinentOfCY.Shared.Messages;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class AggroServiceTests
{
    [Fact]
    public void NearbyPlayerStartsChase()
    {
        var scene = Camp();
        scene.AddPlayer(Hero(1, 5f));
        scene.Tick();
        Assert.Equal(AggroMode.Chase, scene.Mode());
        Assert.True(scene.Monster.DestZ > scene.Monster.Z);
    }

    [Fact]
    public void DistantPlayerDoesNotAggro()
    {
        var scene = Camp();
        scene.AddPlayer(Hero(1, 8f));
        scene.Tick();
        Assert.Equal(AggroMode.Roam, scene.Mode());
    }

    [Fact]
    public void ChaseClosesDistance()
    {
        var scene = Camp();
        var player = scene.AddPlayer(Hero(1, 5f));
        var before = Distance(scene.Monster, player);
        TickMany(scene, 20);
        Assert.True(Distance(scene.Monster, player) < before);
    }

    [Fact]
    public void FleeingPlayerCausesReturnHome()
    {
        var scene = Camp();
        var player = scene.AddPlayer(Hero(1, 5f));
        scene.Tick();
        Assert.Equal(AggroMode.Chase, scene.Mode());

        MovePlayer(scene, player, 20f);
        scene.Tick();
        Assert.Equal(AggroMode.Return, scene.Mode());
        Assert.Equal(scene.Monster.SpawnZ, scene.Monster.DestZ);
    }

    [Fact]
    public void MonsterReturnsNearSpawnThenRoams()
    {
        var scene = Camp();
        var player = scene.AddPlayer(Hero(1, 5f));
        scene.Tick();
        MovePlayer(scene, player, 20f);
        scene.Tick();

        scene.Monster.X = 0.1f;
        scene.Monster.Z = 0.1f;
        scene.World.MoveHash(scene.Monster);
        scene.Tick();
        Assert.Equal(AggroMode.Roam, scene.Mode());
    }

    [Fact]
    public void MonsterStrikesPlayerInRange()
    {
        var scene = Camp();
        var player = scene.AddPlayer(Hero(1, 2f));
        scene.Tick();
        Assert.Equal(AggroMode.Chase, scene.Mode());
        Assert.Single(scene.Hits);
        Assert.Equal(8, scene.Hits[0].Damage);
        Assert.Equal(92, player.Hp);
    }

    [Fact]
    public void MonsterDoesNotStrikeFromTheBack()
    {
        var scene = Camp();
        var player = scene.AddPlayer(Hero(1, 2f));
        scene.Monster.Yaw = (float)Math.PI;
        scene.Tick();
        Assert.Empty(scene.Hits);
        Assert.Equal(100, player.Hp);
        TickMany(scene, 8);
        Assert.Equal(92, player.Hp);
    }

    [Fact]
    public void NearestPlayerWinsAggro()
    {
        var scene = Camp();
        scene.AddPlayer(Hero(1, 5f));
        var nearer = scene.AddPlayer(Hero(2, 3f));
        scene.Tick();
        scene.World.TryAggro(scene.Monster.Id, out var aggro);
        Assert.Equal(nearer.Id, aggro.TargetId);
    }

    [Fact]
    public void WiderAggroRadiusPullsAFartherPlayer()
    {
        var scene = new AggroWorld(new AggroSetup { AggroRadius = 10f });
        scene.AddPlayer(Hero(1, 8f));
        scene.Tick();
        Assert.Equal(AggroMode.Chase, scene.Mode());
    }

    [Fact]
    public void MonsterWalksSlowerThanPlayer()
    {
        var scene = Camp();
        scene.AddPlayer(Hero(1, 5f));
        scene.Tick();
        Assert.True(scene.Monster.Z < MovementTicker.Speed * 0.05f);
        Assert.Equal(EnemyDefaults.MoveSpeed, scene.Monster.MoveSpeed);
    }

    private static AggroWorld Camp()
    {
        return new AggroWorld(new AggroSetup());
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

    private static void MovePlayer(AggroWorld scene, WorldEntity player, float z)
    {
        player.Z = z;
        scene.World.MoveHash(player);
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
