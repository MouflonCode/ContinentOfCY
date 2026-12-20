using ContinentOfCY.Shared.Pathing;
using ContinentOfCY.Shared.World;

namespace ContinentOfCY.Game;

public static class PlayerDeath
{
    public static void Restore(WorldEntity player, WalkGrid grid)
    {
        var spawn = OpenSpawn(player, grid);
        player.Hp = player.MaxHp;
        player.X = spawn.X;
        player.Z = spawn.Z;
        player.DestX = spawn.X;
        player.DestZ = spawn.Z;
        player.Present = true;
        player.DiedAtMs = 0;
    }

    public static Waypoint SavePoint(WorldEntity player)
    {
        if (!PlayerDeathTicker.IsDead(player))
        {
            return new Waypoint(player.X, player.Z);
        }

        return SafeAreas.NearestRespawn();
    }

    private static Waypoint OpenSpawn(WorldEntity player, WalkGrid grid)
    {
        var spawn = SafeAreas.NearestRespawn();
        return GridOpen.NearestOrSame(grid, spawn);
    }
}
