using ContinentOfCY.Shared.Protocol;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class CrowdReplicationTests
{
    [Fact]
    public async Task MoveReachesObserversAndSkipsUnknownSessions()
    {
        using var scene = new CrowdScene();
        var mover = scene.AddPlayer(1, -12f, 0f);
        var observer = scene.AddPlayer(2, -11f, 0f);
        var stranger = scene.AddPlayer(3, -80f, 0f);
        scene.Sync();
        await scene.DrainAllAsync();

        scene.Broadcaster.EnqueueKnown(mover.Entity.Id, Opcode.EntityMove, scene.Payloads.WriteMove(mover.Entity));

        Assert.True(await HasMoveAsync(scene, observer));
        Assert.True(await HasMoveAsync(scene, mover));
        Assert.False(await HasMoveAsync(scene, stranger));
    }

    [Fact]
    public async Task FarObserverSkipsMidPeriodMove()
    {
        using var scene = await FarSceneAsync();
        var mover = scene.Sessions[0];
        var far = scene.Sessions[1];

        scene.Moves.Enqueue(Pulse(scene, mover, 2, false));

        Assert.False(await HasMoveAsync(scene, far));
        Assert.True(await HasMoveAsync(scene, mover));
    }

    [Fact]
    public async Task LockTargetStillGetsFarMove()
    {
        using var scene = await FarSceneAsync();
        var mover = scene.Sessions[0];
        var far = scene.Sessions[1];
        scene.Pin(far, mover.Entity.Id);

        scene.Moves.Enqueue(Pulse(scene, mover, 2, false));

        Assert.True(await HasMoveAsync(scene, far));
    }

    [Fact]
    public async Task StopSnapshotStillGoesOut()
    {
        using var scene = await FarSceneAsync();
        scene.Moves.Enqueue(Pulse(scene, scene.Sessions[0], 2, true));

        Assert.True(await HasMoveAsync(scene, scene.Sessions[1]));
    }

    [Fact]
    public void PackedTownCapsVisiblePlayersAndKeepsLockTarget()
    {
        using var scene = PackedScene();
        var viewer = scene.Sessions[0];
        var farthest = scene.Sessions[scene.Sessions.Count - 1];

        Assert.Equal(CrowdLimits.VisiblePlayers, KnownPlayers(viewer));
        Assert.False(GameBroadcaster.Knows(viewer, farthest.Entity.Id));

        scene.Pin(viewer, farthest.Entity.Id);
        scene.Sync();
        Assert.True(GameBroadcaster.Knows(viewer, farthest.Entity.Id));
        Assert.Equal(CrowdLimits.VisiblePlayers, KnownPlayers(viewer));
    }

    private static async Task<CrowdScene> FarSceneAsync()
    {
        var scene = new CrowdScene();
        var mover = scene.AddPlayer(1, -12f, 0f);
        scene.AddPlayer(2, -32f, 0f);
        scene.Sync();
        await scene.DrainAllAsync();
        scene.Moves.Enqueue(Pulse(scene, mover, 1, false));
        await scene.DrainAllAsync();
        return scene;
    }

    internal static CrowdScene PackedScene()
    {
        var scene = new CrowdScene();
        scene.AddPlayer(1, -20f, 0f);
        for (var i = 0; i < 65; i++)
        {
            scene.AddPlayer(i + 2, -19.5f + (i * 0.1f), 0f);
        }

        scene.Sync();
        return scene;
    }

    private static MovePulse Pulse(CrowdScene scene, GameSession mover, int tick, bool stop)
    {
        return new MovePulse(mover.Entity, scene.Payloads.WriteMove(mover.Entity), tick, stop);
    }

    private static async Task<bool> HasMoveAsync(CrowdScene scene, GameSession session)
    {
        var frames = await scene.ReadPendingAsync(session);
        return frames.Exists(frame => frame.Opcode == Opcode.EntityMove);
    }

    internal static int KnownPlayers(GameSession session)
    {
        lock (session.Known)
        {
            return session.Known.Count;
        }
    }
}
