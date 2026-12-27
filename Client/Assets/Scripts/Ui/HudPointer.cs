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

        var picked = root.panel.Pick(ToPanel(root.panel, screen));
        return Blocks(root, picked);
    }

    public static Vector2 ToPanel(IPanel panel, Vector2 screen)
    {
        return RuntimePanelUtils.ScreenToPanel(panel, TopLeft(screen));
    }

    private static Vector2 TopLeft(Vector2 screen)
    {
        return new Vector2(screen.x, Screen.height - screen.y);
    }

    private static bool CanPick(VisualElement root)
    {
        return root != null && root.panel != null && root.resolvedStyle.display != DisplayStyle.None;
    }

    private static bool Blocks(VisualElement root, VisualElement picked)
    {
        return picked != null && picked != root && picked.pickingMode != PickingMode.Ignore;
    }
}
