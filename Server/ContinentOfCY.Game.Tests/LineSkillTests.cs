using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Pathing;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class LineSkillTests
{
    [Fact]
    public void LineSkillHitsDummyOnOpenGround()
    {
        var scene = new CombatWorld();
        var player = scene.AddPlayer(4f, 0f);
        scene.FaceDummy(player);
        scene.Lock(player, SkillId.DummyBeam);
        scene.Tick();
        Assert.Contains(scene.Hits, hit => hit.SkillId == SkillId.DummyBeam && hit.Damage == 15);
        Assert.Contains(scene.Shots, shot => shot.SkillId == SkillId.DummyBeam);
        Assert.Equal(65, scene.Dummy.Hp);
    }

    [Fact]
    public void LineSkillDoesNotHitThroughWall()
    {
        var scene = new CombatWorld();
        scene.PlaceDummy(4f, 4f);
        var player = scene.AddPlayer(0f, 0f);
        scene.FaceDummy(player);
        scene.Lock(player, SkillId.DummyBeam);
        scene.Tick();
        Assert.Empty(scene.Hits);
        Assert.Equal(80, scene.Dummy.Hp);
    }

    [Fact]
    public void LineSkillStopsOnWall()
    {
        var scene = new CombatWorld();
        scene.PlaceDummy(0.4f, 2.5f);
        var player = scene.AddPlayer(-2f, 2.5f);
        scene.FaceDummy(player);
        scene.Lock(player, SkillId.DummyBeam);
        scene.Tick();
        Assert.Contains(scene.Hits, hit => hit.SkillId == SkillId.DummyBeam);
        var grid = new WalkGrid();
        LineCast.Segment(
            grid,
            new Waypoint(player.X, player.Z),
            new Waypoint(scene.Dummy.X, scene.Dummy.Z),
            SkillCatalog.RangedRange,
            out _,
            out var end);
        Assert.True(end.X < 2.45f);
    }

    [Fact]
    public void LineCastShortensAtWall()
    {
        var grid = new WalkGrid();
        LineCast.Segment(grid, new Waypoint(0f, 0f), new Waypoint(4f, 4f), SkillCatalog.RangedRange, out _, out var end);
        Assert.True(end.X < 2.4f);
        Assert.True(end.Z < 2.4f);
        Assert.True(grid.Walkable(grid.ToCell(end.X, end.Z)));
    }

    [Fact]
    public void LineOverlapHitsBodyOnSegment()
    {
        var start = new CombatPoint(0f, 0f);
        var end = new CombatPoint(6f, 0f);
        Assert.True(LineOverlap.Hits(new CombatPoint(3f, 0.2f), start, end, 0.8f));
        Assert.False(LineOverlap.Hits(new CombatPoint(3f, 2f), start, end, 0.8f));
    }
}
