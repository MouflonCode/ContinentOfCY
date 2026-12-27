using UnityEngine.UIElements;

public static class HudBagGrid
{
    public static void Fill(VisualElement grid)
    {
        if (grid == null || grid.childCount > 0)
        {
            return;
        }

        var count = HudVitals.BagColumns * HudVitals.BagRows;
        for (var i = 0; i < count; i++)
        {
            grid.Add(MakeSlot(i));
        }
    }

    private static VisualElement MakeSlot(int index)
    {
        var slot = new VisualElement();
        slot.AddToClassList("bag-slot");
        slot.tooltip = "Empty slot " + (index + 1);
        return slot;
    }
}
