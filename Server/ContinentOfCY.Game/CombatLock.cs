namespace ContinentOfCY.Game;

public sealed class CombatLock
{
    public PathCursor Chase { get; } = new();
    public int TargetId { get; set; }
    public int SkillId { get; set; }
    public bool Active { get; set; }
}
