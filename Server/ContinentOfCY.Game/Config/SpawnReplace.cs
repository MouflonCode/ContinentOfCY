using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class SpawnReplace
{
    public static void Apply(GameWorld world, AggroService aggro, RoamService roam, SpawnCatalog catalog)
    {
        DropLive(world, aggro, roam);
        world.AddLiveEnemies(catalog);
        world.RecountMaxAggro();
    }

    private static void DropLive(GameWorld world, AggroService aggro, RoamService roam)
    {
        var ids = new List<int>();
        world.CopyMonsterIds(ids);
        foreach (var id in ids)
        {
            DropOne(world, aggro, roam, id);
        }
    }

    private static void DropOne(GameWorld world, AggroService aggro, RoamService roam, int id)
    {
        var monster = world.Find(id);
        if (monster == null || monster.Kind != EntityKind.Monster)
        {
            return;
        }

        aggro.Halt(monster);
        roam.Halt(monster);
        world.DropMonster(id);
    }
}
