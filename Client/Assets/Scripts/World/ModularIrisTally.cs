using UnityEngine;

public struct ModularIrisTally
{
    private const float BrownSat = 0.35f;
    private const float BrownBlue = 0.32f;
    private const float BrownGap = 0.06f;
    private const float BrownMin = 0.12f;
    private const float BrownMax = 0.78f;

    public int Count;
    public Vector2 Sum;

    public static ModularIrisTally From(ModularEyePixels map)
    {
        var tally = new ModularIrisTally();
        for (var y = 0; y < map.Height; y++)
        {
            tally.AddRow(map, y);
        }

        return tally;
    }

    public ModularIrisDisk Disk(ModularEyePixels map)
    {
        var disk = new ModularIrisDisk();
        disk.Center = Center(map);
        disk.Radius = Count == 0 ? 0f : Span(map, disk.Center);
        return disk;
    }

    public static bool IrisBrown(Color pixel)
    {
        var max = Mathf.Max(pixel.r, Mathf.Max(pixel.g, pixel.b));
        var min = Mathf.Min(pixel.r, Mathf.Min(pixel.g, pixel.b));
        var sat = max <= 0.001f ? 0f : (max - min) / max;
        return Warm(pixel) && sat > BrownSat && max > BrownMin && max < BrownMax;
    }

    private void AddRow(ModularEyePixels map, int y)
    {
        for (var x = 0; x < map.Width; x++)
        {
            Add(map.Get(x, y), x, y);
        }
    }

    private void Add(Color pixel, int x, int y)
    {
        if (!IrisBrown(pixel))
        {
            return;
        }

        Count++;
        Sum += new Vector2(x, y);
    }

    private Vector2 Center(ModularEyePixels map)
    {
        if (Count == 0)
        {
            return new Vector2(map.Width * 0.5f, map.Height * 0.5f);
        }

        return Sum / Count;
    }

    private float Span(ModularEyePixels map, Vector2 center)
    {
        var radius = 0f;
        for (var y = 0; y < map.Height; y++)
        {
            radius = Mathf.Max(radius, SpanRow(map, y, center));
        }

        return radius;
    }

    private static float SpanRow(ModularEyePixels map, int y, Vector2 center)
    {
        var radius = 0f;
        for (var x = 0; x < map.Width; x++)
        {
            radius = Mathf.Max(radius, SpanAt(map, x, y, center));
        }

        return radius;
    }

    private static float SpanAt(ModularEyePixels map, int x, int y, Vector2 center)
    {
        if (!IrisBrown(map.Get(x, y)))
        {
            return 0f;
        }

        return Vector2.Distance(center, new Vector2(x, y));
    }

    private static bool Warm(Color pixel)
    {
        return pixel.r > pixel.g && pixel.g > pixel.b && pixel.b < BrownBlue && pixel.g - pixel.b > BrownGap;
    }
}
