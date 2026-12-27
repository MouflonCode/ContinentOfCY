namespace ContinentOfCY.Shared.Progress
{
    public static class ExpRate
    {
        public const int Default = 1;

        public static int Clamp(int rate)
        {
            return rate < Default ? Default : rate;
        }

        public static int Apply(int amount, int rate)
        {
            if (amount < 1)
            {
                return 0;
            }

            var scaled = (long)amount * Clamp(rate);
            return scaled > int.MaxValue ? int.MaxValue : (int)scaled;
        }
    }
}
