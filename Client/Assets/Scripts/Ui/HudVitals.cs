public static class HudVitals
{
    public const int DefaultMana = 50;
    public const int DefaultMaxMana = 50;
    public const int BagColumns = 8;
    public const int BagRows = 6;

    public static int Clamp(int value, int max)
    {
        if (value < 0)
        {
            return 0;
        }

        return value > max ? max : value;
    }

    public static int SafeMax(int max)
    {
        return max < 1 ? 1 : max;
    }

    public static float Ratio(int value, int max)
    {
        return Clamp(value, SafeMax(max)) / (float)SafeMax(max);
    }
}
