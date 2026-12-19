using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class RoamState
{
    public PathCursor Cursor { get; } = new();
    public long NextThinkMs { get; set; }
    public List<Waypoint> Path => Cursor.Path;
    public bool HasPath => Cursor.HasPath;

    public void ClearPath()
    {
        Cursor.ClearPath();
    }
}
