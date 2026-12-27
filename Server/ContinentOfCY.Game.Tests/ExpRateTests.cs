using ContinentOfCY.Shared.Progress;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class ExpRateTests
{
    [Fact]
    public void RateTenTurnsEightIntoEighty()
    {
        Assert.Equal(80, ExpRate.Apply(8, 10));
    }

    [Fact]
    public void RateBelowOneStaysAtOneTimes()
    {
        Assert.Equal(8, ExpRate.Apply(8, 0));
        Assert.Equal(1, ExpRate.Clamp(-4));
    }
}
