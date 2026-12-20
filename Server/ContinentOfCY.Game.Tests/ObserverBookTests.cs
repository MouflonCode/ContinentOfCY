using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class ObserverBookTests
{
    [Fact]
    public void RememberAndForgetStayInSyncWithKnown()
    {
        using var scene = new CrowdScene();
        var viewer = scene.AddPlayer(1, -12f, 0f);
        var other = scene.AddPlayer(2, -11f, 0f);

        scene.Sync();

        Assert.True(GameBroadcaster.Knows(viewer, other.Entity.Id));
        Assert.True(scene.Observers.Observes(new EntityPair(other.Entity.Id, viewer.Entity.Id)));
        Assert.True(GameBroadcaster.Knows(other, viewer.Entity.Id));
        Assert.True(scene.Observers.Observes(new EntityPair(viewer.Entity.Id, other.Entity.Id)));
    }

    [Fact]
    public async Task LeaveClearsKnownAndObserverBook()
    {
        using var scene = new CrowdScene();
        var viewer = scene.AddPlayer(1, -12f, 0f);
        var leaving = scene.AddPlayer(2, -11f, 0f);
        scene.Sync();

        scene.World.TryDetach(leaving);
        scene.Sessions.Remove(leaving);
        await scene.Aoi.NotifyLeaveAsync(leaving, CancellationToken.None);

        Assert.False(GameBroadcaster.Knows(viewer, leaving.Entity.Id));
        Assert.False(scene.Observers.Observes(new EntityPair(leaving.Entity.Id, viewer.Entity.Id)));
        Assert.False(scene.Observers.Observes(new EntityPair(viewer.Entity.Id, leaving.Entity.Id)));
    }

    [Fact]
    public void CopyObserversMatchesRememberAndForget()
    {
        var book = new ObserverBook();
        book.Remember(new EntityPair(7, 1));
        book.Remember(new EntityPair(7, 2));
        var ids = new List<int>();

        book.CopyObservers(7, ids);
        Assert.Equal(2, ids.Count);
        Assert.Contains(1, ids);
        Assert.Contains(2, ids);

        book.Forget(new EntityPair(7, 1));
        book.CopyObservers(7, ids);
        Assert.Equal(new[] { 2 }, ids);
        Assert.False(book.Observes(new EntityPair(7, 1)));
        Assert.True(book.Observes(new EntityPair(7, 2)));
    }
}
