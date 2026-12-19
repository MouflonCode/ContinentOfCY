using UnityEngine;

public static class PlaceholderPrimitive
{
    public static Transform Create(Transform parent, string name, PrimitiveType type)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        StripCollider(part);
        AppearanceTint.ApplyLit(part, Color.white);
        return part.transform;
    }

    public static Transform Place(Transform part, Vector3 local, Vector3 scale)
    {
        part.localPosition = local;
        part.localScale = scale;
        return part;
    }

    public static Transform Empty(Transform parent, string name)
    {
        var part = new GameObject(name).transform;
        part.SetParent(parent, false);
        part.localPosition = Vector3.zero;
        part.localRotation = Quaternion.identity;
        part.localScale = Vector3.one;
        return part;
    }

    private static void StripCollider(GameObject part)
    {
        var collider = part.GetComponent<Collider>();
        if (collider != null)
        {
            RuntimeDestroy.Kill(collider);
        }
    }
}
