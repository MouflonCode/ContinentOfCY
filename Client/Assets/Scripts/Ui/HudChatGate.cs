using UnityEngine;

public static class HudChatGate
{
    public const string FieldName = "hud-chat";

    public static bool Focused()
    {
        return GUI.GetNameOfFocusedControl() == FieldName;
    }
}
