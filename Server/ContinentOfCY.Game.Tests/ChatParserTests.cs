using ContinentOfCY.Shared.Chat;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class ChatParserTests
{
    [Fact]
    public void Parse_PlainTextIsNearbySay()
    {
        var draft = ChatParser.Parse("  hello town  ");

        Assert.True(draft.Ok);
        Assert.Equal(ChatChannel.Say, draft.Channel);
        Assert.Equal("hello town", draft.Text);
    }

    [Fact]
    public void Parse_WhisperReadsNameAndMessage()
    {
        var draft = ChatParser.Parse("/w Mira meet at the gate");

        Assert.True(draft.Ok);
        Assert.Equal(ChatChannel.Whisper, draft.Channel);
        Assert.Equal("Mira", draft.Target);
        Assert.Equal("meet at the gate", draft.Text);
    }

    [Fact]
    public void Parse_PostReadsTheBroadcastText()
    {
        var draft = ChatParser.Parse("/post selling staff");

        Assert.True(draft.Ok);
        Assert.Equal(ChatChannel.Post, draft.Channel);
        Assert.Equal("selling staff", draft.Text);
    }

    [Fact]
    public void Parse_PartyAndGuildStayReserved()
    {
        Assert.Equal(ChatChannel.Party, ChatParser.Parse("~ready").Channel);
        Assert.Equal(ChatChannel.Guild, ChatParser.Parse("@hold").Channel);
        Assert.Equal(ChatChannel.Alliance, ChatParser.Parse("@@siege").Channel);
    }

    [Fact]
    public void Parse_UnknownSlashIsAnError()
    {
        var draft = ChatParser.Parse("/dance");

        Assert.False(draft.Ok);
        Assert.Equal("Unknown command.", draft.Error);
    }
}
