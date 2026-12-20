using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.World;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class PlayerGaitTests
{
    [Fact]
    public void TownMoveStaysAtWalkSpeed()
    {
        var player = Player(0f, 0f);
        Assert.Equal(PlayerGait.WalkSpeed, Step(player, 2f));
        Assert.Equal(0f, player.FieldMoveSeconds);
    }

    [Fact]
    public void FieldMoveWalksThenRuns()
    {
        var player = Player(50f, 50f);
        Assert.Equal(PlayerGait.WalkSpeed, Step(player, 1.4f));
        Assert.Equal(PlayerGait.RunSpeed, Step(player, 0.2f));
    }

    [Fact]
    public void StopResetsFieldRun()
    {
        var player = Player(50f, 50f);
        Step(player, 2f);
        PlayerMoveGait.Rest(player);
        Assert.Equal(0f, player.FieldMoveSeconds);
        Assert.Equal(PlayerGait.WalkSpeed, Step(player, 0.05f));
    }

    [Fact]
    public void EnteringTownDropsBackToWalk()
    {
        var player = Player(50f, 50f);
        Step(player, 2f);
        player.X = 0f;
        player.Z = 0f;
        Assert.Equal(PlayerGait.WalkSpeed, Step(player, 0.05f));
        Assert.Equal(0f, player.FieldMoveSeconds);
    }

    [Fact]
    public void MonsterKeepsSpawnMoveSpeed()
    {
        var monster = new WorldEntity
        {
            Kind = EntityKind.Monster,
            X = 50f,
            Z = 50f,
            MoveSpeed = 3.5f,
            FieldMoveSeconds = 4f
        };

        Assert.Equal(3.5f, PlayerMoveGait.Speed(monster, 0.05f));
        PlayerMoveGait.Rest(monster);
        Assert.Equal(4f, monster.FieldMoveSeconds);
    }

    [Fact]
    public void ClockMatchesSharedGait()
    {
        var clock = new PlayerGaitClock();
        Assert.Equal(PlayerGait.WalkSpeed, clock.Advance(50f, 50f, 1.4f));
        Assert.False(clock.Running(50f, 50f));
        Assert.Equal(PlayerGait.RunSpeed, clock.Advance(50f, 50f, 0.2f));
        Assert.True(clock.Running(50f, 50f));
        clock.Rest();
        Assert.Equal(PlayerGait.WalkSpeed, clock.Advance(0f, 0f, 2f));
        Assert.False(clock.Running(0f, 0f));
    }

    private static WorldEntity Player(float x, float z)
    {
        return new WorldEntity
        {
            Kind = EntityKind.Player,
            X = x,
            Z = z,
            MoveSpeed = PlayerGait.WalkSpeed
        };
    }

    private static float Step(WorldEntity player, float deltaSeconds)
    {
        return PlayerMoveGait.Speed(player, deltaSeconds);
    }
}
