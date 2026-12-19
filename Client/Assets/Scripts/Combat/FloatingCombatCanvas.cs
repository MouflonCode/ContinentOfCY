using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class FloatingCombatCanvas
{
    private readonly RectTransform _root;
    private readonly FloatingCombatPopup _template;

    public RectTransform Root => _root;

    public FloatingCombatCanvas()
    {
        _root = CreateRoot();
        _template = CreateTemplate(_root);
        _template.Recycle();
    }

    public FloatingCombatPopup CreatePopup()
    {
        var clone = Object.Instantiate(_template, _root);
        clone.name = "CombatText";
        return clone;
    }

    private static RectTransform CreateRoot()
    {
        var canvasObject = new GameObject("CombatTextCanvas");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 80;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasObject.AddComponent<GraphicRaycaster>().enabled = false;
        var rect = canvasObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    private static FloatingCombatPopup CreateTemplate(RectTransform root)
    {
        var body = new GameObject("CombatTextTemplate", typeof(RectTransform));
        var rect = body.GetComponent<RectTransform>();
        rect.SetParent(root, false);
        rect.sizeDelta = new Vector2(220f, 64f);
        body.AddComponent<CanvasGroup>();
        var label = body.AddComponent<TextMeshProUGUI>();
        StyleLabel(label);
        return body.AddComponent<FloatingCombatPopup>();
    }

    private static void StyleLabel(TextMeshProUGUI label)
    {
        label.alignment = TextAlignmentOptions.Center;
        label.fontStyle = FontStyles.Bold;
        label.raycastTarget = false;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.overflowMode = TextOverflowModes.Overflow;
        label.outlineWidth = 0.22f;
        label.outlineColor = Color.black;
        if (TMP_Settings.defaultFontAsset != null)
        {
            label.font = TMP_Settings.defaultFontAsset;
        }
    }
}
