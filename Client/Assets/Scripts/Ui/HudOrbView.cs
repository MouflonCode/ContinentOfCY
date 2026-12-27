using UnityEngine.UIElements;

public sealed class HudOrbView
{
    private readonly HudOrbLiquid _liquid;
    private readonly VisualElement _surface;
    private readonly Label _label;

    public HudOrbView(
        VisualElement clip,
        VisualElement fill,
        VisualElement surface,
        Label label,
        string materialPath)
    {
        _liquid = new HudOrbLiquid(clip, fill, surface, materialPath);
        _surface = surface;
        _label = label;
    }

    public void Set(int value, int max)
    {
        var ratio = HudVitals.Ratio(value, max);
        _liquid.Set(ratio);
        SetSurface(ratio);
        SetLabel(value, max);
    }

    public void Tick()
    {
        _liquid.Tick();
    }

    private void SetSurface(float ratio)
    {
        if (_liquid.Ready || _surface == null)
        {
            return;
        }

        _surface.style.bottom = Length.Percent(ratio * 100f);
        _surface.style.display = ratio <= 0.02f ? DisplayStyle.None : DisplayStyle.Flex;
    }

    private void SetLabel(int value, int max)
    {
        if (_label != null)
        {
            _label.text = HudVitals.Clamp(value, HudVitals.SafeMax(max)) + " / " + HudVitals.SafeMax(max);
        }
    }
}
