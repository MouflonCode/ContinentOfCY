namespace ContinentOfCY.Game;

internal readonly record struct SpawnLabel(string MapId, string SpawnId)
{
    public SpawnConfigException Fail(string detail)
    {
        return new SpawnConfigException($"Spawn '{SpawnId}' on map '{MapId}' {detail}");
    }
}
