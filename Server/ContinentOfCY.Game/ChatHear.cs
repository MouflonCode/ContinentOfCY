namespace ContinentOfCY.Game;

public static class ChatHear
{
    public static float Radius(WorldEntity speaker)
    {
        return Interest.LeaveOf(speaker);
    }

    public static bool CanHear(WorldEntity speaker, WorldEntity listener)
    {
        return Interest.Within(speaker, listener, Radius(speaker));
    }
}
