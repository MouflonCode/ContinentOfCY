using System.Collections.Generic;
using UnityEngine;

public static class ModularEyeMap
{
    private static readonly Dictionary<int, Texture2D> Cache = new Dictionary<int, Texture2D>();

    public static Texture For(Renderer eyes, byte eyeColor, Color iris)
    {
        if (TryGet(eyeColor, out var cached))
        {
            return cached;
        }

        var source = Source(eyes);
        if (source == null)
        {
            return null;
        }

        var baked = Bake(source, iris);
        Cache[eyeColor] = baked;
        return baked;
    }

    private static bool TryGet(byte eyeColor, out Texture2D cached)
    {
        return Cache.TryGetValue(eyeColor, out cached) && cached != null;
    }

    private static Texture Source(Renderer eyes)
    {
        if (eyes == null || eyes.sharedMaterial == null)
        {
            return null;
        }

        return Map(eyes.sharedMaterial);
    }

    private static Texture Map(Material material)
    {
        if (material.HasProperty("_BaseMap"))
        {
            var mapped = material.GetTexture("_BaseMap");
            if (mapped != null)
            {
                return mapped;
            }
        }

        return material.mainTexture;
    }

    private static Texture2D Bake(Texture source, Color iris)
    {
        var map = ModularEyePixels.Read(source);
        ModularIrisPaint.Apply(map, iris);
        return Upload(map);
    }

    private static Texture2D Upload(ModularEyePixels map)
    {
        var texture = new Texture2D(map.Width, map.Height, TextureFormat.RGBA32, true, false);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.SetPixels(map.Data);
        texture.Apply(true, true);
        return texture;
    }
}
