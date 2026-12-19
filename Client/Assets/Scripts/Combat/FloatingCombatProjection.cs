using UnityEngine;

public static class FloatingCombatProjection
{
    public static bool TryProject(Camera camera, RectTransform canvas, Vector3 world, out Vector2 localPoint)
    {
        localPoint = default;
        if (camera == null)
        {
            return false;
        }

        var screen = camera.WorldToScreenPoint(world);
        if (!IsVisible(screen))
        {
            return false;
        }

        return RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, screen, null, out localPoint);
    }

    private static bool IsVisible(Vector3 screen)
    {
        if (screen.z <= 0f)
        {
            return false;
        }

        return screen.x >= 0f && screen.x <= Screen.width && screen.y >= 0f && screen.y <= Screen.height;
    }
}
