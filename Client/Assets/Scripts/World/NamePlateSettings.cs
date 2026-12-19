using System;
using UnityEngine;

public static class NamePlateSettings
{
    private const string StylePref = "cy.nameplate.style";
    private const string SizePref = "cy.nameplate.size";
    private static readonly float[] Scales = { 0.85f, 1f, 1.2f };
    private static readonly string[] SizeNames = { "S", "M", "L" };
    private static bool _loaded;
    private static int _style;
    private static int _size = 1;

    public static event Action Changed;
    public static NamePlateTheme Theme => NamePlateThemes.At(_style);
    public static float Scale => Scales[_size];
    public static string StyleName => Theme.Name;
    public static string SizeName => SizeNames[_size];

    public static void Load()
    {
        if (_loaded)
        {
            return;
        }

        _style = Mathf.Clamp(PlayerPrefs.GetInt(StylePref, 0), 0, NamePlateThemes.All.Length - 1);
        _size = Mathf.Clamp(PlayerPrefs.GetInt(SizePref, 1), 0, Scales.Length - 1);
        _loaded = true;
    }

    public static void CycleStyle()
    {
        Load();
        _style = (_style + 1) % NamePlateThemes.All.Length;
        Save();
    }

    public static void CycleSize()
    {
        Load();
        _size = (_size + 1) % Scales.Length;
        Save();
    }

    private static void Save()
    {
        PlayerPrefs.SetInt(StylePref, _style);
        PlayerPrefs.SetInt(SizePref, _size);
        Changed?.Invoke();
    }
}
