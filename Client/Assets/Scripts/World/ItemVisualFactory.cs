using UnityEngine;

public static class ItemVisualFactory
{
    public static GameObject Create(ItemVisualEntry entry, Transform socket)
    {
        var visual = entry.Prefab != null ? Object.Instantiate(entry.Prefab) : CreatePrimitive(entry);
        visual.name = "ItemVisual";
        visual.transform.SetParent(socket, false);
        visual.transform.localPosition = entry.LocalPosition;
        visual.transform.localRotation = Quaternion.identity;
        visual.transform.localScale = entry.Scale;
        StripColliders(visual);
        return visual;
    }

    private static GameObject CreatePrimitive(ItemVisualEntry entry)
    {
        var visual = GameObject.CreatePrimitive(entry.Shape);
        AppearanceTint.ApplyLit(visual, entry.Color);
        return visual;
    }

    private static void StripColliders(GameObject visual)
    {
        var colliders = visual.GetComponentsInChildren<Collider>();
        for (var i = 0; i < colliders.Length; i++)
        {
            RuntimeDestroy.Kill(colliders[i]);
        }
    }
}
