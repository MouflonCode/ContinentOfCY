using UnityEngine;

public struct ModularEyePixels
{
    public Color[] Data;
    public int Width;
    public int Height;

    public static ModularEyePixels Read(Texture source)
    {
        var map = new ModularEyePixels();
        map.Data = ModularTextureRead.Pixels(source, out map.Width, out map.Height);
        return map;
    }

    public Color Get(int x, int y)
    {
        return Data[Index(x, y)];
    }

    public void Set(int x, int y, Color color)
    {
        Data[Index(x, y)] = color;
    }

    public int Index(int x, int y)
    {
        return y * Width + x;
    }
}
