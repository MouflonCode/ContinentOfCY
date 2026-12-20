using Xunit;

namespace ContinentOfCY.Game.Tests;

internal sealed class AoiWalk : IDisposable
{
    private AoiWalk(CrowdScene scene, GameSession viewer, GameSession walker)
    {
        Scene = scene;
        Viewer = viewer;
        Walker = walker;
    }

    public CrowdScene Scene { get; }
    public GameSession Viewer { get; }
    public GameSession Walker { get; }

    public static AoiWalk Open(float viewerX, float walkerX)
    {
        var scene = new CrowdScene();
        var viewer = scene.AddPlayer(1, viewerX, 0f);
        var walker = scene.AddPlayer(2, walkerX, 0f);
        return new AoiWalk(scene, viewer, walker);
    }

    public void Match()
    {
        AoiMatch.Sync(Scene);
    }

    public void Expect(bool visible)
    {
        Assert.Equal(visible, GameBroadcaster.Knows(Viewer, Walker.Entity.Id));
    }

    public void Step(float x, bool visible)
    {
        Place(x);
        Match();
        Expect(visible);
    }

    public void Place(float x)
    {
        Walker.Entity.X = x;
        Walker.Entity.Z = 0f;
        Walker.Entity.DestX = x;
        Walker.Entity.DestZ = 0f;
        Scene.World.MoveHash(Walker.Entity);
    }

    public void Dispose()
    {
        Scene.Dispose();
    }
}
