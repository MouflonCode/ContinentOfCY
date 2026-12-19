namespace ContinentOfCY.Shared.Pathing
{
    public static class MapLimits
    {
        public const float Bound = 100f;

        public static float Clamp(float value)
        {
            if (value < -Bound)
            {
                return -Bound;
            }

            if (value > Bound)
            {
                return Bound;
            }

            return value;
        }
    }
}
