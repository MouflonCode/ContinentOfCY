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
        Apply(renderer, -1, map, Color.white);
    }

    public static void SkinSlot(Renderer renderer, int slot, Texture map)
    {
        Apply(renderer, slot, map, Color.white);
    }

    public static void Eyes(Renderer renderer, Texture map)
    {
        Apply(renderer, -1, map, Color.white);
    }

    public static void Hair(Renderer renderer, Color hair)
    {
        Apply(renderer, -1, null, hair);
    }

    private static void Apply(Renderer renderer, int slot, Texture map, Color color)
    {
        if (renderer == null)
        {
            return;
        }

        EnsureBlock();
        ReadBlock(renderer, slot);
        WriteMap(map);
        _block.SetColor(BaseColorId, color);
        _block.SetColor(ColorId, color);
        WriteBlock(renderer, slot);
    }

    private static void ReadBlock(Renderer renderer, int slot)
    {
        if (slot < 0)
        {
            renderer.GetPropertyBlock(_block);
            return;
        }

        renderer.GetPropertyBlock(_block, slot);
    }

    private static void WriteBlock(Renderer renderer, int slot)
    {
        if (slot < 0)
        {
            renderer.SetPropertyBlock(_block);
            return;
        }

        renderer.SetPropertyBlock(_block, slot);
    }

    private static void WriteMap(Texture map)
    {
        if (map == null)
        {
            return;
        }

        _block.SetTexture(BaseMapId, map);
        _block.SetTexture(MainTexId, map);
    }

    private static void EnsureBlock()
    {
        if (_block == null)
        {
            _block = new MaterialPropertyBlock();
        }
    }
}
