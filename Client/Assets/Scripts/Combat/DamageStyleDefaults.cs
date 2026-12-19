using UnityEngine;

public static class DamageStyleDefaults
{
    private static readonly DamageStyleLook[] Looks =
    {
        Number(new Color(1f, 0.92f, 0.35f), 52f),
        Number(new Color(1f, 0.28f, 0.22f), 48f),
        Crit(),
        Number(new Color(0.45f, 0.7f, 1f), 50f),
        Heal(),
        Number(new Color(0.85f, 0.4f, 1f), 40f),
        Label(new Color(0.75f, 0.75f, 0.8f), 42f, "Immune"),
        Label(Color.white, 44f, "Miss")
    };

    public static DamageStyleSO Create(DamageType type)
    {
        var style = ScriptableObject.CreateInstance<DamageStyleSO>();
        Apply(style, type);
        style.CacheText();
        return style;
    }

    public static DamageStyleLook LookFor(DamageType type)
    {
        return Looks[(int)type];
    }

    private static void Apply(DamageStyleSO style, DamageType type)
    {
        var look = LookFor(type);
        style.Type = type;
        style.Kind = look.Kind;
        style.Color = look.Color;
        style.FontSize = look.FontSize;
        style.Prefix = look.Text.Prefix;
        style.Suffix = look.Text.Suffix;
        style.Label = look.Text.Label;
        style.AlphaCurve = DamageStyleSO.DefaultAlpha();
        style.ScaleCurve = DefaultScale();
    }

    private static DamageStyleLook Number(Color color, float fontSize)
    {
        return new DamageStyleLook(color, fontSize, CombatTextKind.Number, DamageStyleText.Empty);
    }

    private static DamageStyleLook Crit()
    {
        return new DamageStyleLook(new Color(1f, 0.85f, 0.2f), 60f, CombatTextKind.Number, new DamageStyleText(string.Empty, "!", string.Empty));
    }

    private static DamageStyleLook Heal()
    {
        return new DamageStyleLook(new Color(0.35f, 0.95f, 0.4f), 48f, CombatTextKind.Number, new DamageStyleText("+", string.Empty, string.Empty));
    }

    private static DamageStyleLook Label(Color color, float fontSize, string text)
    {
        return new DamageStyleLook(color, fontSize, CombatTextKind.Label, new DamageStyleText(string.Empty, string.Empty, text));
    }

    private static AnimationCurve DefaultScale()
    {
        return new AnimationCurve(
            new Keyframe(0f, 1.2f),
            new Keyframe(0.18f, 1f),
            new Keyframe(1f, 0.92f));
    }
}
