using System;
using UnityEngine;

public sealed class ClickInput : MonoBehaviour
{
    public event Action<Vector3> MoveRequested;
    public event Action StopRequested;
    public event Action<int> AttackRequested;
    public WorldView World;
    public Camera WorldCamera;
    public FollowCamera FollowCamera;
    public HudView Hud;
    public MoveStick MoveStick;
    public bool EnabledInput;
    public int AttackCooldownMs
    {
        get => _attack.CooldownMs;
        set => _attack.CooldownMs = value;
    }

    private readonly AttackHold _attack = new AttackHold();
    private readonly MoveHold _move = new MoveHold();

    private void Update()
    {
        if (!CanReadInput())
        {
            return;
        }

        TrackHover();
        TryMove();
        TryAttack();
    }

    private bool CanReadInput()
    {
        return EnabledInput && WorldCamera != null && World != null && PointerSample.Available();
    }

    private void TrackHover()
    {
        World.NamePlates.SetHovered(FindTarget());
    }

    private void TryMove()
    {
        var held = TryDestination(out var point);
        if (!_move.TrySample(held, point, out var sendMove, out var sendStop))
        {
            return;
        }

        if (sendStop)
        {
            StopRequested?.Invoke();
            return;
        }

        if (sendMove)
        {
            MoveRequested?.Invoke(point);
        }
    }

    private bool TryDestination(out Vector3 point)
    {
        point = Vector3.zero;
        if (MoveStick != null && MoveStick.Held)
        {
            return TryStickGoal(out point);
        }

        return TryPointerGoal(out point);
    }

    private bool TryStickGoal(out Vector3 point)
    {
        point = Vector3.zero;
        if (!CanUseStick())
        {
            return false;
        }

        return TryStickBodyGoal(out point);
    }

    private bool CanUseStick()
    {
        return MoveStick != null && FollowCamera != null;
    }

    private bool TryStickBodyGoal(out Vector3 point)
    {
        point = Vector3.zero;
        if (!World.TryGetLocalBody(out var body))
        {
            return false;
        }

        return MoveStick.TryGoal(body, FollowCamera.Yaw, out point);
    }

    private bool TryPointerGoal(out Vector3 point)
    {
        point = Vector3.zero;
        if (!PointerSample.TryRead(out var screen, out var held, out _) || !held)
        {
            return false;
        }

        if (Blocked(screen))
        {
            return false;
        }

        var ray = WorldCamera.ScreenPointToRay(screen);
        if (!Physics.Raycast(ray, out var hit) || hit.collider.gameObject.name != "Ground")
        {
            return false;
        }

        point = hit.point;
        return true;
    }

    private bool Blocked(Vector2 screen)
    {
        if (MoveStick != null && MoveStick.Blocks(screen))
        {
            return true;
        }

        return Hud != null && Hud.BlocksPointer(screen);
    }

    private void TryAttack()
    {
        if (!_attack.TryBeginSwing(IsHoldingAttack(), IsCameraDragging(), FindTarget(), out var targetId))
        {
            return;
        }

        AttackRequested?.Invoke(targetId);
    }

    private int? FindTarget()
    {
        if (!PointerSample.TryRead(out var screen, out _, out _))
        {
            return null;
        }

        var ray = WorldCamera.ScreenPointToRay(screen);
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
