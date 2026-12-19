namespace ContinentOfCY.Game;

public sealed class RoamState
{
    public List<Waypoint> Path { get; } = new();
    public int Index { get; set; }
    public long NextThinkMs { get; set; }

    public bool HasPath => Index < Path.Count;

    public void ClearPath()
    {
        Path.Clear();
        Index = 0;
    }
}
