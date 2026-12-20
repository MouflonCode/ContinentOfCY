namespace ContinentOfCY.Shared.Combat
{
    public static class PvmHit
    {
        public const int UnderRateHitPercent = 5;

        public static bool Succeeds(int attackRate, int defenseRate, int attackRoll, int underRateRoll)
        {
            var rate = attackRate < 0 ? 0 : attackRate;
            var defense = defenseRate < 0 ? 0 : defenseRate;
            if (rate <= defense)
            {
                return HitsUnderRate(underRateRoll);
            }

            return attackRoll > defense;
        }

        public static int AttackRollMax(int attackRate)
        {
            return attackRate < 0 ? 0 : attackRate;
        }

        private static bool HitsUnderRate(int underRateRoll)
        {
            return underRateRoll >= 0 && underRateRoll < UnderRateHitPercent;
        }
    }
}
