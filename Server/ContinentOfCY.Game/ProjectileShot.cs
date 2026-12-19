namespace ContinentOfCY.Game;

public sealed class ProjectileShot
{
    public int AttackerId { get; set; }
    public int TargetId { get; set; }
    public int SkillId { get; set; }
    public long ArriveMs { get; set; }
}
