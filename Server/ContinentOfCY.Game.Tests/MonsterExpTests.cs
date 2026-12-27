using ContinentOfCY.Shared.Progress;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class MonsterExpTests
{
    [Fact]
    public void LevelOneDummyGivesEightExperience()
    {
        Assert.Equal(8, MonsterExp.Base(1));
        Assert.Equal(8, MonsterExp.ForCharacter(1, 1));
    }

    [Fact]
    public void HigherPlayerTakesTheClassicLevelPenalty()
    {
        Assert.Equal(4, MonsterExp.ForCharacter(1, 20));
    }

    [Fact]
    public void NearbyLevelGapKeepsFullKillValue()
    {
        Assert.Equal(8, MonsterExp.ForCharacter(1, 11));
    }

    [Fact]
    public void LevelTwoNeedsOneHundredExperience()
    {
        Assert.Equal(100, LevelCurve.NeedToAdvance(1));
        Assert.Equal(400, LevelCurve.MaxLevel);
    }
}
