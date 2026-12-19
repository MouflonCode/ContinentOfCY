namespace ContinentOfCY.Game;

public sealed class SpawnCatalog
{
    public List<MapSpawns> Maps { get; set; } = new();

    public MapSpawns? FindMap(string mapId)
    {
        foreach (var map in Maps)
        {
            if (map.Id == mapId)
            {
                return map;
            }
        }

        return null;
    }
}
