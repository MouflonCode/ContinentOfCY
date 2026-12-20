using UnityEngine;

public static class ModularLookTint
{
    private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static MaterialPropertyBlock _block;

    public static void Skin(Renderer renderer, Texture map)
    {
        Apply(renderer, map, Color.white);
    }

    public static void Eyes(Renderer renderer, Texture map)
    {
        Apply(renderer, map, Color.white);
    }

    public static void Hair(Renderer renderer, Color hair)
    {
        Apply(renderer, null, hair);
    }

    private static void Apply(Renderer renderer, Texture map, Color color)
    {
        if (renderer == null)
        {
            return;
        }

        EnsureBlock();
        renderer.GetPropertyBlock(_block);
        if (map != null)
        {
            _block.SetTexture(BaseMapId, map);
            _block.SetTexture(MainTexId, map);
        }

        _block.SetColor(BaseColorId, color);
        _block.SetColor(ColorId, color);
        renderer.SetPropertyBlock(_block);
    }

    private static void EnsureBlock()
    {
        if (_block == null)
        {
            _block = new MaterialPropertyBlock();
        }
    }
}
