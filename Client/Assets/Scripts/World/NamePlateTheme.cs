using UnityEngine;

public sealed class NamePlateTheme
{
    public string Name { get; set; } = string.Empty;
    public bool ShowBack { get; set; }
    public bool ShowShadow { get; set; }
    public bool ShowOutline { get; set; }
    public bool ShowAccent { get; set; }
    public Color BackColor { get; set; }
    public Color PlayerText { get; set; }
    public Color MonsterText { get; set; }
    public Color PlayerAccent { get; set; }
    public Color MonsterAccent { get; set; }
    public float CharacterSize { get; set; }

    public Color TextColor(bool alwaysVisible)
    {
        return alwaysVisible ? PlayerText : MonsterText;
    }

    public Color AccentColor(bool alwaysVisible)
    {
        return alwaysVisible ? PlayerAccent : MonsterAccent;
    }
}
