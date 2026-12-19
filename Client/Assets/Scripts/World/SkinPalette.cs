using UnityEngine;

public static class SkinPalette
{
    public const int DepthCount = 7;
    public const int UndertoneCount = 3;
    public const int Count = DepthCount * UndertoneCount;

    public static int Depth(byte skin)
    {
        return ClampSkin(skin) / UndertoneCount;
    }

    public static int Undertone(byte skin)
    {
        return ClampSkin(skin) % UndertoneCount;
    }

    public static byte Pack(int depth, int undertone)
    {
        var safeDepth = Clamp(depth, DepthCount);
        var safeTone = Clamp(undertone, UndertoneCount);
        return (byte)(safeDepth * UndertoneCount + safeTone);
    }

    public static string[] UndertoneNames(int depth)
    {
        var safeDepth = Clamp(depth, DepthCount);
        return AppearanceCatalogDefaults.UndertoneNames[safeDepth];
    }

    public static Color[] UndertoneSwatches(int depth)
    {
        var safeDepth = Clamp(depth, DepthCount);
        return AppearanceCatalogDefaults.UndertoneSwatches[safeDepth];
    }

    private static int ClampSkin(byte skin)
    {
        return skin < Count ? skin : Count - 1;
    }

    private static int Clamp(int value, int count)
    {
        if (value < 0)
        {
            return 0;
        }

        return value < count ? value : count - 1;
    }
}
