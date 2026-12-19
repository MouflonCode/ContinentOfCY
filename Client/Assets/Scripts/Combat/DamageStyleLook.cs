using UnityEngine;

public readonly struct DamageStyleLook
{
    public readonly Color Color;
    public readonly float FontSize;
    public readonly CombatTextKind Kind;
    public readonly DamageStyleText Text;

    public DamageStyleLook(Color color, float fontSize, CombatTextKind kind, DamageStyleText text)
    {
        Color = color;
        FontSize = fontSize;
        Kind = kind;
        Text = text;
    }
}
