namespace ContinentOfCY.Shared.Combat
{
    public static class CharacterSkills
    {
        public static readonly int[] Bar =
        {
            SkillId.DummySlash,
            SkillId.DummyShot,
            SkillId.DummyBolt,
            SkillId.DummyBeam
        };

        public static int DefaultSelected()
        {
            return SkillId.DummySlash;
        }
    }
}
