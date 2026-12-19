using UnityEngine;

[CreateAssetMenu(menuName = "Continent Of CY/Damage Style", fileName = "DamageStyle")]
public sealed class DamageStyleSO : ScriptableObject
{
    public DamageType Type = DamageType.Normal;
    public CombatTextKind Kind = CombatTextKind.Number;
    public Color Color = Color.white;
    public float FontSize = 36f;
    public float Lifetime = 0.9f;
    public float StartSpeed = 1.6f;
    public float TrajectorySpread = 0.45f;
    public float SpawnJitter = 0.18f;
    public string Prefix = string.Empty;
    public string Suffix = string.Empty;
    public string Label = string.Empty;
    public AnimationCurve ScaleCurve = AnimationCurve.EaseInOut(0f, 1.15f, 1f, 1f);
    public AnimationCurve AlphaCurve = DefaultAlpha();

    private string _numberFormat = "{0}";
    private string _cachedLabel = string.Empty;

    public string NumberFormat => _numberFormat;
    public string CachedLabel => _cachedLabel;

    private void OnEnable()
    {
        CacheText();
    }

    public void CacheText()
    {
        _numberFormat = Prefix + "{0}" + Suffix;
        _cachedLabel = string.IsNullOrEmpty(Label) ? Type.ToString() : Label;
    }

    public static AnimationCurve DefaultAlpha()
    {
        return new AnimationCurve(
            new Keyframe(0f, 1f),
            new Keyframe(0.7f, 1f),
            new Keyframe(1f, 0f));
    }
}
