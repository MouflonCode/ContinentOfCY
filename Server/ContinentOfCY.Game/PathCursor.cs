using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class PathCursor
{
    public List<Waypoint> Path { get; } = new();
    public int Index { get; set; }
    public bool HasPath => Index < Path.Count;

    public void ClearPath()
    {
        Path.Clear();
        Index = 0;
    }

    public void Replace(List<Waypoint> path)
    {
        ClearPath();
        Path.AddRange(path);
    }
}
