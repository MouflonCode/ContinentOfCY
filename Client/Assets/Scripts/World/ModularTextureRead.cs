using UnityEngine;

public static class ModularTextureRead
{
    public static Color[] Pixels(Texture source, out int width, out int height)
    {
        width = source.width;
        height = source.height;
        var rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(source, rt);
        var copy = Copy(rt, width, height);
        var pixels = copy.GetPixels();
        RenderTexture.ReleaseTemporary(rt);
        Kill(copy);
        return pixels;
    }

    private static void Kill(Texture2D copy)
    {
        if (Application.isPlaying)
        {
            Object.Destroy(copy);
            return;
        }

        Object.DestroyImmediate(copy);
    }

    private static Texture2D Copy(RenderTexture rt, int width, int height)
    {
        var previous = RenderTexture.active;
        RenderTexture.active = rt;
        var copy = new Texture2D(width, height, TextureFormat.RGBA32, false, false);
        copy.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        copy.Apply();
        RenderTexture.active = previous;
        return copy;
    }
}
