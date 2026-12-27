namespace ContinentOfCY.Game;

public sealed class LiveSpawnWorld
{
    public LiveSpawnWorld(GameWorld world, AggroService aggro, RoamService roam)
    {
        World = world;
        Aggro = aggro;
        Roam = roam;
    }

    public GameWorld World { get; }
    public AggroService Aggro { get; }
    public RoamService Roam { get; }
}
