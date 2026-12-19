using UnityEngine;

public sealed class PlaceholderAppearanceParts
{
    private const float EyeSize = 0.16f;
    private const float PupilSize = 0.07f;
    public static readonly Color PupilColor = new Color(0.05f, 0.05f, 0.06f);

    public Transform Body;
    public Transform LeftEye;
    public Transform RightEye;
    public Transform LeftPupil;
    public Transform RightPupil;
    public PlaceholderHairWigs Hair;

    public static PlaceholderAppearanceParts Build(Transform parent)
    {
        var parts = new PlaceholderAppearanceParts();
        parts.Body = PlaceholderPrimitive.Create(parent, "Body", PrimitiveType.Capsule);
        parts.LeftEye = CreateEye(parent, "LeftEye");
        parts.RightEye = CreateEye(parent, "RightEye");
        parts.LeftPupil = CreatePupil(parent, "LeftPupil");
        parts.RightPupil = CreatePupil(parent, "RightPupil");
        parts.Hair = PlaceholderHairWigs.Build(parent);
        parts.ApplyLook(new CharacterAppearanceData());
        return parts;
    }

    public void ApplyLook(CharacterAppearanceData data)
    {
        ApplyProportions(data.Gender);
        Hair.Show(data.HairStyle);
    }

    public void SetVisible(VisualMaskFlags mask)
    {
        Body.gameObject.SetActive((mask & VisualMaskFlags.HideTorso) == 0);
        SetEyes((mask & VisualMaskFlags.HideEyes) == 0);
        Hair.Root.gameObject.SetActive((mask & VisualMaskFlags.HideHair) == 0);
    }

    private void ApplyProportions(byte gender)
    {
        Body.localScale = BodyScale(gender);
        Hair.Root.localPosition = new Vector3(0f, HairHeight(gender), 0f);
        PlaceEye(LeftEye, LeftPupil, EyeOffset(gender, -1f));
        PlaceEye(RightEye, RightPupil, EyeOffset(gender, 1f));
    }

    private void SetEyes(bool visible)
    {
        LeftEye.gameObject.SetActive(visible);
        RightEye.gameObject.SetActive(visible);
        LeftPupil.gameObject.SetActive(visible);
        RightPupil.gameObject.SetActive(visible);
    }

    private static void PlaceEye(Transform eye, Transform pupil, Vector3 offset)
    {
        eye.localPosition = offset;
        pupil.localPosition = offset + new Vector3(0f, 0f, EyeSize * 0.38f);
    }

    private static Transform CreateEye(Transform parent, string name)
    {
        return PlaceholderPrimitive.Place(
            PlaceholderPrimitive.Create(parent, name, PrimitiveType.Sphere),
            Vector3.zero,
            Vector3.one * EyeSize);
    }

    private static Transform CreatePupil(Transform parent, string name)
    {
        var pupil = PlaceholderPrimitive.Place(
            PlaceholderPrimitive.Create(parent, name, PrimitiveType.Sphere),
            Vector3.zero,
            Vector3.one * PupilSize);
        AppearanceTint.Apply(pupil.GetComponent<Renderer>(), PupilColor);
        return pupil;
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
        var scale = BodyScale(gender);
        var y = gender == 1 ? 0.56f : 0.62f;
        var z = 0.50f * scale.z + 0.03f;
        return new Vector3(0.14f * scale.x * side, y, z);
    }
}
