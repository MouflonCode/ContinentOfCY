using ContinentOfCY.Shared.Combat;
using UnityEngine;

public sealed class AttackHold
{
    private float _nextAttackTime;
    private bool _firedThisHold;

    public int CooldownMs { get; set; } = CombatTiming.DefaultAttackCooldownMs;
    public int SelectedSkillId { get; set; } = SkillId.BasicAttack;

    public bool TryBeginSwing(bool holding, bool dragging, int? targetId, out int swingTarget)
    {
        swingTarget = 0;
        if (!holding)
        {
            _firedThisHold = false;
            return false;
        }

        if (!CanSwing(dragging, targetId))
        {
            return false;
        }

        swingTarget = targetId.Value;
        _firedThisHold = true;
        _nextAttackTime = Time.unscaledTime + CooldownSeconds();
        return true;
    }

    private bool CanSwing(bool dragging, int? targetId)
    {
        return !dragging && targetId.HasValue && Time.unscaledTime >= _nextAttackTime && RepeatAllowed();
    }

    private bool RepeatAllowed()
    {
        return SkillCatalog.RepeatWhileHeld(SelectedSkillId) || !_firedThisHold;
    }

    private float CooldownSeconds()
    {
        var cooldownMs = CooldownMs < 1 ? CombatTiming.DefaultAttackCooldownMs : CooldownMs;
        return cooldownMs / 1000f;
    }
}
