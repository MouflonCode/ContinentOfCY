using Xunit;

namespace ContinentOfCY.Game.Tests;

internal static class AoiMatch
{
    public static void Sync(CrowdScene scene)
    {
        var before = AoiPoll.Snapshot(scene);
        scene.Sync();
        AssertSame(scene, before);
    }

    private static void AssertSame(CrowdScene scene, Dictionary<int, HashSet<int>> before)
    {
        foreach (var session in scene.Sessions)
        {
            Assert.Equal(Expected(scene, session, before), AoiPoll.CopyKnown(session));
        }
    }

    private static HashSet<int> Expected(
        CrowdScene scene,
        GameSession session,
        Dictionary<int, HashSet<int>> before)
    {
        return AoiPoll.Next(scene, session, before[session.Entity.Id]);
    }
}
