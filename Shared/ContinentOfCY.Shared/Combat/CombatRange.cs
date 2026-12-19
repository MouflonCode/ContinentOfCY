namespace ContinentOfCY.Shared.Combat
{
    public static class CombatRange
    {
        public static bool Within(CombatPoint from, CombatPoint to, float range)
        {
            return Distance(from, to) <= range;
        }

        public static float Distance(CombatPoint from, CombatPoint to)
        {
            var dx = from.X - to.X;
            var dz = from.Z - to.Z;
            return (float)System.Math.Sqrt((dx * dx) + (dz * dz));
        }

        public static int TravelMs(float distance, float speed)
        {
            var pace = speed < 0.1f ? SkillCatalog.DefaultProjectileSpeed : speed;
            var ms = (int)(distance / pace * 1000f);
            return ms < 50 ? 50 : ms;
        }
    }
}
