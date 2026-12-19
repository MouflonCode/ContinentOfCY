using UnityEngine;

public static class CombatTextHead
{
    public const float Offset = 1.85f;

    public static Vector3 Position(Transform body)
    {
        return body.position + Vector3.up * Offset;
    }
}
