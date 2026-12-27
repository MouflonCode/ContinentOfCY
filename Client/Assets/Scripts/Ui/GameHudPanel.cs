using UnityEngine;
using UnityEngine.UIElements;

public static class GameHudPanel
{
    public static PanelSettings Create()
    {
        var loaded = Resources.Load<PanelSettings>("Ui/GameHudPanelSettings");
        return loaded != null ? loaded : Runtime();
    }

    public static VisualTreeAsset Tree()
    {
        return Resources.Load<VisualTreeAsset>("Ui/GameHud");
    }

    private static PanelSettings Runtime()
    {
        var settings = ScriptableObject.CreateInstance<PanelSettings>();
        settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
        settings.referenceResolution = new Vector2Int(1920, 1080);
        settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
        settings.match = 0.5f;
        settings.themeStyleSheet = FindTheme();
        return settings;
    }

    private static ThemeStyleSheet FindTheme()
    {
        var themes = Resources.FindObjectsOfTypeAll<ThemeStyleSheet>();
        if (themes == null)
        {
            return null;
        }

        for (var i = 0; i < themes.Length; i++)
        {
            if (themes[i] != null && themes[i].name.Contains("UnityDefaultRuntimeTheme"))
            {
                return themes[i];
            }
        }

        return themes.Length > 0 ? themes[0] : null;
    }
}
