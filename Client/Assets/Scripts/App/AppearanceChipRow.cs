using UnityEngine;

public static class AppearanceChipRow
{
    private const int LabelWidth = 74;
    private const int ChipWidth = 48;
    private const int ChipStride = 52;
    private const int RowHeight = 26;

    public static int Draw(AppearanceChipQuery query)
    {
        GUI.Label(new Rect(query.X, query.Y, 70, 22), query.Label);
        var next = query.Selected;
        for (var i = 0; i < query.Names.Length; i++)
        {
            if (DrawChip(query, i))
            {
                next = i;
            }
        }

        return next;
    }

    public static int Height(int count, int width)
    {
        var rows = RowCount(count, width);
        return rows * RowHeight;
    }

    private static bool DrawChip(AppearanceChipQuery query, int index)
    {
        var previous = GUI.backgroundColor;
        GUI.backgroundColor = query.Colors[index];
        var pressed = GUI.Button(ChipRect(query, index), ChipLabel(query, index));
        GUI.backgroundColor = previous;
        return pressed;
    }

    private static Rect ChipRect(AppearanceChipQuery query, int index)
    {
        var perRow = PerRow(query.Width);
        var col = index % perRow;
        var row = index / perRow;
        return new Rect(query.X + LabelWidth + col * ChipStride, query.Y + row * RowHeight, ChipWidth, 22);
    }

    private static string ChipLabel(AppearanceChipQuery query, int index)
    {
        var name = Short(query.Names[index]);
        return query.Selected == index ? "[" + name + "]" : name;
    }

    private static string Short(string name)
    {
        if (string.IsNullOrEmpty(name) || name.Length <= 5)
        {
            return name;
        }

        return name.Substring(0, 5);
    }

    private static int RowCount(int count, int width)
    {
        var perRow = PerRow(width);
        if (count <= 0)
        {
            return 1;
        }

        return (count + perRow - 1) / perRow;
    }

    private static int PerRow(int width)
    {
        var usable = width - LabelWidth;
        var perRow = usable / ChipStride;
        return perRow < 1 ? 1 : perRow;
    }
}
