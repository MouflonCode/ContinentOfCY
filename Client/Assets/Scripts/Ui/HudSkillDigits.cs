using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public static class HudSkillDigits
{
    private static readonly Key[] RowKeys =
    {
        Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4,
        Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
    };

    private static readonly Key[] PadKeys =
    {
        Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4,
        Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9
    };

    public static bool CtrlHeld()
    {
        var keyboard = Keyboard.current;
        return keyboard != null && CtrlDown(keyboard);
    }

    public static bool TryPressed(out int digit)
    {
        digit = SkillHotkeyBook.Unbound;
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return false;
        }

        return Scan(keyboard, RowKeys, out digit) || Scan(keyboard, PadKeys, out digit);
    }

    private static bool CtrlDown(Keyboard keyboard)
    {
        return keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;
    }

    private static bool Scan(Keyboard keyboard, Key[] keys, out int digit)
    {
        for (var i = 0; i < keys.Length; i++)
        {
            if (Pressed(keyboard[keys[i]]))
            {
                digit = i;
                return true;
            }
        }

        digit = SkillHotkeyBook.Unbound;
        return false;
    }

    private static bool Pressed(KeyControl key)
    {
        return key != null && key.wasPressedThisFrame;
    }
}
