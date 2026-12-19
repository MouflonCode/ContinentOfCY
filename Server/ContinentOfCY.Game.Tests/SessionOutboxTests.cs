using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Protocol;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class SessionOutboxTests
{
    [Fact]
    public async Task FlushWritesEveryAppendedFrame()
    {
        using var link = LoopbackLink.Open();
        var session = Session(link);
        var move = new EntityMove { EntityId = 7, X = 1f, Z = 2f, Yaw = 0.5f };
        var despawn = new EntityDespawn { EntityId = 9 };

        session.Outbox.Append(Opcode.EntityMove, move.ToPayload());
        session.Outbox.Append(Opcode.EntityDespawn, despawn.ToPayload());
        await SessionSend.FlushAsync(session, CancellationToken.None);

        var first = await ReadAsync(link);
        var second = await ReadAsync(link);
        Assert.Equal(Opcode.EntityMove, first.Opcode);
        Assert.Equal(7, EntityMove.FromPayload(first.Payload).EntityId);
        Assert.Equal(Opcode.EntityDespawn, second.Opcode);
        Assert.Equal(9, EntityDespawn.FromPayload(second.Payload).EntityId);
    }

    [Fact]
    public async Task WriterAppendMatchesPayloadBytes()
    {
        using var link = LoopbackLink.Open();
        var session = Session(link);
        var writer = new PacketWriter();
        new EntityMove { EntityId = 3, X = 4f, Z = 5f, Yaw = 1f }.Write(writer);

        session.Outbox.Append(Opcode.EntityMove, writer);
        await SessionSend.FlushAsync(session, CancellationToken.None);

        var frame = await ReadAsync(link);
        var move = EntityMove.FromPayload(frame.Payload);
        Assert.Equal(3, move.EntityId);
        Assert.Equal(4f, move.X);
        Assert.Equal(5f, move.Z);
    }

    [Fact]
    public void WriteFrameMatchesEncode()
    {
        var payload = new EntityDespawn { EntityId = 11 }.ToPayload();
        var encoded = PacketCodec.Encode(Opcode.EntityDespawn, payload);
        var dest = new byte[encoded.Length];

        var written = PacketFrames.Write(dest, 0, Opcode.EntityDespawn, payload);

        Assert.Equal(encoded.Length, written);
        Assert.Equal(encoded, dest);
    }

    private static GameSession Session(LoopbackLink link)
    {
        return new GameSession(link.Connection, new WorldEntity { Id = 1, Name = "Hero" }, 1);
    }

    private static async Task<PacketFrame> ReadAsync(LoopbackLink link)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        var frame = await link.Client.ReceiveAsync(timeout.Token);
        Assert.NotNull(frame);
        return frame.Value;
    }
}
