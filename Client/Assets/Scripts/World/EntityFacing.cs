using UnityEngine;

public static class EntityFacing
{
    public static Quaternion Rotation(float yaw)
    {
        return Quaternion.Euler(0f, yaw * Mathf.Rad2Deg, 0f);
    }

    public static void Snap(Transform body, float yaw)
    {
        body.rotation = Rotation(yaw);
    }

    public static void Turn(Transform body, float yaw, float blend)
    {
        body.rotation = Quaternion.Slerp(body.rotation, Rotation(yaw), blend);
    }

    public static void Look(Transform body, Vector3 target, float blend)
    {
        var offset = target - body.position;
        offset.y = 0f;
        if (offset.sqrMagnitude < 0.0001f)
        {
            return;
        }

        var look = Quaternion.LookRotation(offset.normalized, Vector3.up);
        body.rotation = Quaternion.Slerp(body.rotation, look, blend);
    }
}
