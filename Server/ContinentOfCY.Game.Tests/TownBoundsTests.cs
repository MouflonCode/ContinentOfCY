using ContinentOfCY.Shared.World;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class TownBoundsTests
{
    [Fact]
    public void OriginIsInsideTown()
    {
        Assert.True(TownBounds.Contains(0f, 0f));
        Assert.True(SafeZone.Contains(0f, 0f));
    }

    [Fact]
    public void FarFieldPointIsOutsideTown()
    {
        Assert.False(TownBounds.Contains(50f, 50f));
        Assert.False(SafeZone.Contains(-80f, 0f));
        Assert.False(TownBounds.Contains(0f, 90f));
    }

    [Fact]
    public void EdgePointsStayInsideAndJustOutsideStayOut()
    {
        Assert.True(TownBounds.Contains(TownBounds.Min, TownBounds.Max));
        Assert.True(SafeZone.Contains(TownBounds.Max, TownBounds.Min));
        Assert.False(TownBounds.Contains(TownBounds.Max + 0.01f, 0f));
        Assert.False(SafeZone.Contains(0f, TownBounds.Min - 0.01f));
        Assert.True(TownBounds.Inside(TownBounds.Min));
        Assert.False(TownBounds.Inside(TownBounds.Max + 0.01f));
    }

    [Fact]
    public void EntityQueryUsesWorldPosition()
    {
        var inside = new WorldEntity { X = 0f, Z = 0f };
        var outside = new WorldEntity { X = 60f, Z = -60f };
        Assert.True(SafeZone.Contains(inside));
        Assert.False(SafeZone.Contains(outside));
    }
}
