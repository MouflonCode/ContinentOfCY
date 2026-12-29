using UnityEngine;

public static class InventoryModelFit
{
    public static readonly Quaternion Pose = Quaternion.Euler(18f, 38f, -22f);
    private const float Fill = 0.9f;

    public static void Place(Transform model, Vector3 center)
    {
        model.SetPositionAndRotation(center, Pose);
        model.localScale = Vector3.one;
        ScaleToCell(model);
        Recenter(model, center);
    }

    private static void ScaleToCell(Transform model)
    {
        if (!ItemIconBounds.TryGet(model.gameObject, out var bounds))
        {
            return;
        }

        var size = Longest(bounds.size);
        if (size <= 0.0001f)
        {
            return;
        }

        model.localScale = Vector3.one * (InventoryModelAtlas.CellWorld * Fill / size);
    }

    private static void Recenter(Transform model, Vector3 center)
    {
        if (!ItemIconBounds.TryGet(model.gameObject, out var bounds))
        {
            return;
        }

        model.position += center - bounds.center;
    }

    private static float Longest(Vector3 size)
    {
        return Mathf.Max(size.x, Mathf.Max(size.y, size.z));
    }
}
