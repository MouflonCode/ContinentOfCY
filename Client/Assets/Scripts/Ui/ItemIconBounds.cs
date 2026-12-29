using UnityEngine;

public static class ItemIconBounds
{
    public static bool TryGet(GameObject root, out Bounds bounds)
    {
        bounds = new Bounds();
        var renderers = root.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            return false;
        }

        bounds = renderers[0].bounds;
        Encapsulate(renderers, ref bounds);
        return bounds.size.sqrMagnitude > 0.0001f;
    }

    private static void Encapsulate(Renderer[] renderers, ref Bounds bounds)
    {
        for (var i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }
    }
}
