using System;
using UnityEngine;

public static class CombatTextEvents
{
    public static event Action<CombatTextRequest> Raised;

    public static void RaiseDamage(Vector3 worldPosition, int amount, DamageType type)
    {
        Raise(new CombatTextRequest(worldPosition, amount, type, null));
    }

    public static void RaiseMiss(Vector3 worldPosition)
    {
        Raise(new CombatTextRequest(worldPosition, 0, DamageType.Miss, null));
    }

    public static void Raise(CombatTextRequest request)
    {
        Raised?.Invoke(request);
    }
}
