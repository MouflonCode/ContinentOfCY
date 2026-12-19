using UnityEngine;

public static class AppearanceTint
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static MaterialPropertyBlock _block;

    public static void Apply(Renderer renderer, Color color)
    {
        if (renderer == null)
        {
            return;
        }

        EnsureBlock();
        renderer.GetPropertyBlock(_block);
        _block.SetColor(BaseColorId, color);
        _block.SetColor(ColorId, color);
        renderer.SetPropertyBlock(_block);
    }

    public static void ApplyLit(GameObject body, Color color)
    {
        PlaceholderLook.Apply(body, Color.white);
        Apply(body.GetComponent<Renderer>(), color);
    }

    private static void EnsureBlock()
    {
        if (_block == null)
        {
            _block = new MaterialPropertyBlock();
        }
    }
}
