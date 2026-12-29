using ContinentOfCY.Shared.Inventory;
using UnityEngine.UIElements;

public sealed class HudBagMarks
{
    private readonly VisualElement _grid;
    private int _x;
    private int _y;
    private int _width;
    private int _height;
    private bool _shown;

    public HudBagMarks(VisualElement grid)
    {
        _grid = grid;
    }

    public void Show(int x, int y, ItemDef def, bool fits)
    {
        Clear();
        _x = x;
        _y = y;
        _width = def.Width;
        _height = def.Height;
        _shown = true;
        Paint(fits ? "bag-slot-ok" : "bag-slot-bad");
    }

    public void Clear()
    {
        if (!_shown)
        {
            return;
        }

        Paint(null);
        _shown = false;
    }

    private void Paint(string mark)
    {
        for (var row = 0; row < _height; row++)
        {
            PaintRow(_y + row, mark);
        }
    }

    private void PaintRow(int y, string mark)
    {
        for (var column = 0; column < _width; column++)
        {
            PaintSlot(_x + column, y, mark);
        }
    }

    private void PaintSlot(int x, int y, string mark)
    {
        var slot = Slot(x, y);
        if (slot == null)
        {
            return;
        }

        slot.EnableInClassList("bag-slot-ok", mark == "bag-slot-ok");
        slot.EnableInClassList("bag-slot-bad", mark == "bag-slot-bad");
    }

    private VisualElement Slot(int x, int y)
    {
        if (_grid == null || !Inside(x, y))
        {
            return null;
        }

        var index = x + y * InventoryLimits.Columns;
        return index < _grid.childCount ? _grid[index] : null;
    }

    private static bool Inside(int x, int y)
    {
        return x >= 0 && y >= 0 && x < InventoryLimits.Columns && y < InventoryLimits.Rows;
    }
}
