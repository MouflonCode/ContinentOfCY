using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class AoiEventTests
{
    [Fact]
    public async Task IdleEntitiesSendNoSpawnOrDespawnChurn()
    {
        using var scene = NearbyPair();
        scene.Sync();
        await scene.DrainAllAsync();

        scene.Sync();
        var frames = await scene.ReadPendingAsync(scene.Sessions[0]);

        Assert.DoesNotContain(frames, IsVisibility);
        Assert.True(GameBroadcaster.Knows(scene.Sessions[0], scene.Sessions[1].Entity.Id));
    }

    [Fact]
    public void SameCellWalkStillEntersAtForty()
    {
        using var walk = OpenWalk(5f, 45.1f);
        walk.Match();
        walk.Expect(false);
        walk.Step(44.9f, true);
    }

    [Fact]
    public void CellBoundaryWalkSpawnsAndDespawns()
    {
        using var walk = OpenWalk(0f, 45f);
        walk.Match();
        walk.Expect(false);
        walk.Step(39f, true);
        walk.Step(50f, false);
    }

    [Fact]
    public void LeaveRadiusKeepsBodyUntilFortySix()
    {
        using var walk = OpenWalk(5f, 44f);
        walk.Match();
        walk.Expect(true);
        walk.Step(50.9f, true);
        walk.Step(51.1f, false);
    }

    [Fact]
    public void PackedTownStillCapsAndKeepsLockTarget()
    {
        using var scene = CrowdReplicationTests.PackedScene();
        var viewer = scene.Sessions[0];
        var farthest = scene.Sessions[scene.Sessions.Count - 1];

        AoiMatch.Sync(scene);
        Assert.Equal(CrowdLimits.VisiblePlayers, CrowdReplicationTests.KnownPlayers(viewer));
        Assert.False(GameBroadcaster.Knows(viewer, farthest.Entity.Id));

        scene.Pin(viewer, farthest.Entity.Id);
        AoiMatch.Sync(scene);
        Assert.True(GameBroadcaster.Knows(viewer, farthest.Entity.Id));
        Assert.Equal(CrowdLimits.VisiblePlayers, CrowdReplicationTests.KnownPlayers(viewer));
    }

    [Fact]
    public void MonsterUnspawnAndRespawnUpdatesVisibility()
    {
        using var scene = new CrowdScene(MonsterCatalog());
        var viewer = scene.AddPlayer(1, 0f, 0f);
        var dummy = scene.World.Find(SpawnLimits.FirstMonsterId)!;
        AssertMonster(scene, viewer, dummy, true);

        Hide(scene, dummy);
        AssertMonster(scene, viewer, dummy, false);

        Show(scene, dummy);
        AssertMonster(scene, viewer, dummy, true);
    }

    [Fact]
    public void HashReportsCellChangesAndIgnoresSameCellMoves()
    {
        using var walk = OpenWalk(0f, 1f);
        AssertPlaced(walk);
        AssertSameCell(walk);
        AssertCrossedCell(walk);
    }

    private static AoiWalk OpenWalk(float viewerX, float walkerX)
    {
        return AoiWalk.Open(viewerX, walkerX);
    }

    private static CrowdScene NearbyPair()
    {
        var scene = new CrowdScene();
        scene.AddPlayer(1, -12f, 0f);
        scene.AddPlayer(2, -11f, 0f);
        return scene;
    }

    private static void AssertMonster(CrowdScene scene, GameSession viewer, WorldEntity dummy, bool visible)
    {
        AoiMatch.Sync(scene);
        Assert.Equal(visible, GameBroadcaster.Knows(viewer, dummy.Id));
    }

    private static void Hide(CrowdScene scene, WorldEntity dummy)
    {
        dummy.Present = false;
        scene.World.Hide(dummy);
    }

    private static void Show(CrowdScene scene, WorldEntity dummy)
    {
        dummy.Present = true;
        scene.World.Show(dummy);
    }

    private static void AssertPlaced(AoiWalk walk)
    {
        var shifts = new List<HashShift>();
        var moved = new List<int>();
        walk.Scene.World.DrainAoi(shifts, moved);
        Assert.Contains(shifts, shift => IsKind(shift, walk.Walker.Entity.Id, HashShiftKind.Placed));
    }

    private static void AssertSameCell(AoiWalk walk)
    {
        walk.Place(2f);
        var shifts = new List<HashShift>();
        var moved = new List<int>();
        walk.Scene.World.DrainAoi(shifts, moved);
        Assert.Empty(shifts);
        Assert.Contains(walk.Walker.Entity.Id, moved);
    }

    private static void AssertCrossedCell(AoiWalk walk)
    {
        walk.Place(12f);
        var shifts = new List<HashShift>();
        var moved = new List<int>();
        walk.Scene.World.DrainAoi(shifts, moved);
        Assert.Contains(shifts, shift => IsKind(shift, walk.Walker.Entity.Id, HashShiftKind.Moved));
        Assert.Empty(moved);
    }

    private static bool IsKind(HashShift shift, int entityId, HashShiftKind kind)
    {
        return shift.Id == entityId && shift.Kind == kind;
    }

    private static bool IsVisibility(PacketFrame frame)
    {
        return frame.Opcode == Opcode.EntitySpawn || frame.Opcode == Opcode.EntityDespawn;
    }

    private static SpawnCatalog MonsterCatalog()
    {
        return new SpawnCatalog
        {
            Maps =
            {
                new MapSpawns
                {
                    Id = "test",
                    Spawns = { DummySpawn() }
                }
            }
        };
    }

    private static SpawnPoint DummySpawn()
    {
        return new SpawnPoint
        {
            Id = "camp",
            X = 0f,
            Z = 0f,
            Count = 1,
            Radius = 0f,
            RoamRadius = 0f,
            Enemy = new EnemyAttributes { Name = "Dummy", Level = 1, MaxHp = 80 }
        };
    }
}
