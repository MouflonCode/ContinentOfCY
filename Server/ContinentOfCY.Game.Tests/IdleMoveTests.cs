using ContinentOfCY.Shared.Protocol;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class IdleMoveTests
{
    [Fact]
    public async Task IdleEntitiesSendNoMove()
    {
        using var scene = new CrowdScene();
        var viewer = scene.AddPlayer(1, -12f, 0f);
        scene.AddPlayer(2, -11f, 0f);
        var loop = new CrowdLoop(scene);
        using var cts = new CancellationTokenSource();
        var run = loop.Loop.RunAsync(cts.Token);

        await Task.Delay(180);
        var frames = await scene.ReadPendingAsync(viewer);
        cts.Cancel();
        await IgnoreCancelAsync(run);
        Assert.DoesNotContain(frames, frame => frame.Opcode == Opcode.EntityMove);
        Assert.Contains(frames, frame => frame.Opcode == Opcode.EntitySpawn);
    }

    private static async Task IgnoreCancelAsync(Task run)
    {
        try
        {
            await run;
        }
        catch (OperationCanceledException)
        {
        }
    }
}
