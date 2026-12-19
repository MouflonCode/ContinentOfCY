using UnityEngine;

public static class NamePlateThemes
{
    public static readonly NamePlateTheme[] All =
    {
        Mu(),
        Card(),
        Classic()
    };

    public static NamePlateTheme At(int index)
    {
        return All[Mathf.Clamp(index, 0, All.Length - 1)];
    }

    private static NamePlateTheme Mu()
    {
        return new NamePlateTheme
        {
            Name = "Mu",
            ShowBack = true,
            ShowShadow = false,
            ShowOutline = false,
            ShowAccent = false,
            BackColor = new Color(0.03f, 0.04f, 0.06f, 0.48f),
            PlayerText = new Color(0.31f, 0.78f, 0.91f),
            MonsterText = new Color(1f, 0.86f, 0.28f),
            CharacterSize = 0.045f
        };
    }

    private static NamePlateTheme Card()
    {
        return new NamePlateTheme
        {
            Name = "Card",
            ShowBack = true,
            ShowShadow = true,
            ShowOutline = false,
            ShowAccent = true,
            BackColor = new Color(0.06f, 0.07f, 0.09f, 0.52f),
            PlayerText = new Color(0.95f, 0.97f, 1f),
            MonsterText = new Color(1f, 0.84f, 0.38f),
            PlayerAccent = new Color(0.45f, 0.78f, 1f, 0.85f),
            MonsterAccent = new Color(1f, 0.55f, 0.22f, 0.85f),
            CharacterSize = 0.048f
        };
    }

    private static NamePlateTheme Classic()
    {
        return new NamePlateTheme
        {
            Name = "Classic",
            ShowBack = true,
            ShowShadow = false,
            ShowOutline = false,
            ShowAccent = false,
            BackColor = new Color(0.03f, 0.04f, 0.06f, 0.48f),
            PlayerText = Color.white,
            MonsterText = new Color(1f, 0.86f, 0.28f),
            CharacterSize = 0.05f
        };
    }
}
