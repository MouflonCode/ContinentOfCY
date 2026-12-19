namespace ContinentOfCY.Game;

public static class AggroSteer
{
    public static void Toward(WorldEntity monster, float x, float z)
    {
        monster.DestX = x;
        monster.DestZ = z;
    }

    public static void Hold(WorldEntity monster)
    {
        monster.DestX = monster.X;
        monster.DestZ = monster.Z;
    }

    public static void Home(WorldEntity monster)
    {
        Toward(monster, monster.SpawnX, monster.SpawnZ);
    }
}
