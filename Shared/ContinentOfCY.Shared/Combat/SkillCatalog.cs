namespace ContinentOfCY.Shared.Combat
{
    public static class SkillCatalog
    {
        public static bool IsKnown(int skillId)
        {
            return skillId == SkillId.BasicAttack;
        }

        public static bool RepeatWhileHeld(int skillId)
        {
            return skillId == SkillId.BasicAttack;
        }
    }
}
