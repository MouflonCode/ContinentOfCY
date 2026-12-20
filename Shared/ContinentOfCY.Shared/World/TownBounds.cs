namespace ContinentOfCY.Shared.World
{
    public static class TownBounds
    {
        public const float Min = -24f;
        public const float Max = 24f;

        public static bool Contains(float x, float z)
        {
            return Inside(x) && Inside(z);
        }

        public static bool Inside(float value)
        {
            return value >= Min && value <= Max;
        }

        public static float Size => Max - Min;
    }
}
