using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class TownCapTests
{
    [Fact]
    public void PackedTownCapsTownPlayersAndKeepsLockTarget()
    {
        using var scene = TownCapCrowd.PackedEastTown();
        var viewer = scene.Sessions[0];
        var hidden = TownCapCrowd.HiddenTownOther(scene, viewer);

        Assert.Equal(CrowdLimits.VisiblePlayers, TownCapCrowd.KnownTown(scene, viewer));
        Assert.False(GameBroadcaster.Knows(viewer, hidden.Entity.Id));

        scene.Pin(viewer, hidden.Entity.Id);
        scene.Sync();
        Assert.True(GameBroadcaster.Knows(viewer, hidden.Entity.Id));
        Assert.Equal(CrowdLimits.VisiblePlayers, TownCapCrowd.KnownTown(scene, viewer));
    }

    [Fact]
    public void FieldPlayersSeeEachOtherPastTheTownCap()
    {
        using var scene = TownCapCrowd.FieldPack(70);
        var left = scene.Sessions[0];
        var right = scene.Sessions[1];

        Assert.True(GameBroadcaster.Knows(left, right.Entity.Id));
        Assert.True(GameBroadcaster.Knows(right, left.Entity.Id));
        Assert.Equal(69, TownCapCrowd.KnownField(scene, left));
        Assert.Equal(0, TownCapCrowd.KnownTown(scene, left));
    }

    [Fact]
    public void GateViewerCapsTownPlayersAndKeepsFieldPlayers()
    {
        using var scene = TownCapCrowd.GateCrowd();
        var viewer = scene.Sessions[0];
        var fieldA = scene.Sessions[scene.Sessions.Count - 2];
        var fieldB = scene.Sessions[scene.Sessions.Count - 1];

        Assert.Equal(CrowdLimits.VisiblePlayers, TownCapCrowd.KnownTown(scene, viewer));
        Assert.True(GameBroadcaster.Knows(viewer, fieldA.Entity.Id));
        Assert.True(GameBroadcaster.Knows(viewer, fieldB.Entity.Id));
        Assert.Equal(2, TownCapCrowd.KnownField(scene, viewer));
    }

    [Fact]
    public void TownViewerStillSeesNearbyFieldPlayer()
    {
        using var scene = TownCapCrowd.PackedEastTown();
        var viewer = scene.Sessions[0];
        var field = scene.AddPlayer(90, TownCapCrowd.FieldX, 0f);
        scene.Sync();

        Assert.True(GameBroadcaster.Knows(viewer, field.Entity.Id));
        Assert.Equal(CrowdLimits.VisiblePlayers, TownCapCrowd.KnownTown(scene, viewer));
        Assert.Equal(1, TownCapCrowd.KnownField(scene, viewer));
    }

    [Fact]
    public void WalkingOutOfTownFreesATownSlot()
    {
        using var scene = TownCapCrowd.PackedEastTown();
        var viewer = scene.Sessions[0];
        var walker = TownCapCrowd.KnownTownOther(scene, viewer);

        TownCapCrowd.Walk(scene, walker, TownCapCrowd.FieldX);

        Assert.True(GameBroadcaster.Knows(viewer, walker.Entity.Id));
        Assert.False(SafeZone.Contains(walker.Entity));
        Assert.Equal(CrowdLimits.VisiblePlayers, TownCapCrowd.KnownTown(scene, viewer));
        Assert.Equal(1, TownCapCrowd.KnownField(scene, viewer));
    }

    [Fact]
    public void WalkingIntoTownAppliesTownCap()
    {
        using var scene = TownCapCrowd.PackedEastTown();
        var viewer = scene.Sessions[0];
        var walker = scene.AddPlayer(90, TownCapCrowd.FieldX, 0f);
        scene.Sync();
        Assert.True(GameBroadcaster.Knows(viewer, walker.Entity.Id));
        Assert.Equal(CrowdLimits.VisiblePlayers, TownCapCrowd.KnownTown(scene, viewer));

        TownCapCrowd.Walk(scene, walker, 22f);

        Assert.True(SafeZone.Contains(walker.Entity));
        Assert.True(GameBroadcaster.Knows(viewer, walker.Entity.Id));
        Assert.Equal(CrowdLimits.VisiblePlayers, TownCapCrowd.KnownTown(scene, viewer));
        Assert.Equal(0, TownCapCrowd.KnownField(scene, viewer));
    }
}
