using UnityEngine;
using UnityEngine.Rendering;

public static class PlaceholderLook
{
    private static readonly Color GroundColor = new Color(0.32f, 0.40f, 0.28f);
    private static Material _source;
    private static Material _transparentSource;

    public static void ApplyGround(GameObject ground)
    {
        Apply(ground, GroundColor);
    }

    public static void Apply(GameObject body, Color color)
    {
        Assign(body, Create(Source(), color));
    }

    public static void ApplyTransparent(GameObject body, Color color)
    {
        Assign(body, Create(TransparentSource(), color));
    }

    private static void Assign(GameObject body, Material material)
    {
        body.GetComponent<Renderer>().material = material;
    }

    private static Material Create(Material source, Color color)
    {
        var material = new Material(source);
        material.color = color;
        material.SetColor("_BaseColor", color);
        return material;
    }

    private static Material Source()
    {
        if (_source != null)
        {
            return _source;
        }

        _source = LoadOrCreate("PlaceholderLit");
        return _source;
    }

    private static Material TransparentSource()
    {
        if (_transparentSource != null)
        {
            return _transparentSource;
        }

        _transparentSource = Resources.Load<Material>("PlaceholderTransparent");
        if (_transparentSource != null)
        {
            return _transparentSource;
        }

        _transparentSource = CreateTransparentFallback();
        return _transparentSource;
    }

    private static Material LoadOrCreate(string resourceName)
    {
        var loaded = Resources.Load<Material>(resourceName);
        if (loaded != null)
        {
            return loaded;
        }

        return new Material(Shader.Find("Universal Render Pipeline/Lit"));
    }

    private static Material CreateTransparentFallback()
    {
        var material = new Material(Source());
        MakeTransparent(material);
        return material;
    }

    private static void MakeTransparent(Material material)
    {
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", 0f);
        material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite", 0f);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.SetOverrideTag("RenderType", "Transparent");
        material.renderQueue = (int)RenderQueue.Transparent;
    }
}
