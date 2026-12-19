namespace ContinentOfCY.Game;

public sealed class PlayerMove
{
    public PathCursor Cursor { get; } = new();
    public float GoalX { get; set; }
    public float GoalZ { get; set; }
    public bool Dirty { get; set; }
    public bool Active { get; set; }
}
