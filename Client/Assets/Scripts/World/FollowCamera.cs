using System;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-50)]
public sealed class FollowCamera : MonoBehaviour
{
    private const float MinPitch = 25f;
    private const float MaxPitch = 75f;
    private const float MinDistance = 8f;
    private const float MaxDistance = 28f;
    private const float DefaultPitch = 48f;
    private const float DefaultDistance = 18f;
    private const float RotateSensitivity = 0.2f;
    private const float ZoomStep = 2f;
    private const float LookHeight = 0.4f;

    public WorldView World;
    public Camera WorldCamera;
    public bool EnabledInput;
    public event Action<bool> OrbitChanged;
    public bool OrbitEnabled { get; private set; }
    public float Yaw => _yaw;
    public bool RightButtonHeld { get; private set; }
    public bool RightButtonPressed { get; private set; }

    private float _yaw;
    private float _pitch = DefaultPitch;
    private float _distance = DefaultDistance;
    private Vector3 _pivot;

    private void Update()
    {
        RightButtonHeld = false;
        RightButtonPressed = false;
        if (!CanReadInput())
        {
            return;
        }

        ReadToggle();
        ReadRightButton();
        ReadOrbitDrag();
        ReadZoom();
        ApplyCameraIfReady();
    }

    private bool CanReadInput()
    {
        return EnabledInput && Mouse.current != null && Keyboard.current != null;
    }

    private void LateUpdate()
    {
        ApplyCameraIfReady();
    }

    public void SnapToTarget()
    {
        ApplyCameraIfReady();
    }

    private void ReadToggle()
    {
        if (HudChatGate.Focused() || !Keyboard.current.f10Key.wasPressedThisFrame)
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
        OrbitChanged?.Invoke(OrbitEnabled);
    }

    private void ReadRightButton()
    {
        RightButtonHeld = Mouse.current.rightButton.isPressed;
        RightButtonPressed = Mouse.current.rightButton.wasPressedThisFrame;
    }

    private void ReadOrbitDrag()
    {
        if (!CanOrbitDrag())
        {
            return;
        }

        RotateBy(Mouse.current.delta.ReadValue());
    }

    private bool CanOrbitDrag()
    {
        return OrbitEnabled && Mouse.current.middleButton.isPressed;
    }

    private void RotateBy(Vector2 delta)
    {
        _yaw += delta.x * RotateSensitivity;
        _pitch = Mathf.Clamp(_pitch - delta.y * RotateSensitivity, MinPitch, MaxPitch);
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

        _distance = Mathf.Clamp(_distance - ZoomDelta(scroll), MinDistance, MaxDistance);
    }

    private static float ZoomDelta(float scroll)
    {
        if (Mathf.Abs(scroll) > 10f)
        {
            scroll /= 120f;
        }

        return scroll * ZoomStep;
    }

    private void ApplyCameraIfReady()
    {
        if (WorldCamera == null)
        {
            return;
        }

        UpdatePivot();
        ApplyCamera();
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
