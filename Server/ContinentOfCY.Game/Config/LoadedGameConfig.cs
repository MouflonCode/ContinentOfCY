namespace ContinentOfCY.Game;

public sealed class LoadedGameConfig
{
    public LoadedGameConfig(GameConfig values, SpawnCatalog spawns)
    {
        Values = values;
        Spawns = spawns;
    }

    public GameConfig Values { get; }
    public SpawnCatalog Spawns { get; }
}
