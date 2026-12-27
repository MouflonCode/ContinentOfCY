using UnityEngine.UIElements;

public sealed class HudMiniBar
{
    private readonly VisualElement _fill;

    public HudMiniBar(VisualElement fill)
    {
        _fill = fill;
    }

    public void Set(int value, int max)
    {
        if (_fill == null)
        {
            return;
        }

        _fill.style.width = Length.Percent(HudVitals.Ratio(value, max) * 100f);
    }
}
