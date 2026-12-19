using UnityEngine;

public static class CombatVfxCatalog
{
    public const string Melee = "vfx.melee";
    public const string Arrow = "vfx.arrow";
    public const string Bolt = "vfx.bolt";
    public const string Beam = "vfx.beam";

    public static bool IsProjectile(string vfxKey)
    {
        return vfxKey == Arrow || vfxKey == Bolt;
    }

    public static Color ColorFor(string vfxKey)
    {
        if (vfxKey == Beam)
        {
            return new Color(0.45f, 0.85f, 1f);
        }

        if (vfxKey == Bolt)
        {
            return new Color(1f, 0.45f, 0.12f);
        }

        if (vfxKey == Arrow)
        {
            return new Color(0.82f, 0.74f, 0.42f);
        }

        return new Color(0.9f, 0.9f, 0.95f);
    }

    public static Vector3 ScaleFor(string vfxKey)
    {
        if (vfxKey == Beam)
        {
            return new Vector3(0.18f, 0.18f, 1f);
        }

        if (vfxKey == Bolt)
        {
            return new Vector3(0.28f, 0.28f, 0.28f);
        }

        if (vfxKey == Arrow)
        {
            return new Vector3(0.08f, 0.08f, 0.55f);
        }

        return new Vector3(0.2f, 0.2f, 0.2f);
    }

    public static PrimitiveType ShapeFor(string vfxKey)
    {
        return vfxKey == Bolt ? PrimitiveType.Sphere : PrimitiveType.Cube;
    }
}
