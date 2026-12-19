namespace ContinentOfCY.Game;

public sealed class CombatLock
{
    public int TargetId { get; set; }
    public int SkillId { get; set; }
    public bool Active { get; set; }
}
