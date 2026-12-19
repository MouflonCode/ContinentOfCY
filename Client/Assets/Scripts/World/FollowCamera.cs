using System;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-50)]
public sealed class FollowCamera : MonoBehaviour
{
    private const string OrbitPref = "cy.camera.orbit";
    private const float MinPitch = 25f;
    private const float MaxPitch = 75f;
    private const float MinDistance = 8f;
    private const float MaxDistance = 28f;
    private const float DefaultPitch = 48f;
    private const float DefaultDistance = 18f;
    private const float RotateSensitivity = 0.2f;
    private const float ZoomStep = 2f;
    private const float DragThreshold = 6f;
    private const float LookHeight = 0.4f;

    public WorldView World;
    public Camera WorldCamera;
    public bool EnabledInput;
    public event Action<bool> OrbitChanged;
    public bool OrbitEnabled { get; private set; }
    public float Yaw => _yaw;
    public bool RightClickReleasedWithoutDrag { get; private set; }
    public bool RightButtonHeld { get; private set; }
    public bool RightDragActive { get; private set; }

    private float _yaw;
    private float _pitch = DefaultPitch;
    private float _distance = DefaultDistance;
    private Vector3 _pivot;
    private Vector2 _rightPressPos;
    private bool _rightDragged;

    private void Awake()
    {
        OrbitEnabled = PlayerPrefs.GetInt(OrbitPref, 0) == 1;
    }

    private void Update()
    {
        RightClickReleasedWithoutDrag = false;
        RightButtonHeld = false;
        RightDragActive = false;
        if (!CanReadInput())
        {
            return;
        }

        ReadToggle();
        ReadRightButton();
        ReadZoom();
    }

    private bool CanReadInput()
    {
        return EnabledInput && Mouse.current != null && Keyboard.current != null;
    }

    private void LateUpdate()
    {
        if (WorldCamera == null)
        {
            return;
        }

        UpdatePivot();
        ApplyCamera();
    }

    public void SnapToTarget()
    {
        UpdatePivot();
        ApplyCamera();
    }

    private void ReadToggle()
    {
        if (!Keyboard.current.f10Key.wasPressedThisFrame)
        {
            return;
        }

        SetOrbitEnabled(!OrbitEnabled);
    }

    public void SetOrbitEnabled(bool enabled)
    {
        if (OrbitEnabled == enabled)
        {
            return;
        }

        OrbitEnabled = enabled;
        PlayerPrefs.SetInt(OrbitPref, OrbitEnabled ? 1 : 0);
        OrbitChanged?.Invoke(OrbitEnabled);
    }

    private void ReadRightButton()
    {
        var mouse = Mouse.current;
        if (mouse.rightButton.wasPressedThisFrame)
        {
            BeginRightPress(mouse.position.ReadValue());
        }

        if (mouse.rightButton.isPressed)
        {
            DragRight(mouse);
        }

        if (mouse.rightButton.wasReleasedThisFrame)
        {
            RightClickReleasedWithoutDrag = !_rightDragged;
            _rightDragged = false;
        }

        RightButtonHeld = mouse.rightButton.isPressed;
        RightDragActive = OrbitEnabled && RightButtonHeld && _rightDragged;
    }

    private void BeginRightPress(Vector2 position)
    {
        _rightPressPos = position;
        _rightDragged = false;
    }

    private void DragRight(Mouse mouse)
    {
        var position = mouse.position.ReadValue();
        if (StillInClickSlop(position))
        {
            return;
        }

        _rightDragged = true;
        if (!OrbitEnabled)
        {
            return;
        }

        var delta = mouse.delta.ReadValue();
        _yaw += delta.x * RotateSensitivity;
        _pitch = Mathf.Clamp(_pitch - delta.y * RotateSensitivity, MinPitch, MaxPitch);
    }

    private bool StillInClickSlop(Vector2 position)
    {
        return !_rightDragged && Vector2.Distance(position, _rightPressPos) < DragThreshold;
    }

    private void ReadZoom()
    {
        if (!OrbitEnabled)
        {
            return;
        }

        var scroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) < 0.01f)
        {
            return;
        }

        if (Mathf.Abs(scroll) > 10f)
        {
            scroll /= 120f;
        }

        _distance = Mathf.Clamp(_distance - scroll * ZoomStep, MinDistance, MaxDistance);
    }

    private void UpdatePivot()
    {
        if (World == null || !World.TryGetLocalBody(out var body))
        {
            return;
        }

        _pivot = body.position + Vector3.up * LookHeight;
    }

    private void ApplyCamera()
    {
        var rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        WorldCamera.transform.SetPositionAndRotation(_pivot + rotation * new Vector3(0f, 0f, -_distance), rotation);
    }
}
