using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class TickWindowTests
{
    [Fact]
    public void HealthyTicksStayUnderBudget()
    {
        var window = new TickWindow();
        window.Add(Sample(8, 16), 80 * 1024 * 1024);
        window.Add(Sample(12, 16), 80 * 1024 * 1024);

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
        window.Add(Sample(12, 64), 120 * 1024 * 1024);
        window.Add(Sample(120, 64), 120 * 1024 * 1024);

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

    [Fact]
    public void BreakdownAveragesStayOnTheReport()
    {
        var window = new TickWindow();
        window.Add(new TickSample(10, 4, 2, 1, 32), 80 * 1024 * 1024);
        window.Add(new TickSample(20, 6, 4, 3, 32), 80 * 1024 * 1024);

        var report = window.Take();

        Assert.Equal(5, report.AoiMs);
        Assert.Equal(3, report.MoveMs);
        Assert.Equal(2, report.FlushMs);
    }

    private static TickSample Sample(double tickMs, int onlinePlayers)
    {
        return new TickSample(tickMs, 0, 0, 0, onlinePlayers);
    }
}
