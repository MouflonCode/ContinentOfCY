using UnityEngine;

public static class AppearanceCatalogDefaults
{
    public const int SkinCount = SkinPalette.Count;
    public const int EyeCount = 9;
    public const int HairCount = 5;
    public const int HairStyleCount = 5;
    public const byte HeterochromiaIndex = 8;

    public static readonly string[] SkinDepthNames =
    {
        "Fair", "Light", "LMed", "Medium", "Tan", "Dark", "Deep"
    };

    public static readonly string[][] UndertoneNames =
    {
        new[] { "Cool", "Neut", "Warm" },
        new[] { "Cool", "Neut", "Warm" },
        new[] { "Warm", "Neut", "Olive" },
        new[] { "Warm", "Neut", "Olive" },
        new[] { "Warm", "Gold", "Olive" },
        new[] { "Warm", "Cool", "Neut" },
        new[] { "Cool", "Warm", "Neut" }
    };

    public static readonly string[] SkinNames =
    {
        "Fair Cool", "Fair Neut", "Fair Warm",
        "Light Cool", "Light Neut", "Light Warm",
        "LMed Warm", "LMed Neut", "LMed Olive",
        "Med Warm", "Med Neut", "Med Olive",
        "Tan Warm", "Tan Gold", "Tan Olive",
        "Dark Warm", "Dark Cool", "Dark Neut",
        "Deep Cool", "Deep Warm", "Deep Neut"
    };

    public static readonly string[] EyeNames =
    {
        "Brown", "Blue", "Hazel", "Amber", "Green", "Gray", "Black", "Albino", "Hetero"
    };

    public static readonly string[] HairNames = { "Black", "Brown", "Blonde", "Red", "White" };
    public static readonly string[] HairStyleNames = { "Buzz", "Part", "Long", "Buns", "Beard" };

    public static readonly Color[] SkinDepths =
    {
        Hex(0xFAD1B3),
        Hex(0xEFBF96),
        Hex(0xE5A675),
        Hex(0xD88C4A),
        Hex(0xC8793D),
        Hex(0x9E5829),
        Hex(0x5B3217)
    };

    public static readonly Color[][] UndertoneSwatches =
    {
        new[] { Hex(0xD49085), Hex(0xE1AC8A), Hex(0x8AA0B6) },
        new[] { Hex(0xDAA29E), Hex(0xD8A989), Hex(0xA8B193) },
        new[] { Hex(0xF0AF7C), Hex(0xDEA56F), Hex(0xAA9E6E) },
        new[] { Hex(0xE9A966), Hex(0xC88C4A), Hex(0xAC8C49) },
        new[] { Hex(0xDA8E4F), Hex(0xC28B52), Hex(0xAB8950) },
        new[] { Hex(0xA06444), Hex(0x7C6070), Hex(0xAF7D53) },
        new[] { Hex(0x693920), Hex(0x655A75), Hex(0x867041) }
    };

    public static readonly Color[] Skin =
    {
        Hex(0xEFBFA6), Hex(0xF3C7A8), Hex(0xDBC3B4),
        Hex(0xE9B798), Hex(0xE9B992), Hex(0xDBBB95),
        Hex(0xE8A977), Hex(0xE3A673), Hex(0xD4A473),
        Hex(0xDD9452), Hex(0xD48C4A), Hex(0xCC8C4A),
        Hex(0xCD7F42), Hex(0xC67E43), Hex(0xC07D42),
        Hex(0x9F5B31), Hex(0x945A3D), Hex(0xA36235),
        Hex(0x5F341A), Hex(0x5E3D31), Hex(0x674323)
    };

    public static readonly Color[] Eyes =
    {
        new Color(0.35f, 0.22f, 0.12f),
        new Color(0.25f, 0.45f, 0.78f),
        new Color(0.55f, 0.42f, 0.20f),
        new Color(0.78f, 0.52f, 0.18f),
        new Color(0.28f, 0.58f, 0.32f),
        new Color(0.55f, 0.58f, 0.62f),
        new Color(0.12f, 0.08f, 0.06f),
        new Color(0.78f, 0.32f, 0.38f),
        new Color(0.35f, 0.22f, 0.12f)
    };

    public static readonly Color[] Hair =
    {
        new Color(0.08f, 0.07f, 0.07f),
        new Color(0.32f, 0.20f, 0.10f),
        new Color(0.86f, 0.74f, 0.38f),
        new Color(0.62f, 0.18f, 0.12f),
        new Color(0.90f, 0.90f, 0.88f)
    };

    public static readonly Color HeterochromiaRight = new Color(0.25f, 0.45f, 0.78f);

    private static Color Hex(int rgb)
    {
        var r = ((rgb >> 16) & 0xFF) / 255f;
        var g = ((rgb >> 8) & 0xFF) / 255f;
        var b = (rgb & 0xFF) / 255f;
        return new Color(r, g, b);
    }
}
