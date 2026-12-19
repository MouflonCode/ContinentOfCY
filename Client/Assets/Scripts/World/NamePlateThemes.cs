using UnityEngine;

public static class NamePlateThemes
{
    public static readonly NamePlateTheme[] All =
    {
        Modern(),
        Minimal(),
        Classic()
    };

    public static NamePlateTheme At(int index)
    {
        return All[Mathf.Clamp(index, 0, All.Length - 1)];
    }

    private static NamePlateTheme Modern()
    {
        return new NamePlateTheme
        {
            Name = "Modern",
            ShowBack = true,
            ShowShadow = true,
            ShowAccent = true,
            BackColor = new Color(0.06f, 0.07f, 0.09f),
            PlayerText = new Color(0.95f, 0.97f, 1f),
            MonsterText = new Color(1f, 0.84f, 0.38f),
            PlayerAccent = new Color(0.45f, 0.78f, 1f),
            MonsterAccent = new Color(1f, 0.55f, 0.22f),
            CharacterSize = 0.11f
        };
    }

    private static NamePlateTheme Minimal()
    {
        return new NamePlateTheme
        {
            Name = "Minimal",
            ShowBack = false,
            ShowShadow = true,
            ShowAccent = false,
            PlayerText = Color.white,
            MonsterText = new Color(1f, 0.9f, 0.55f),
            CharacterSize = 0.1f
        };
    }

    private static NamePlateTheme Classic()
    {
        return new NamePlateTheme
        {
            Name = "Classic",
            ShowBack = false,
            ShowShadow = false,
            ShowAccent = false,
            PlayerText = Color.white,
            MonsterText = new Color(1f, 0.86f, 0.28f),
            CharacterSize = 0.12f
        };
    }
}
