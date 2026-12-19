namespace ContinentOfCY.Game;

public sealed class MapSpawns
{
    public string Id { get; set; } = string.Empty;
    public List<SpawnPoint> Spawns { get; set; } = new();

    public int LiveCount()
    {
        var total = 0;
        foreach (var spawn in Spawns)
        {
            total += spawn.Count;
        }

        return total;
    }
}
