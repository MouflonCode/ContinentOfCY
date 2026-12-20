namespace ContinentOfCY.Game;

public static class KnownPlayers
{
    public static int TownCount(GameSession session, GameWorld world)
    {
        lock (session.Known)
        {
            return AoiCrowd.CountTownPlayers(world, session.Known);
        }
    }
}
