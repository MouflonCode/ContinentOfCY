using UnityEngine;
using UnityEngine.InputSystem;

public sealed class MoveStick : MonoBehaviour
{
    private const float Size = 132f;
    private const float Knob = 56f;
    private const float Margin = 28f;
    private const float DeadZone = 0.22f;
    private const float LookAhead = 8f;

    public bool EnabledInput;
    public bool Held { get; private set; }
    public Vector2 Axis { get; private set; }
    public bool Visible => EnabledInput && (Application.isMobilePlatform || Touchscreen.current != null);

    private int _finger = -1;

    private void Update()
    {
        if (!Visible)
        {
            Clear();
            return;
        }

        ReadPointer();
    }

    public bool Blocks(Vector2 screenPosition)
    {
        return Visible && OuterRect().Contains(ToGui(screenPosition));
    }

    public bool TryGoal(Transform body, float yaw, out Vector3 goal)
    {
        goal = body.position;
        if (!Held || Axis.sqrMagnitude < DeadZone * DeadZone)
        {
            return false;
        }

        goal = body.position + WorldDirection(yaw) * LookAhead;
        return true;
    }

    private void OnGUI()
    {
        if (!Visible)
        {
            return;
        }

        var outer = OuterRect();
        GUI.Box(outer, "Move");
        GUI.Box(KnobRect(outer), string.Empty);
    }

    private void ReadPointer()
    {
        if (TryTouch())
        {
            return;
        }

        ReadMouse();
    }

    private bool TryTouch()
    {
        var touch = Touchscreen.current;
        if (touch == null)
        {
            return false;
        }

        if (_finger >= 0)
        {
            return DragFinger(touch);
        }

        return BeginFinger(touch);
    }

    private bool BeginFinger(Touchscreen touch)
    {
        foreach (var finger in touch.touches)
        {
            if (!finger.press.wasPressedThisFrame || !Blocks(finger.position.ReadValue()))
            {
                continue;
            }

            _finger = finger.touchId.ReadValue();
            Aim(finger.position.ReadValue());
            return true;
        }

        return Held;
    }

    private bool DragFinger(Touchscreen touch)
    {
        foreach (var finger in touch.touches)
        {
            if (finger.touchId.ReadValue() != _finger)
            {
                continue;
            }

            if (!finger.press.isPressed)
            {
                Clear();
                return true;
            }

            Aim(finger.position.ReadValue());
            return true;
        }

        Clear();
        return true;
    }

    private void ReadMouse()
    {
        var mouse = Mouse.current;
        if (mouse == null)
        {
            Clear();
            return;
        }

        var position = mouse.position.ReadValue();
        if (mouse.leftButton.wasPressedThisFrame && Blocks(position))
        {
            _finger = 0;
        }

        if (_finger < 0 || !mouse.leftButton.isPressed)
        {
            Clear();
            return;
        }

        Aim(position);
    }

    private void Aim(Vector2 screenPosition)
    {
        Held = true;
        var outer = OuterRect();
        var center = outer.center;
        var gui = ToGui(screenPosition);
        var delta = gui - center;
        var radius = (Size - Knob) * 0.5f;
        Axis = Vector2.ClampMagnitude(new Vector2(delta.x, -delta.y) / radius, 1f);
    }

    private Vector3 WorldDirection(float yaw)
    {
        var radians = yaw * Mathf.Deg2Rad;
        var forward = new Vector3(Mathf.Sin(radians), 0f, Mathf.Cos(radians));
        var right = new Vector3(Mathf.Cos(radians), 0f, -Mathf.Sin(radians));
        var direction = (right * Axis.x) + (forward * Axis.y);
        return direction.sqrMagnitude < 0.0001f ? Vector3.forward : direction.normalized;
    }

    private Rect OuterRect()
    {
        return new Rect(Screen.width - Size - Margin, Screen.height - Size - Margin, Size, Size);
    }

    private Rect KnobRect(Rect outer)
    {
        var radius = (Size - Knob) * 0.5f;
        var center = outer.center + new Vector2(Axis.x, -Axis.y) * radius;
        return new Rect(center.x - Knob * 0.5f, center.y - Knob * 0.5f, Knob, Knob);
    }

    private void Clear()
    {
        Held = false;
        Axis = Vector2.zero;
        _finger = -1;
    }

    private static Vector2 ToGui(Vector2 screenPosition)
    {
        return new Vector2(screenPosition.x, Screen.height - screenPosition.y);
    }
}
