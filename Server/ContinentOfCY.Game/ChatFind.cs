namespace ContinentOfCY.Game;

public static class ChatFind
{
    public static GameSession? ByName(GameWorld world, string name)
    {
        var sessions = new List<GameSession>();
        world.CopySessions(sessions);
        foreach (var session in sessions)
        {
            if (session.Entity.Name == name)
            {
                return session;
            }
        }

        return null;
    }
}
