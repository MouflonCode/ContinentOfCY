using ContinentOfCY.Shared.World;

namespace ContinentOfCY.Game.Tests;

internal static class TownCapCrowd
{
    public const float TownViewerX = 20f;
    public const float FieldViewerX = 32f;
    public const float FieldX = 28f;
    public const float FarFieldX = 50f;

    public static CrowdScene PackedEastTown()
    {
        var scene = new CrowdScene();
        scene.AddPlayer(1, TownViewerX, 0f);
        AddTownPack(scene, 2, 66);
        scene.Sync();
        return scene;
    }

    public static CrowdScene FieldPack(int count)
    {
        var scene = new CrowdScene();
        for (var i = 0; i < count; i++)
        {
            scene.AddPlayer(i + 1, FarFieldX + (i * 0.05f), 0f);
        }

        scene.Sync();
        return scene;
    }

    public static CrowdScene GateCrowd()
    {
        var scene = new CrowdScene();
        scene.AddPlayer(1, FieldViewerX, 0f);
        AddTownPack(scene, 2, 66);
        scene.AddPlayer(80, 31f, 1f);
        scene.AddPlayer(81, 33f, 1f);
        scene.Sync();
        return scene;
    }

    public static void Walk(CrowdScene scene, GameSession walker, float x)
    {
        walker.Entity.X = x;
        walker.Entity.Z = 0f;
        walker.Entity.DestX = x;
        walker.Entity.DestZ = 0f;
        scene.World.MoveHash(walker.Entity);
        scene.Sync();
    }

    public static int KnownTown(CrowdScene scene, GameSession viewer)
    {
        return CountKnown(scene, viewer, true);
    }

    public static int KnownField(CrowdScene scene, GameSession viewer)
    {
        return CountKnown(scene, viewer, false);
    }

    public static GameSession KnownTownOther(CrowdScene scene, GameSession viewer)
    {
        return FindTownOther(scene, viewer, true, "Viewer knew no town player.");
    }

    public static GameSession HiddenTownOther(CrowdScene scene, GameSession viewer)
    {
        return FindTownOther(scene, viewer, false, "Packed town hid no town player.");
    }

    private static void AddTownPack(CrowdScene scene, int firstId, int count)
    {
        for (var i = 0; i < count; i++)
        {
            scene.AddPlayer(firstId + i, 21f + ((i % 8) * 0.3f), (i / 8) * 0.3f - 1.2f);
        }
    }

    private static int CountKnown(CrowdScene scene, GameSession viewer, bool town)
    {
        var count = 0;
        foreach (var session in scene.Sessions)
        {
            count += KnownBit(viewer, session, town);
        }

        return count;
    }

    private static int KnownBit(GameSession viewer, GameSession other, bool town)
    {
        return IsKnownSide(viewer, other, town) ? 1 : 0;
    }

    private static bool IsKnownSide(GameSession viewer, GameSession other, bool town)
    {
        return other != viewer
            && GameBroadcaster.Knows(viewer, other.Entity.Id)
            && TownBounds.Contains(other.Entity.X, other.Entity.Z) == town;
    }

    private static GameSession FindTownOther(
        CrowdScene scene,
        GameSession viewer,
        bool known,
        string missing)
    {
        foreach (var session in scene.Sessions)
        {
            if (IsTownOther(viewer, session, known))
            {
                return session;
            }
        }

        throw new InvalidOperationException(missing);
    }

    private static bool IsTownOther(GameSession viewer, GameSession session, bool known)
    {
        return session != viewer
            && SafeZone.Contains(session.Entity)
            && GameBroadcaster.Knows(viewer, session.Entity.Id) == known;
    }
}
