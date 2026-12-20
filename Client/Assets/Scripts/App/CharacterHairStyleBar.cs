using UnityEngine;

public static class CharacterHairStyleBar
{
    public static byte Draw(GuiOrigin origin, int width, CharacterAppearanceData data, string[] names)
    {
        var choice = CharacterHairStyleChoice.For(data, names);
        var pick = GUI.Toolbar(new Rect(origin.X, origin.Y, width, 24), choice.Selected, choice.Labels);
        return choice.StyleAt(pick);
    }
}
