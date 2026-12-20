using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class TownRadiusTests
{
    [Fact]
    public void TownPlayerEntersAtTwentyTwoAndStaysUntilTwentySix()
    {
        AssertWalk(new RadiusWalk(-10f, 12.1f, 12f, 16f, 16.1f));
    }

    [Fact]
    public void FieldPlayerStillEntersAtFortyAndStaysUntilFortySix()
    {
        AssertWalk(new RadiusWalk(5f, 45.1f, 44.9f, 50.9f, 51.1f));
    }

    [Fact]
    public void TownViewerHidesTownPlayerAtThirtyAndKeepsFieldPlayerAtThirty()
    {
        using var scene = new CrowdScene();
        var viewer = scene.AddPlayer(1, 20f, 0f);
        var town = scene.AddPlayer(2, -10f, 0f);
        var field = scene.AddPlayer(3, 50f, 0f);
        AoiMatch.Sync(scene);

        Assert.True(SafeZone.Contains(viewer.Entity));
        Assert.True(SafeZone.Contains(town.Entity));
        Assert.False(SafeZone.Contains(field.Entity));
        Assert.False(GameBroadcaster.Knows(viewer, town.Entity.Id));
        Assert.True(GameBroadcaster.Knows(viewer, field.Entity.Id));
    }

    [Fact]
    public void FullTownSlotsSwapInCloserHiddenPlayer()
    {
        using var scene = TownCapCrowd.PackedEastTown();
        var viewer = scene.Sessions[0];
        var hidden = TownCapCrowd.HiddenTownOther(scene, viewer);
        var farthest = FarthestKnownTown(scene, viewer);

        Assert.Equal(CrowdLimits.VisiblePlayers, TownCapCrowd.KnownTown(scene, viewer));
        Assert.False(GameBroadcaster.Knows(viewer, hidden.Entity.Id));

        TownCapCrowd.Walk(scene, hidden, viewer.Entity.X + 0.2f);

        Assert.True(GameBroadcaster.Knows(viewer, hidden.Entity.Id));
        Assert.False(GameBroadcaster.Knows(viewer, farthest.Entity.Id));
        Assert.Equal(CrowdLimits.VisiblePlayers, TownCapCrowd.KnownTown(scene, viewer));
    }

    private static void AssertWalk(RadiusWalk walk)
    {
        using var scene = AoiWalk.Open(walk.ViewerX, walk.StartX);
        scene.Match();
        scene.Expect(false);
        scene.Step(walk.EnterX, true);
        scene.Step(walk.LeaveX, true);
        scene.Step(walk.GoneX, false);
    }

    private static GameSession FarthestKnownTown(CrowdScene scene, GameSession viewer)
    {
        var farthest = new TownFarthest();
        foreach (var session in scene.Sessions)
        {
            farthest.Consider(viewer, session);
        }

        return farthest.Session ?? throw new InvalidOperationException("Packed viewer knew no town player.");
    }

    private readonly record struct RadiusWalk(
        float ViewerX,
        float StartX,
        float EnterX,
        float LeaveX,
        float GoneX);

    private sealed class TownFarthest
    {
        public GameSession? Session { get; private set; }
        private float _distance = -1f;

        public void Consider(GameSession viewer, GameSession session)
        {
            if (!IsKnownTownOther(viewer, session))
            {
                return;
            }

            TakeIfFarther(viewer, session);
        }

        private void TakeIfFarther(GameSession viewer, GameSession session)
        {
            var distance = Interest.DistanceSquared(viewer.Entity, session.Entity);
            if (distance <= _distance)
            {
                return;
            }

            Session = session;
            _distance = distance;
        }

        private static bool IsKnownTownOther(GameSession viewer, GameSession session)
        {
            return session != viewer
                && SafeZone.Contains(session.Entity)
                && GameBroadcaster.Knows(viewer, session.Entity.Id);
        }
    }
}
