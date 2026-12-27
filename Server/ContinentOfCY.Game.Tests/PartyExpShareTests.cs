using ContinentOfCY.Shared.Progress;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class PartyExpShareTests
{
    [Fact]
    public void SoloKeepsTheFullKillValue()
    {
        Assert.Equal(100, PartyExpShare.BonusPercent(1));
        Assert.Equal(8, PartyExpShare.Total(8, 1));
        Assert.Equal(8, PartyExpShare.ForMember(8, 1, 1));
    }

    [Fact]
    public void TwoEqualMembersSplitTheClassicPartyBonus()
    {
        var pot = PartyExpShare.Total(10, 2);
        Assert.Equal(160, PartyExpShare.BonusPercent(2));
        Assert.Equal(16, pot);
        Assert.Equal(8, PartyExpShare.ForMember(pot, 10, 20));
    }

    [Fact]
    public void HigherLevelTakesALargerShare()
    {
        var pot = PartyExpShare.Total(30, 2);
        Assert.Equal(32, PartyExpShare.ForMember(pot, 20, 30));
        Assert.Equal(16, PartyExpShare.ForMember(pot, 10, 30));
    }
}
