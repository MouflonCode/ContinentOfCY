using UnityEngine;

public static class AppearanceSwatch
{
    public static Color ColorAt(Color[] values, Color[] fallback, byte index)
    {
        var source = Colors(values, fallback);
        return source[Clamp(index, source.Length)];
    }

    public static string NameAt(string[] values, string[] fallback, byte index)
    {
        var source = Names(values, fallback);
        return source[Clamp(index, source.Length)];
    }

    public static Color[] Colors(Color[] values, Color[] fallback)
    {
        return values != null && values.Length == fallback.Length ? values : fallback;
    }

    public static string[] Names(string[] values, string[] fallback)
    {
        return values != null && values.Length == fallback.Length ? values : fallback;
    }

    public static byte MaxIndex(int count)
    {
        return (byte)(count <= 1 ? 0 : count - 1);
    }

    private static int Clamp(byte index, int length)
    {
        if (length <= 0)
        {
            return 0;
        }

        return index < length ? index : length - 1;
    }
}
