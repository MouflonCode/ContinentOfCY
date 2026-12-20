using System.Collections.Generic;
using UnityEngine;

public static class ModularIrisPaint
{
    public static void Apply(ModularEyePixels map, Color iris)
    {
        var disk = ModularIrisDisk.Measure(map);
        var hits = Hits(map, disk);
        Recolor(map, hits, iris, Shade(map, hits));
    }

    private static List<int> Hits(ModularEyePixels map, ModularIrisDisk disk)
    {
        var hits = new List<int>();
        for (var y = 0; y < map.Height; y++)
        {
            AddRow(map, disk, y, hits);
        }

        return hits;
    }

    private static void AddRow(ModularEyePixels map, ModularIrisDisk disk, int y, List<int> hits)
    {
        for (var x = 0; x < map.Width; x++)
        {
            if (disk.Keep(map, x, y))
            {
                continue;
            }

            hits.Add(map.Index(x, y));
        }
    }

    private static float Shade(ModularEyePixels map, List<int> hits)
    {
        if (hits.Count == 0)
        {
            return 1f;
        }

        var sum = 0f;
        for (var i = 0; i < hits.Count; i++)
        {
            sum += Luma(map.Data[hits[i]]);
        }

        return sum / hits.Count;
    }

    private static void Recolor(ModularEyePixels map, List<int> hits, Color iris, float shade)
    {
        for (var i = 0; i < hits.Count; i++)
        {
            var index = hits[i];
            map.Data[index] = Painted(map.Data[index], iris, shade);
        }
    }

    private static Color Painted(Color pixel, Color iris, float shade)
    {
        var scale = Luma(pixel) / Mathf.Max(shade, 0.001f);
        return new Color(Mathf.Clamp01(iris.r * scale), Mathf.Clamp01(iris.g * scale), Mathf.Clamp01(iris.b * scale), 1f);
    }

    private static float Luma(Color pixel)
    {
        return 0.2126f * pixel.r + 0.7152f * pixel.g + 0.0722f * pixel.b;
    }
}
