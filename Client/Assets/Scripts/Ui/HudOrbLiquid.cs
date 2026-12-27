using UnityEngine;
using UnityEngine.UIElements;

public sealed class HudOrbLiquid
{
    private readonly VisualElement _clip;
    private readonly VisualElement _fill;
    private readonly VisualElement _surface;
    private readonly Material _material;
    private bool _bound;

    public HudOrbLiquid(VisualElement clip, VisualElement fill, VisualElement surface, string materialPath)
    {
        _clip = clip;
        _fill = fill;
        _surface = surface;
        _material = Resources.Load<Material>(materialPath);
        Bind();
    }

    public bool Ready => _bound;

    public void Set(float ratio)
    {
        if (_bound)
        {
            SetShader(ratio);
            return;
        }

        SetClip(ratio);
    }

    public void Tick()
    {
        if (_bound && _fill != null)
        {
            _fill.MarkDirtyRepaint();
        }
    }

    private void Bind()
    {
        if (_fill == null || _material == null)
        {
            return;
        }

        _fill.style.unityMaterial = new StyleMaterialDefinition(_material);
        _fill.style.height = 160;
        _fill.style.top = 0;
        HideSurface();
        OpenClip();
        _bound = true;
    }

    private void SetShader(float ratio)
    {
        var mat = _fill.resolvedStyle.unityMaterial;
        mat.SetFloat("_Fill", ratio);
        _fill.style.unityMaterial = mat;
        _fill.MarkDirtyRepaint();
    }

    private void SetClip(float ratio)
    {
        if (_clip != null)
        {
            _clip.style.height = Length.Percent(ratio * 100f);
        }
    }

    private void HideSurface()
    {
        if (_surface != null)
        {
            _surface.style.display = DisplayStyle.None;
        }
    }

    private void OpenClip()
    {
        if (_clip != null)
        {
            _clip.style.height = Length.Percent(100f);
        }
    }
}
