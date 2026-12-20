using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class CrowdRankSkipTests
{
    [Fact]
    public void FullCrowdHasNoFreeSlot()
    {
        Assert.False(AoiCrowd.HasFreeSlot(CrowdLimits.VisiblePlayers));
        Assert.True(AoiCrowd.HasFreeSlot(CrowdLimits.VisiblePlayers - 1));
    }

    [Fact]
    public void FullCrowdKeepsKnownPlayersUntilASlotOpens()
    {
        using var scene = CrowdReplicationTests.PackedScene();
        var viewer = scene.Sessions[0];
        var hidden = scene.Sessions[scene.Sessions.Count - 1];
        var dropped = KnownOther(scene, viewer);

        Assert.False(GameBroadcaster.Knows(viewer, hidden.Entity.Id));
        scene.Sync();
        Assert.False(GameBroadcaster.Knows(viewer, hidden.Entity.Id));
        Assert.Equal(CrowdLimits.VisiblePlayers, CrowdReplicationTests.KnownPlayers(viewer));

        dropped.Entity.X = 80f;
        scene.World.MoveHash(dropped.Entity);
        scene.Sync();

        Assert.False(GameBroadcaster.Knows(viewer, dropped.Entity.Id));
        Assert.True(GameBroadcaster.Knows(viewer, hidden.Entity.Id));
        Assert.Equal(CrowdLimits.VisiblePlayers, CrowdReplicationTests.KnownPlayers(viewer));
    }

    private static GameSession KnownOther(CrowdScene scene, GameSession viewer)
    {
        foreach (var session in scene.Sessions)
        {
            if (session != viewer && GameBroadcaster.Knows(viewer, session.Entity.Id))
            {
                return session;
            }
        }

        throw new InvalidOperationException("Packed viewer knew no other player.");
    }
}
