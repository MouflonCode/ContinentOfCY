public sealed class CombatLock
{
    public int TargetId { get; private set; }
    public int SkillId { get; private set; }
    public bool Active { get; private set; }

    public void Begin(int targetId, int skillId)
    {
        TargetId = targetId;
        SkillId = skillId;
        Active = true;
    }

    public void Clear()
    {
        Active = false;
        TargetId = 0;
        SkillId = 0;
    }
}
