using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class ClickInput : MonoBehaviour
{
    public event Action<Vector3> MoveRequested;
    public event Action<int> AttackRequested;
    public WorldView World;
    public Camera WorldCamera;
    public FollowCamera FollowCamera;
    public bool EnabledInput;
    public int AttackCooldownMs
    {
        get => _hold.CooldownMs;
        set => _hold.CooldownMs = value;
    }

    private readonly AttackHold _hold = new AttackHold();

    private void Update()
    {
        if (!CanReadInput())
        {
            return;
        }

        TrackHover();

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryMove();
        }

        TryAttack();
    }

    private bool CanReadInput()
    {
        return EnabledInput && WorldCamera != null && World != null && Mouse.current != null;
    }

    private void TrackHover()
    {
        World.NamePlates.SetHovered(FindTarget());
    }

    private void TryMove()
    {
        var ray = WorldCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out var hit) && hit.collider.gameObject.name == "Ground")
        {
            MoveRequested?.Invoke(hit.point);
        }
    }

    private void TryAttack()
    {
        if (!_hold.TryBeginSwing(IsHoldingAttack(), IsCameraDragging(), FindTarget(), out var targetId))
        {
            return;
        }

        AttackRequested?.Invoke(targetId);
    }

    private int? FindTarget()
    {
        var ray = WorldCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        return World.FindTarget(ray);
    }

    private bool IsHoldingAttack()
    {
        return FollowCamera != null && FollowCamera.RightButtonHeld;
    }

    private bool IsCameraDragging()
    {
        return FollowCamera != null && FollowCamera.RightDragActive;
    }
}
