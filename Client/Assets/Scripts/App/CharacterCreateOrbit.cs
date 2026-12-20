using UnityEngine;

public sealed class CharacterCreateOrbit
{
    private const float MinDistance = 0.58f;
    private const float MaxDistance = 1.22f;
    private const float MinLookHeight = 0.50f;
    private const float MaxLookHeight = 0.72f;
    private const float DefaultPitch = 8f;
    private const float DefaultDistance = 1.22f;
    private const float DefaultLookHeight = 0.62f;
    private const float RotateSensitivity = 0.35f;
    private const float PanSensitivity = 0.0036f;
    private const float ZoomSensitivity = 0.12f;

    private float _yaw;
    private float _pitch = DefaultPitch;
    private float _distance = DefaultDistance;
    private float _lookHeight = DefaultLookHeight;
    private bool _dragging;

    public void HandleGui(Rect rect)
    {
        var current = Event.current;
        if (current == null)
        {
            return;
        }

        ReadDrag(current, rect);
        ReadZoom(current, rect);
    }

    private static bool PressedPreview(Event current, Rect rect)
    {
        return current.type == EventType.MouseDown && current.button == 0 && rect.Contains(current.mousePosition);
    }

    private static bool ReleasedDrag(Event current)
    {
        return current.type == EventType.MouseUp && current.button == 0;
    }

    private bool DraggingPreview(Event current)
    {
        return current.type == EventType.MouseDrag && _dragging;
    }

    private static bool ScrolledPreview(Event current, Rect rect)
    {
        return current.type == EventType.ScrollWheel && rect.Contains(current.mousePosition);
    }

    public void Apply(Camera camera, Vector3 origin)
    {
        if (camera == null)
        {
            return;
        }

        var lookAt = LookAt(origin);
        var rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        camera.transform.position = lookAt + rotation * new Vector3(0f, 0f, _distance);
        camera.transform.LookAt(lookAt);
    }

    public void StopDrag()
    {
        _dragging = false;
    }

    private Vector3 LookAt(Vector3 origin)
    {
        return origin + new Vector3(0f, _lookHeight, 0f);
    }

    private void ReadDrag(Event current, Rect rect)
    {
        if (PressedPreview(current, rect))
        {
            _dragging = true;
            current.Use();
            return;
        }

        if (ReleasedDrag(current))
        {
            _dragging = false;
            return;
        }

        if (!DraggingPreview(current))
        {
            return;
        }

        MoveView(current.delta);
        current.Use();
    }

    private void ReadZoom(Event current, Rect rect)
    {
        if (!ScrolledPreview(current, rect))
        {
            return;
        }

        _distance = Mathf.Clamp(_distance + current.delta.y * ZoomSensitivity, MinDistance, MaxDistance);
        current.Use();
    }

    private void MoveView(Vector2 delta)
    {
        Rotate(delta.x);
        Pan(delta.y);
    }

    private void Rotate(float deltaX)
    {
        _yaw += deltaX * RotateSensitivity;
    }

    private void Pan(float deltaY)
    {
        _lookHeight = Mathf.Clamp(_lookHeight - deltaY * PanStep(), MinLookHeight, MaxLookHeight);
    }

    private float PanStep()
    {
        return PanSensitivity * (_distance / DefaultDistance);
    }
}
