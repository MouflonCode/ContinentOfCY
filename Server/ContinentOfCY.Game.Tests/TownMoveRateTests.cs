using ContinentOfCY.Shared.Protocol;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class TownMoveRateTests
{
    [Fact]
    public async Task TownObserverInsideSixteenSkipsMidPeriodMove()
    {
        await AssertMidPeriodAsync(0f, 10f, false);
    }

    [Fact]
    public async Task FieldObserverInsideSixteenStillGetsEveryMove()
    {
        await AssertMidPeriodAsync(50f, 60f, true);
    }

    [Fact]
    public async Task TownSelfLockAndStopStillGoOut()
    {
        using var scene = await PairSceneAsync(0f, 10f);
        var mover = scene.Sessions[0];
        var observer = scene.Sessions[1];
        scene.Pin(observer, mover.Entity.Id);

        await AssertSentAsync(scene, Pulse(scene, mover, 2, false));
        await scene.DrainAllAsync();
        await AssertSentAsync(scene, Pulse(scene, mover, 3, true));
    }

    private static async Task AssertMidPeriodAsync(float moverX, float observerX, bool observerGetsMove)
    {
        using var scene = await PairSceneAsync(moverX, observerX);
        var mover = scene.Sessions[0];
        var observer = scene.Sessions[1];
        scene.Moves.Enqueue(Pulse(scene, mover, 2, false));
        Assert.Equal(observerGetsMove, await HasMoveAsync(scene, observer));
        Assert.True(await HasMoveAsync(scene, mover));
    }

    private static async Task AssertSentAsync(CrowdScene scene, MovePulse pulse)
    {
        scene.Moves.Enqueue(pulse);
        Assert.True(await HasMoveAsync(scene, scene.Sessions[1]));
        Assert.True(await HasMoveAsync(scene, scene.Sessions[0]));
    }

    private static async Task<CrowdScene> PairSceneAsync(float moverX, float observerX)
    {
        var scene = new CrowdScene();
        var mover = scene.AddPlayer(1, moverX, 0f);
        scene.AddPlayer(2, observerX, 0f);
        scene.Sync();
        await scene.DrainAllAsync();
        scene.Moves.Enqueue(Pulse(scene, mover, 1, false));
        await scene.DrainAllAsync();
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
}
