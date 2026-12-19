using UnityEngine;

public static class TargetPicker
{
    public static int? Find(Ray ray, int localPlayerId)
    {
        var hits = Physics.RaycastAll(ray);
        int? bestId = null;
        var bestDistance = float.MaxValue;
        for (var i = 0; i < hits.Length; i++)
        {
            Consider(hits[i], localPlayerId, ref bestId, ref bestDistance);
        }

        return bestId;
    }

    private static void Consider(RaycastHit hit, int localPlayerId, ref int? bestId, ref float bestDistance)
    {
        if (!TryTarget(hit, localPlayerId, out var entityId) || hit.distance >= bestDistance)
        {
            return;
        }

        bestDistance = hit.distance;
        bestId = entityId;
    }

    private static bool TryTarget(RaycastHit hit, int localPlayerId, out int entityId)
    {
        entityId = 0;
        var pick = hit.collider.GetComponentInParent<EntityPickVolume>();
        if (!CanPick(pick, localPlayerId))
        {
            return false;
        }

        entityId = pick.EntityId;
        return true;
    }

    private static bool CanPick(EntityPickVolume pick, int localPlayerId)
    {
        return pick != null && pick.Targetable && pick.EntityId != localPlayerId;
    }
}
