using TMPro;
using UnityEngine;

public sealed class FloatingCombatPopup : MonoBehaviour
{
    private RectTransform _rect;
    private TextMeshProUGUI _label;
    private CanvasGroup _group;

    public void Bind(DamageStyleSO style, int amount)
    {
        EnsureParts();
        ApplyStyle(style);
        ApplyText(style, amount);
        _rect.anchoredPosition = Vector2.zero;
        SetVisible(true);
    }

    public void ApplyPose(Vector2 localPoint, float scale, float alpha)
    {
        EnsureParts();
        _rect.anchoredPosition = localPoint;
        _rect.localScale = Vector3.one * scale;
        _group.alpha = alpha;
    }

    public void SetVisible(bool visible)
    {
        EnsureParts();
        if (gameObject.activeSelf != visible)
        {
            gameObject.SetActive(visible);
        }
    }

    public void Recycle()
    {
        SetVisible(false);
    }

    private void ApplyStyle(DamageStyleSO style)
    {
        _label.color = style.Color;
        _label.fontSize = style.FontSize;
        _group.alpha = 1f;
        _rect.localScale = Vector3.one;
    }

    private void ApplyText(DamageStyleSO style, int amount)
    {
        if (style.Kind == CombatTextKind.Label)
        {
            _label.SetText(style.CachedLabel);
            return;
        }

        _label.SetText(style.NumberFormat, amount);
    }

    private void EnsureParts()
    {
        if (_rect != null)
        {
            return;
        }

        _rect = (RectTransform)transform;
        _label = GetComponent<TextMeshProUGUI>();
        _group = GetComponent<CanvasGroup>();
    }
}
