using ContinentOfCY.Shared.Progress;
using UnityEngine.UIElements;

public sealed class HudExpView
{
    private readonly VisualElement _fill;
    private readonly Label _label;

    public HudExpView(VisualElement fill, Label label)
    {
        _fill = fill;
        _label = label;
    }

    public void Set(int level, long experience, long experienceToNext)
    {
        SetFill(level, experience, experienceToNext);
        SetLabel(level, experience, experienceToNext);
    }

    private void SetFill(int level, long experience, long experienceToNext)
    {
        if (_fill == null)
        {
            return;
        }

        _fill.style.width = Length.Percent(FillRatio(level, experience, experienceToNext) * 100f);
    }

    private void SetLabel(int level, long experience, long experienceToNext)
    {
        if (_label == null)
        {
            return;
        }

        _label.text = ProgressLine(level, experience, experienceToNext);
    }

    private static float FillRatio(int level, long experience, long experienceToNext)
    {
        if (LevelCurve.IsMax(level) || experienceToNext <= 0)
        {
            return 1f;
        }

        var ratio = experience / (float)experienceToNext;
        return ratio < 0f ? 0f : ratio > 1f ? 1f : ratio;
    }

    private static string ProgressLine(int level, long experience, long experienceToNext)
    {
        if (LevelCurve.IsMax(level) || experienceToNext <= 0)
        {
            return "Lv " + level + "  EXP MAX";
        }

        return "Lv " + level + "  EXP " + experience + " / " + experienceToNext;
    }
}
