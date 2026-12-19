using System;
using ContinentOfCY.Shared.Combat;
using UnityEngine;

public sealed class ClickInput : MonoBehaviour
{
    public event Action<Vector3> MoveRequested;
    public event Action StopRequested;
    public event Action<int, int> AttackRequested;
    public WorldView World;
    public Camera WorldCamera;
    public FollowCamera FollowCamera;
    public HudView Hud;
    public MoveStick MoveStick;
    public bool EnabledInput;
    public int AttackCooldownMs { get; set; } = CombatTiming.DefaultAttackCooldownMs;

    private readonly MoveHold _move = new MoveHold();
    private readonly CombatLock _lock = new CombatLock();

    private void Update()
    {
        if (!CanReadInput())
        {
            return;
        }

        TrackHover();
        TryMove();
        TryAttack();
        PredictChase();
    }

    public void ClearLock()
    {
        _lock.Clear();
    }

    public void DropLockIfTarget(int entityId)
    {
        if (!Holds(entityId))
        {
            return;
        }

        ReleaseLock();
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
            _lock.Clear();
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

        if (Blocked(screen) || FindTarget().HasValue)
        {
            return false;
        }

        var ray = WorldCamera.ScreenPointToRay(screen);
        return GroundGoal.TryRead(ray, out point);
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
        if (!TryAttackPress(out var skillId) || Blocked(PointerScreen()))
        {
            return;
        }

        var targetId = FindTarget();
        if (!targetId.HasValue)
        {
            return;
        }

        _lock.Begin(targetId.Value, skillId);
        AttackRequested?.Invoke(targetId.Value, skillId);
    }

    private bool TryAttackPress(out int skillId)
    {
        skillId = 0;
        if (LeftPressedOnWorld())
        {
            var stance = Hud != null ? Hud.Stance : WeaponStance.Unarmed;
            skillId = StandardAttack.SkillFor(stance);
            return true;
        }

        if (RightPressedOnWorld())
        {
            skillId = Hud != null ? Hud.SelectedSkillId : CharacterSkills.DefaultSelected();
            return true;
        }

        return false;
    }

    private bool LeftPressedOnWorld()
    {
        return PointerSample.TryRead(out var screen, out _, out var pressed)
            && pressed
            && !Blocked(screen);
    }

    private bool RightPressedOnWorld()
    {
        return FollowCamera != null
            && FollowCamera.RightButtonPressed
            && PointerSample.TryRead(out var screen, out _, out _)
            && !Blocked(screen);
    }

    private Vector2 PointerScreen()
    {
        return PointerSample.TryRead(out var screen, out _, out _) ? screen : Vector2.zero;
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

    private void PredictChase()
    {
        if (!_lock.Active)
        {
            World.EndLocalGuard();
            return;
        }

        if (!World.IsLivingTarget(_lock.TargetId))
        {
            ReleaseLock();
            return;
        }

        World.PredictLocalChase(_lock);
    }

    private bool Holds(int entityId)
    {
        return _lock.Active && _lock.TargetId == entityId;
    }

    private void ReleaseLock()
    {
        ClearLock();
        World.PredictLocalStop();
    }
}
