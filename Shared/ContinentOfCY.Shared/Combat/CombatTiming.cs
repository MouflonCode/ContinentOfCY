namespace ContinentOfCY.Shared.Combat
{
    public static class CombatTiming
    {
        public const int DefaultAttackCooldownMs = 800;
        public const int DefaultMinAttackCooldownMs = 250;

        public static int EffectiveCooldownMs(int skillCooldownMs, int minCooldownMs, int attackSpeedBonusMs)
        {
            var floor = minCooldownMs < 1 ? 1 : minCooldownMs;
            var reduced = skillCooldownMs - attackSpeedBonusMs;
            return reduced < floor ? floor : reduced;
        }

        public static bool IsReady(long nowMs, long nextReadyMs)
        {
            return nowMs >= nextReadyMs;
        }
    }
}
