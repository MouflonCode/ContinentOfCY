using UnityEngine;

public sealed class HudDebugOverlay
{
    private bool _cameraOrbit;

    public void SetCameraOrbit(bool enabled)
    {
        _cameraOrbit = enabled;
    }

    public bool Blocks(Vector2 gui)
    {
        return ControlRect().Contains(gui);
    }

    public void Draw()
    {
        GUI.Label(HintRect(), CameraHint());
        DrawNamePlates();
    }

    private void DrawNamePlates()
    {
        GUI.Label(PlateRect(), "Name plates: " + NamePlateSettings.StyleName + " (F8)");
        DrawStyleButton();
        DrawSizeButton();
    }

    private void DrawStyleButton()
    {
        if (GUI.Button(new Rect(460, 54, 90, 22), "Style"))
        {
            NamePlateSettings.CycleStyle();
        }
    }

    private void DrawSizeButton()
    {
        if (GUI.Button(new Rect(556, 54, 90, 22), "Size " + NamePlateSettings.SizeName))
        {
            NamePlateSettings.CycleSize();
        }
    }

    private string CameraHint()
    {
        return _cameraOrbit ? "Camera rotate/zoom: on, middle-drag (F10)" : "Camera rotate/zoom: off (F10)";
    }

    private static Rect HintRect()
    {
        return new Rect(460, 10, 420, 22);
    }

    private static Rect PlateRect()
    {
        return new Rect(460, 32, 280, 22);
    }

    private static Rect ControlRect()
    {
        return new Rect(460, 10, 280, 70);
    }
}
