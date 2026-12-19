using UnityEngine;

public readonly struct CombatTextRequest
{
    public readonly Vector3 WorldPosition;
    public readonly int Amount;
    public readonly DamageType Type;
    public readonly Transform Follow;

    public CombatTextRequest(Vector3 worldPosition, int amount, DamageType type, Transform follow)
    {
        WorldPosition = worldPosition;
        Amount = amount;
        Type = type;
        Follow = follow;
    }
}
