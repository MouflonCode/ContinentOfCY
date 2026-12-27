namespace ContinentOfCY.Shared.Progress
{
    public static class LevelCurve
    {
        public const int MaxLevel = 400;

        public static int Clamp(int level)
        {
            if (level < 1)
            {
                return 1;
            }

            return level > MaxLevel ? MaxLevel : level;
        }

        public static bool IsMax(int level)
        {
            return Clamp(level) >= MaxLevel;
        }

        public static long TotalToReach(int level)
        {
            var clamped = Clamp(level);
            return Needed(clamped);
        }

        public static long NeedToAdvance(int level)
        {
            if (IsMax(level))
            {
                return 0;
            }

            return TotalToReach(level + 1) - TotalToReach(level);
        }

        private static long Needed(int level)
        {
            if (level <= 1)
            {
                return 0;
            }

            var core = 10L * (level + 8) * (level - 1) * (level - 1);
            if (level < 256)
            {
                return core;
            }

            return core + (1000L * (level - 247) * (level - 256) * (level - 256));
        }
    }
}
