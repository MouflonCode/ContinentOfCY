using UnityEngine;

public static class PlaceholderLook
{
    private static readonly Color GroundColor = new Color(0.32f, 0.40f, 0.28f);
    private static Material _source;

    public static void ApplyGround(GameObject ground)
    {
        Apply(ground, GroundColor);
    }

    public static void Apply(GameObject body, Color color)
    {
        var renderer = body.GetComponent<Renderer>();
        renderer.material = Create(color);
    }

    private static Material Create(Color color)
    {
        var material = new Material(Source());
        material.color = color;
        return material;
    }

    private static Material Source()
    {
        if (_source != null)
        {
            return _source;
        }

        _source = Resources.Load<Material>("PlaceholderLit");
        if (_source != null)
        {
            return _source;
        }

        _source = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        return _source;
    }
}
