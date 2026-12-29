using ContinentOfCY.Shared.Inventory;
using UnityEngine;
using UnityEngine.UIElements;

public static class HudBagMetrics
{
    public const int Slot = 42;
    public const int Gap = 2;
    public const int Pitch = Slot + Gap;

    public static int GridWidth => InventoryLimits.Columns * Pitch;
    public static int GridHeight => InventoryLimits.Rows * Pitch;

    public static bool CellAt(Vector2 local, out int x, out int y)
    {
        x = Mathf.FloorToInt(local.x / Pitch);
        y = Mathf.FloorToInt(local.y / Pitch);
        return x >= 0 && y >= 0 && x < InventoryLimits.Columns && y < InventoryLimits.Rows;
    }

    public static float ItemLeft(int x)
    {
        return x * Pitch + Gap * 0.5f;
    }

    public static float ItemTop(int y)
    {
        return y * Pitch + Gap * 0.5f;
    }

    public static float ItemWidth(int width)
    {
        return width * Pitch - Gap;
    }

    public static float ItemHeight(int height)
    {
        return height * Pitch - Gap;
    }

    public static int CellX(VisualElement view)
    {
        return Mathf.RoundToInt((view.style.left.value.value - Gap * 0.5f) / Pitch);
    }

    public static int CellY(VisualElement view)
    {
        return Mathf.RoundToInt((view.style.top.value.value - Gap * 0.5f) / Pitch);
    }
}
