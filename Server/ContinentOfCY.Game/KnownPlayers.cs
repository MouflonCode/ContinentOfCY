namespace ContinentOfCY.Game;

public static class KnownPlayers
{
    public static int TownCount(GameSession session, AoiLookup lookup)
    {
        lock (session.Known)
        {
            return AoiCrowd.CountTownPlayers(lookup, session.Known);
        }
    }
}
