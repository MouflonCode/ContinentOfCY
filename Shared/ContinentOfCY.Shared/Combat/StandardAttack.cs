namespace ContinentOfCY.Shared.Combat
{
    public static class StandardAttack
    {
        public static int SkillFor(byte stance)
        {
            return stance == WeaponStance.Bow ? SkillId.StandardRanged : SkillId.BasicAttack;
        }

        public static int Resolve(int requestedSkillId, byte stance)
        {
            return SkillCatalog.IsStandard(requestedSkillId) ? SkillFor(stance) : requestedSkillId;
        }
    }
}
