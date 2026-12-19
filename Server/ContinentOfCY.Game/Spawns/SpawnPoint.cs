namespace ContinentOfCY.Game;

public sealed class SpawnPoint
{
    public string Id { get; set; } = string.Empty;
    public float X { get; set; }
    public float Z { get; set; }
    public int Count { get; set; }
    public float Radius { get; set; }
    public float RoamRadius { get; set; }
    public EnemyAttributes Enemy { get; set; } = new();
}
