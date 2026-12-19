using UnityEngine;

public static class AppearanceCatalogDefaults
{
    public const int SwatchCount = 5;

    public static readonly string[] SkinNames = { "Pale", "Fair", "Tan", "Brown", "Deep" };
    public static readonly string[] EyeNames = { "Brown", "Blue", "Green", "Gray", "Amber" };
    public static readonly string[] HairNames = { "Black", "Brown", "Blonde", "Red", "White" };

    public static readonly Color[] Skin =
    {
        new Color(0.96f, 0.84f, 0.74f),
        new Color(0.90f, 0.72f, 0.58f),
        new Color(0.76f, 0.56f, 0.40f),
        new Color(0.52f, 0.34f, 0.24f),
        new Color(0.32f, 0.20f, 0.14f)
    };

    public static readonly Color[] Eyes =
    {
        new Color(0.35f, 0.22f, 0.12f),
        new Color(0.25f, 0.45f, 0.78f),
        new Color(0.28f, 0.58f, 0.32f),
        new Color(0.55f, 0.58f, 0.62f),
        new Color(0.78f, 0.52f, 0.18f)
    };

    public static readonly Color[] Hair =
    {
        new Color(0.08f, 0.07f, 0.07f),
        new Color(0.32f, 0.20f, 0.10f),
        new Color(0.86f, 0.74f, 0.38f),
        new Color(0.62f, 0.18f, 0.12f),
        new Color(0.90f, 0.90f, 0.88f)
    };
}
