using UnityEngine;

public static class AppearanceChipRow
{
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
        return new Rect(query.X + 74 + index * 52, query.Y, 48, 22);
    }

    private static string ChipLabel(AppearanceChipQuery query, int index)
    {
        var name = Short(query.Names[index]);
        return query.Selected == index ? "[" + name + "]" : name;
    }

    private static string Short(string name)
    {
        if (string.IsNullOrEmpty(name) || name.Length <= 4)
        {
            return name;
        }

        return name.Substring(0, 4);
    }
}
