using ContinentOfCY.Shared.Pathing;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class PathSmoothTests
{
    [Fact]
    public void OpenMapPathPullsToTheGoal()
    {
        var finder = new PathFinder(new WalkGrid());
        var path = new List<Waypoint>();
        var found = finder.TryFind(new PathQuery(new Waypoint(0f, 0f), new Waypoint(12f, 0f)), path);
        Assert.True(found);
        Assert.Single(path);
        Assert.Equal(12f, path[0].X);
        Assert.Equal(0f, path[0].Z);
    }

    [Fact]
    public void SameCellPathKeepsTheExactGoal()
    {
        var finder = new PathFinder(new WalkGrid());
        var path = new List<Waypoint>();
        var found = finder.TryFind(new PathQuery(new Waypoint(0.1f, 0.1f), new Waypoint(0.2f, 0.2f)), path);
        Assert.True(found);
        Assert.Single(path);
        Assert.Equal(0.2f, path[0].X);
        Assert.Equal(0.2f, path[0].Z);
    }

    [Fact]
    public void BlockedGoalSnapsToOpenCell()
    {
        var finder = new PathFinder(new WalkGrid());
        var path = new List<Waypoint>();
        var found = finder.TryFind(new PathQuery(new Waypoint(0f, 0f), new Waypoint(2f, 2.5f)), path);
        Assert.True(found);
        Assert.NotEmpty(path);
        var grid = new WalkGrid();
        Assert.True(grid.Walkable(grid.ToCell(path[path.Count - 1].X, path[path.Count - 1].Z)));
    }

    [Fact]
    public void PathAroundWallDoesNotStayStraight()
    {
        var finder = new PathFinder(new WalkGrid());
        var path = new List<Waypoint>();
        var found = finder.TryFind(new PathQuery(new Waypoint(0f, 0f), new Waypoint(4f, 4f)), path);
        Assert.True(found);
        Assert.True(path.Count > 1);
    }
}
