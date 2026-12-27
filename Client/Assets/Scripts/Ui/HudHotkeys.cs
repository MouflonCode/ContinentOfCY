using UnityEngine.InputSystem;

public static class HudHotkeys
{
    public static bool InventoryPressed()
    {
        return Pressed(Keyboard.current != null ? Keyboard.current.iKey : null);
    }

    public static bool ClosePressed()
    {
        return Pressed(Keyboard.current != null ? Keyboard.current.xKey : null);
    }

    private static bool Pressed(UnityEngine.InputSystem.Controls.KeyControl key)
    {
        return key != null && key.wasPressedThisFrame;
    }
}
