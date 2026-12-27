using UnityEngine;
using UnityEngine.UIElements;

public static class HudPointer
{
    public static bool Hits(VisualElement root, Vector2 screen)
    {
        if (!CanPick(root))
        {
            return false;
        }

        var picked = root.panel.Pick(PanelPoint(root, screen));
        return Blocks(root, picked);
    }

    private static bool CanPick(VisualElement root)
    {
        return root != null && root.panel != null && root.resolvedStyle.display != DisplayStyle.None;
    }

    private static Vector2 PanelPoint(VisualElement root, Vector2 screen)
    {
        return RuntimePanelUtils.ScreenToPanel(root.panel, screen);
    }

    private static bool Blocks(VisualElement root, VisualElement picked)
    {
        return picked != null && picked != root && picked.pickingMode != PickingMode.Ignore;
    }
}
