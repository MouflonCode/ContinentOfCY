namespace ContinentOfCY.Shared.Progress
{
    public static class PartyExpShare
    {
        public const float Radius = 10f;
        public const int MaxMembers = 5;

        public static int BonusPercent(int memberCount)
        {
            var count = ClampCount(memberCount);
            if (count <= 1)
            {
                return 100;
            }

            return 160 + ((count - 2) * 20);
        }

        public static int Total(int baseExp, int memberCount)
        {
            var safe = baseExp < 1 ? 1 : baseExp;
            return (safe * BonusPercent(memberCount)) / 100;
        }

        public static int ForMember(int totalExp, int memberLevel, int totalLevel)
        {
            if (totalExp < 1 || totalLevel < 1)
            {
                return 0;
            }

            var share = (totalExp * LevelCurve.Clamp(memberLevel)) / totalLevel;
            return share < 1 ? 1 : share;
        }

        private static int ClampCount(int memberCount)
        {
            if (memberCount < 1)
            {
                return 1;
            }

            return memberCount > MaxMembers ? MaxMembers : memberCount;
        }
    }
}
