using UnityEngine;

public static class InventoryModelAtlas
{
    public const int Columns = 10;
    public const int Rows = 8;
    public const int CellPixels = 96;
    public const float CellWorld = 1f;
    public static readonly Vector3 Origin = new Vector3(-64f, -64f, 0f);
    public static int SlotCount => Columns * Rows;
    public static int Width => Columns * CellPixels;
    public static int Height => Rows * CellPixels;

    public static Rect Uv(int slot)
    {
        var col = slot % Columns;
        var row = slot / Columns;
        var u = col / (float)Columns;
        var v = 1f - (row + 1) / (float)Rows;
        return new Rect(u, v, 1f / Columns, 1f / Rows);
    }

    public static Vector3 CellCenter(int slot)
    {
        var col = slot % Columns;
        var row = slot / Columns;
        var x = Origin.x + (col + 0.5f) * CellWorld;
        var y = Origin.y - (row + 0.5f) * CellWorld;
        return new Vector3(x, y, Origin.z);
    }

    public static Vector3 Center()
    {
        var x = Origin.x + Columns * CellWorld * 0.5f;
        var y = Origin.y - Rows * CellWorld * 0.5f;
        return new Vector3(x, y, Origin.z);
    }
}
