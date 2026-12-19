using UnityEngine;

public sealed class PlaceholderAppearanceParts
{
    public Transform Body;
    public Transform LeftEye;
    public Transform RightEye;
    public Transform Hair;

    public static PlaceholderAppearanceParts Build(Transform parent)
    {
        var parts = new PlaceholderAppearanceParts();
        parts.Body = Create(parent, "Body", PrimitiveType.Capsule);
        parts.LeftEye = Place(Create(parent, "LeftEye", PrimitiveType.Sphere), new Vector3(-0.12f, 0.62f, 0.28f), Vector3.one * 0.12f);
        parts.RightEye = Place(Create(parent, "RightEye", PrimitiveType.Sphere), new Vector3(0.12f, 0.62f, 0.28f), Vector3.one * 0.12f);
        parts.Hair = Place(Create(parent, "Hair", PrimitiveType.Sphere), new Vector3(0f, 0.92f, 0f), new Vector3(0.55f, 0.28f, 0.55f));
        return parts;
    }

    public void ApplyProportions(byte gender)
    {
        Body.localScale = BodyScale(gender);
        Hair.localPosition = new Vector3(0f, HairHeight(gender), 0f);
        LeftEye.localPosition = EyeOffset(gender, -1f);
        RightEye.localPosition = EyeOffset(gender, 1f);
    }

    public void SetVisible(VisualMaskFlags mask)
    {
        Body.gameObject.SetActive((mask & VisualMaskFlags.HideTorso) == 0);
        SetEyes((mask & VisualMaskFlags.HideEyes) == 0);
        Hair.gameObject.SetActive((mask & VisualMaskFlags.HideHair) == 0);
    }

    private void SetEyes(bool visible)
    {
        LeftEye.gameObject.SetActive(visible);
        RightEye.gameObject.SetActive(visible);
    }

    private static Vector3 BodyScale(byte gender)
    {
        return gender == 1 ? new Vector3(0.86f, 0.94f, 0.86f) : new Vector3(1f, 1f, 1f);
    }

    private static float HairHeight(byte gender)
    {
        return gender == 1 ? 0.86f : 0.92f;
    }

    private static Vector3 EyeOffset(byte gender, float side)
    {
        var y = gender == 1 ? 0.56f : 0.62f;
        return new Vector3(0.12f * side, y, 0.28f);
    }

    private static Transform Place(Transform part, Vector3 local, Vector3 scale)
    {
        part.localPosition = local;
        part.localScale = scale;
        return part;
    }

    private static Transform Create(Transform parent, string name, PrimitiveType type)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        StripCollider(part);
        AppearanceTint.ApplyLit(part, Color.white);
        return part.transform;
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
