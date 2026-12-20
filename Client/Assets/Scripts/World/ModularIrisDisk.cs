using UnityEngine;

public struct ModularIrisDisk
{
    private const float IrisPad = 0.85f;
    private const float PupilMax = 0.20f;
    private const float PupilSpan = 0.55f;
    private const float HighlightSat = 0.18f;
    private const float HighlightMin = 0.59f;

    public Vector2 Center;
    public float Radius;

    public static ModularIrisDisk Measure(ModularEyePixels map)
    {
        var tally = ModularIrisTally.From(map);
        return tally.Disk(map);
    }

    public bool Keep(ModularEyePixels map, int x, int y)
    {
        var pixel = map.Get(x, y);
        if (Outside(x, y) || Highlight(pixel))
        {
            return true;
        }

        return Pupil(pixel, Distance(x, y));
    }

    public bool Outside(int x, int y)
    {
        return Distance(x, y) > Radius + IrisPad;
    }

    private float Distance(int x, int y)
    {
        return Vector2.Distance(Center, new Vector2(x, y));
    }

    private bool Pupil(Color pixel, float dist)
    {
        return Max(pixel) < PupilMax && dist < Radius * PupilSpan;
    }

    private static bool Highlight(Color pixel)
    {
        var max = Max(pixel);
        return Sat(pixel, max) < HighlightSat && max > HighlightMin;
    }

    private static float Max(Color pixel)
    {
        return Mathf.Max(pixel.r, Mathf.Max(pixel.g, pixel.b));
    }

    private static float Sat(Color pixel, float max)
    {
        if (max <= 0.001f)
        {
            return 0f;
        }

        var min = Mathf.Min(pixel.r, Mathf.Min(pixel.g, pixel.b));
        return (max - min) / max;
    }
}
