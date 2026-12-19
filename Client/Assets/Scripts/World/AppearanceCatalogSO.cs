using UnityEngine;

[CreateAssetMenu(menuName = "Continent Of CY/Appearance Catalog", fileName = "AppearanceCatalog")]
public sealed class AppearanceCatalogSO : ScriptableObject
{
    private const string ResourcePath = "AppearanceCatalog";

    public Color[] SkinSwatches = AppearanceCatalogDefaults.Skin;
    public Color[] EyeSwatches = AppearanceCatalogDefaults.Eyes;
    public Color[] HairSwatches = AppearanceCatalogDefaults.Hair;
    public string[] SkinNames = AppearanceCatalogDefaults.SkinNames;
    public string[] EyeNames = AppearanceCatalogDefaults.EyeNames;
    public string[] HairNames = AppearanceCatalogDefaults.HairNames;

    public static AppearanceCatalogSO LoadOrCreate()
    {
        var loaded = Resources.Load<AppearanceCatalogSO>(ResourcePath);
        if (loaded != null)
        {
            loaded.EnsureSwatches();
            return loaded;
        }

        return CreateFallback();
    }

    public Color Skin(CharacterAppearanceData data)
    {
        return Swatch(SkinSwatches, AppearanceCatalogDefaults.Skin, data.Skin);
    }

    public Color Eyes(CharacterAppearanceData data)
    {
        return Swatch(EyeSwatches, AppearanceCatalogDefaults.Eyes, data.EyeColor);
    }

    public Color Hair(CharacterAppearanceData data)
    {
        return Swatch(HairSwatches, AppearanceCatalogDefaults.Hair, data.HairColor);
    }

    public string SkinName(CharacterAppearanceData data)
    {
        return Name(SkinNames, AppearanceCatalogDefaults.SkinNames, data.Skin);
    }

    public string EyeName(CharacterAppearanceData data)
    {
        return Name(EyeNames, AppearanceCatalogDefaults.EyeNames, data.EyeColor);
    }

    public string HairName(CharacterAppearanceData data)
    {
        return Name(HairNames, AppearanceCatalogDefaults.HairNames, data.HairColor);
    }

    public int MaxIndex()
    {
        return AppearanceCatalogDefaults.SwatchCount - 1;
    }

    public void EnsureSwatches()
    {
        SkinSwatches = Filled(SkinSwatches, AppearanceCatalogDefaults.Skin);
        EyeSwatches = Filled(EyeSwatches, AppearanceCatalogDefaults.Eyes);
        HairSwatches = Filled(HairSwatches, AppearanceCatalogDefaults.Hair);
        SkinNames = Filled(SkinNames, AppearanceCatalogDefaults.SkinNames);
        EyeNames = Filled(EyeNames, AppearanceCatalogDefaults.EyeNames);
        HairNames = Filled(HairNames, AppearanceCatalogDefaults.HairNames);
    }

    private static AppearanceCatalogSO CreateFallback()
    {
        var catalog = CreateInstance<AppearanceCatalogSO>();
        catalog.EnsureSwatches();
        return catalog;
    }

    private static Color Swatch(Color[] values, Color[] fallback, byte index)
    {
        var source = Filled(values, fallback);
        return source[Clamp(index, source.Length)];
    }

    private static string Name(string[] values, string[] fallback, byte index)
    {
        var source = Filled(values, fallback);
        return source[Clamp(index, source.Length)];
    }

    private static Color[] Filled(Color[] values, Color[] fallback)
    {
        return values != null && values.Length > 0 ? values : fallback;
    }

    private static string[] Filled(string[] values, string[] fallback)
    {
        return values != null && values.Length > 0 ? values : fallback;
    }

    private static int Clamp(byte index, int length)
    {
        if (length <= 0)
        {
            return 0;
        }

        return index < length ? index : length - 1;
    }
}
