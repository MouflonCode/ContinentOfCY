using UnityEngine;
using UnityEngine.InputSystem;

public static class PointerSample
{
    public static bool TryRead(out Vector2 position, out bool held, out bool pressed)
    {
        if (TryTouch(out position, out held, out pressed))
        {
            return true;
        }

        return TryMouse(out position, out held, out pressed);
    }

    public static bool Available()
    {
        return Mouse.current != null || Touchscreen.current != null;
    }

    private static bool TryTouch(out Vector2 position, out bool held, out bool pressed)
    {
        position = Vector2.zero;
        held = false;
        pressed = false;
        var touch = Touchscreen.current;
        if (touch == null)
        {
            return false;
        }

        var press = touch.primaryTouch.press;
        if (!press.isPressed && !press.wasReleasedThisFrame)
        {
            return false;
        }

        position = touch.primaryTouch.position.ReadValue();
        held = touch.primaryTouch.press.isPressed;
        pressed = touch.primaryTouch.press.wasPressedThisFrame;
        return true;
    }

    private static bool TryMouse(out Vector2 position, out bool held, out bool pressed)
    {
        position = Vector2.zero;
        held = false;
        pressed = false;
        var mouse = Mouse.current;
        if (mouse == null)
        {
            return false;
        }

        position = mouse.position.ReadValue();
        held = mouse.leftButton.isPressed;
        pressed = mouse.leftButton.wasPressedThisFrame;
        return true;
    }
}
