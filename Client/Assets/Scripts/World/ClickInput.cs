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

        if (FollowCamera != null && FollowCamera.RightClickReleasedWithoutDrag)
        {
            TryAttack();
        }
    }

    private bool CanReadInput()
    {
        return EnabledInput && WorldCamera != null && World != null && Mouse.current != null;
    }

    private void TrackHover()
    {
        var ray = WorldCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        World.NamePlates.SetHovered(World.FindTarget(ray));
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
        var ray = WorldCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        var target = World.FindTarget(ray);
        if (target.HasValue)
        {
            AttackRequested?.Invoke(target.Value);
        }
    }
}
