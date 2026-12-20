using ContinentOfCY.Shared.Combat;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class PvmHitTests
{
    [Fact]
    public void LowerAttackRateHitsFivePercent()
    {
        Assert.True(PvmHit.Succeeds(4, 10, 0, 0));
        Assert.True(PvmHit.Succeeds(4, 10, 0, 4));
        Assert.False(PvmHit.Succeeds(4, 10, 0, 5));
        Assert.False(PvmHit.Succeeds(4, 10, 9, 99));
    }

    [Fact]
    public void HigherAttackRateMissesOnLowRoll()
    {
        Assert.False(PvmHit.Succeeds(20, 8, 0, 50));
        Assert.False(PvmHit.Succeeds(20, 8, 8, 50));
        Assert.True(PvmHit.Succeeds(20, 8, 9, 50));
        Assert.True(PvmHit.Succeeds(20, 8, 20, 50));
    }

    [Fact]
    public void EqualRatesUseFivePercent()
    {
        Assert.True(PvmHit.Succeeds(8, 8, 8, 0));
        Assert.False(PvmHit.Succeeds(8, 8, 8, 5));
    }
}
