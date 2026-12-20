using ContinentOfCY.Shared.Appearance;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class AppearanceHairStyleTests
{
    [Fact]
    public void BunsStayFemaleOnly()
    {
        Assert.True(AppearanceHairStyles.Allowed(1, AppearanceHairStyles.Buns));
        Assert.False(AppearanceHairStyles.Allowed(0, AppearanceHairStyles.Buns));
        Assert.Equal(AppearanceHairStyles.Buns, AppearanceHairStyles.Clamp(1, AppearanceHairStyles.Buns));
        Assert.Equal(0, AppearanceHairStyles.Clamp(0, AppearanceHairStyles.Buns));
    }

    [Fact]
    public void BeardStaysMaleOnly()
    {
        Assert.True(AppearanceHairStyles.Allowed(0, AppearanceHairStyles.Beard));
        Assert.False(AppearanceHairStyles.Allowed(1, AppearanceHairStyles.Beard));
        Assert.Equal(AppearanceHairStyles.Beard, AppearanceHairStyles.Clamp(0, AppearanceHairStyles.Beard));
        Assert.Equal(0, AppearanceHairStyles.Clamp(1, AppearanceHairStyles.Beard));
    }

    [Fact]
    public void NextSkipsTheOtherGenderStyle()
    {
        Assert.Equal(AppearanceHairStyles.Beard, AppearanceHairStyles.Next(0, 2));
        Assert.Equal(0, AppearanceHairStyles.Next(1, AppearanceHairStyles.Buns));
        Assert.Equal(0, AppearanceHairStyles.Next(0, AppearanceHairStyles.Beard));
    }
}
