using ContinentOfCY.Shared.Messages;
using UnityEngine;

public static class CombatTextMapper
{
    public static bool TryMap(CombatEvent combat, int localPlayerId, Transform target, out CombatTextRequest request)
    {
        request = default;
        if (target == null)
        {
            return false;
        }

        if (combat.AttackerId == localPlayerId)
        {
            request = Dealt(combat, target);
            return true;
        }

        if (combat.TargetId == localPlayerId)
        {
            request = Taken(combat, target);
            return true;
        }

        return false;
    }

    public static CombatTextRequest Miss(Transform target)
    {
        return new CombatTextRequest(CombatTextHead.Position(target), 0, DamageType.Miss, target);
    }

    private static CombatTextRequest Dealt(CombatEvent combat, Transform target)
    {
        if (combat.Damage <= 0)
        {
            return Miss(target);
        }

        return new CombatTextRequest(CombatTextHead.Position(target), combat.Damage, DamageType.Normal, target);
    }

    private static CombatTextRequest Taken(CombatEvent combat, Transform target)
    {
        if (combat.Damage <= 0)
        {
            return Miss(target);
        }

        return new CombatTextRequest(CombatTextHead.Position(target), combat.Damage, DamageType.Incoming, target);
    }
}
