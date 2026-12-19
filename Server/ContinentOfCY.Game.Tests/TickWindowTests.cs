using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class TickWindowTests
{
    [Fact]
    public void HealthyTicksStayUnderBudget()
    {
        var window = new TickWindow();
        window.Add(8, 16, 80 * 1024 * 1024);
        window.Add(12, 16, 80 * 1024 * 1024);

        var report = window.Take();

        Assert.Equal(16, report.OnlinePlayers);
        Assert.Equal(2, report.Ticks);
        Assert.Equal(0, report.LateTicks);
        Assert.False(report.Lagging);
    }

    [Fact]
    public void SlowTickMarksTheWindowLagging()
    {
        var window = new TickWindow();
        window.Add(12, 64, 120 * 1024 * 1024);
        window.Add(120, 64, 120 * 1024 * 1024);

        var report = window.Take();

        Assert.Equal(1, report.LateTicks);
        Assert.True(report.Lagging);
    }

    [Fact]
    public void EmptyWindowIsLagging()
    {
        var report = new TickWindow().Take();
        Assert.True(report.Lagging);
        Assert.Equal(0, report.Ticks);
    }
}
