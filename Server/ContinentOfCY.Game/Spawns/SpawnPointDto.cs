namespace ContinentOfCY.Game;

internal sealed class SpawnPointDto
{
    public string? Id { get; set; }
    public float X { get; set; }
    public float Z { get; set; }
    public int Count { get; set; }
    public float Radius { get; set; }
    public float RoamRadius { get; set; }
    public EnemyAttributesDto? Enemy { get; set; }
}
