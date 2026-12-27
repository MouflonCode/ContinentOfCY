using System.Collections.Generic;
using UnityEngine;

public static class ModularSkinMap
{
    private const float ClothSat = 0.12f;
    private const int AverageStep = 4;
    private static readonly Dictionary<int, Texture2D> Cache = new Dictionary<int, Texture2D>();

    public static Texture For(ModularAppearanceCatalogSO modular, byte gender, byte skin, Color tint)
    {
        var key = gender * 32 + skin;
        if (TryGet(key, out var cached))
        {
            return cached;
        }

        var baked = Bake(modular, gender, skin, tint);
        Cache[key] = baked;
        return baked;
    }

    public static Texture OutfitFor(ModularAppearanceCatalogSO modular, byte gender, byte skin, Color tint)
    {
        var map = modular.OutfitSkin(gender);
        if (map == null)
        {
            return null;
        }

        var key = 1024 + gender * 32 + skin;
        if (TryGet(key, out var cached))
        {
            return cached;
        }

        var baked = BakeMap(map, map, tint);
        Cache[key] = baked;
        return baked;
    }

    private static bool TryGet(int key, out Texture2D cached)
    {
        return Cache.TryGetValue(key, out cached) && cached != null;
    }

    private static Texture2D Bake(ModularAppearanceCatalogSO modular, byte gender, byte skin, Color tint)
    {
        return BakeMap(ClothMap(modular, gender), modular.SkinMap(gender, skin), tint);
    }

    private static Texture2D BakeMap(Texture clothMap, Texture skinMap, Color tint)
    {
        var cloth = ModularTextureRead.Pixels(clothMap, out var width, out var height);
        var body = ModularTextureRead.Pixels(skinMap, out _, out _);
        Paint(body, cloth, tint);
        return Upload(body, width, height);
    }

    private static Texture ClothMap(ModularAppearanceCatalogSO modular, byte gender)
    {
        return gender == 1 ? modular.FemaleLight : modular.MaleLight;
    }

    private static void Paint(Color[] body, Color[] cloth, Color tint)
    {
        var reference = SkinAverage(body, cloth);
        var count = Mathf.Min(body.Length, cloth.Length);
        for (var i = 0; i < count; i++)
        {
            body[i] = Painted(body[i], cloth[i], tint, reference);
        }
    }

    private static Color SkinAverage(Color[] body, Color[] cloth)
    {
        var sum = Color.clear;
        var count = 0;
        var length = Mathf.Min(body.Length, cloth.Length);
        for (var i = 0; i < length; i += AverageStep)
        {
            if (Cloth(body[i]) || Cloth(cloth[i]))
            {
                continue;
            }

            sum += body[i];
            count++;
        }

        return count > 0 ? sum / count : Color.white;
    }

    private static Color Painted(Color body, Color cloth, Color tint, Color reference)
    {
        if (Cloth(body) || Cloth(cloth))
        {
            return cloth;
        }

        return Recolor(body, tint, reference);
    }

    private static Color Recolor(Color body, Color tint, Color reference)
    {
        var source = body.linear;
        var basis = reference.linear;
        var target = tint.linear;
        var red = basis.r <= 0.0001f ? target.r : target.r * source.r / basis.r;
        var green = basis.g <= 0.0001f ? target.g : target.g * source.g / basis.g;
        var blue = basis.b <= 0.0001f ? target.b : target.b * source.b / basis.b;
        return new Color(Mathf.Clamp01(red), Mathf.Clamp01(green), Mathf.Clamp01(blue), 1f).gamma;
    }

    private static bool Cloth(Color color)
    {
        var max = Mathf.Max(color.r, Mathf.Max(color.g, color.b));
        var min = Mathf.Min(color.r, Mathf.Min(color.g, color.b));
        if (max <= 0.001f)
        {
            return true;
        }

        return (max - min) / max < ClothSat;
    }

    private static Texture2D Upload(Color[] pixels, int width, int height)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, true, false);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.SetPixels(pixels);
        texture.Apply(true, true);
        return texture;
    }
}
