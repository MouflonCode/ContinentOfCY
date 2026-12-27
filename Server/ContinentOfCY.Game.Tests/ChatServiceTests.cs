using ContinentOfCY.Shared.Chat;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Protocol;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class ChatServiceTests
{
    [Fact]
    public async Task Say_ReachesNearbyPlayersOnly()
    {
        using var speakerLink = LoopbackLink.Open();
        using var nearLink = LoopbackLink.Open();
        using var farLink = LoopbackLink.Open();
        var scene = ChatScene.Crowd(speakerLink, nearLink, farLink);

        await scene.Chat.HandleAsync(scene.Speaker, new ChatSend { Text = "hello" }, CancellationToken.None);

        var heard = await ReadChat(nearLink);
        Assert.Equal(ChatChannel.Say, heard.Channel);
        Assert.Equal("hello", heard.Text);
        await AssertSilent(farLink);
    }

    [Fact]
    public async Task Post_ReachesEverySessionOnTheGameServer()
    {
        using var speakerLink = LoopbackLink.Open();
        using var nearLink = LoopbackLink.Open();
        using var farLink = LoopbackLink.Open();
        var scene = ChatScene.Crowd(speakerLink, nearLink, farLink);

        await scene.Chat.HandleAsync(scene.Speaker, new ChatSend { Text = "/post rally" }, CancellationToken.None);

        Assert.Equal(ChatChannel.Post, (await ReadChat(nearLink)).Channel);
        var far = await ReadChat(farLink);
        Assert.Equal(ChatChannel.Post, far.Channel);
        Assert.Equal("rally", far.Text);
    }

    [Fact]
    public async Task Whisper_ReachesTheNamedCharacter()
    {
        using var speakerLink = LoopbackLink.Open();
        using var nearLink = LoopbackLink.Open();
        using var farLink = LoopbackLink.Open();
        var scene = ChatScene.Crowd(speakerLink, nearLink, farLink);

        await scene.Chat.HandleAsync(
            scene.Speaker,
            new ChatSend { Text = "/w FieldHero meet me" },
            CancellationToken.None);

        var speakerHeard = await ReadChat(speakerLink);
        var targetHeard = await ReadChat(farLink);
        Assert.Equal(ChatChannel.Whisper, speakerHeard.Channel);
        Assert.Equal("FieldHero", targetHeard.Target);
        Assert.Equal("meet me", targetHeard.Text);
        await AssertSilent(nearLink);
    }

    [Fact]
    public async Task PartyPrefix_RepliesThatTheChannelIsLater()
    {
        using var link = LoopbackLink.Open();
        var scene = ChatScene.Solo(link);

        await scene.Chat.HandleAsync(scene.Speaker, new ChatSend { Text = "~ready" }, CancellationToken.None);

        var reply = await ReadChat(link);
        Assert.Equal(ChatChannel.System, reply.Channel);
        Assert.Equal("Party chat will arrive with parties.", reply.Text);
    }

    private static async Task<ChatBroadcast> ReadChat(LoopbackLink link)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        var frame = await link.Client.ReceiveAsync(timeout.Token);
        Assert.NotNull(frame);
        Assert.Equal(Opcode.ChatBroadcast, frame.Value.Opcode);
        return ChatBroadcast.FromPayload(frame.Value.Payload);
    }

    private static async Task AssertSilent(LoopbackLink link)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => link.Client.ReceiveAsync(timeout.Token));
    }
}
