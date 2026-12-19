using UnityEngine;

[CreateAssetMenu(menuName = "Continent Of CY/Appearance Catalog", fileName = "AppearanceCatalog")]
public sealed class AppearanceCatalogSO : ScriptableObject
{
    private const string ResourcePath = "AppearanceCatalog";

    public Color[] SkinSwatches = AppearanceCatalogDefaults.Skin;
    public Color[] EyeSwatches = AppearanceCatalogDefaults.Eyes;
    public Color[] HairSwatches = AppearanceCatalogDefaults.Hair;
    public string[] SkinNames = AppearanceCatalogDefaults.SkinNames;
    public string[] SkinDepthNames = AppearanceCatalogDefaults.SkinDepthNames;
    public Color[] SkinDepthSwatches = AppearanceCatalogDefaults.SkinDepths;
    public string[] EyeNames = AppearanceCatalogDefaults.EyeNames;
    public string[] HairNames = AppearanceCatalogDefaults.HairNames;
    public string[] HairStyleNames = AppearanceCatalogDefaults.HairStyleNames;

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
        return AppearanceSwatch.ColorAt(SkinSwatches, AppearanceCatalogDefaults.Skin, data.Skin);
    }

    public EyePair Eyes(CharacterAppearanceData data)
    {
        var left = AppearanceSwatch.ColorAt(EyeSwatches, AppearanceCatalogDefaults.Eyes, data.EyeColor);
        if (data.EyeColor != AppearanceCatalogDefaults.HeterochromiaIndex)
        {
            return EyePair.Same(left);
        }

        return new EyePair { Left = left, Right = AppearanceCatalogDefaults.HeterochromiaRight };
    }

    public Color Hair(CharacterAppearanceData data)
    {
        return AppearanceSwatch.ColorAt(HairSwatches, AppearanceCatalogDefaults.Hair, data.HairColor);
    }

    public string SkinName(CharacterAppearanceData data)
    {
        return AppearanceSwatch.NameAt(SkinNames, AppearanceCatalogDefaults.SkinNames, data.Skin);
    }

    public string EyeName(CharacterAppearanceData data)
    {
        return AppearanceSwatch.NameAt(EyeNames, AppearanceCatalogDefaults.EyeNames, data.EyeColor);
    }

    public string HairName(CharacterAppearanceData data)
    {
        return AppearanceSwatch.NameAt(HairNames, AppearanceCatalogDefaults.HairNames, data.HairColor);
    }

    public byte MaxSkin()
    {
        return AppearanceSwatch.MaxIndex(AppearanceCatalogDefaults.SkinCount);
    }

    public byte MaxEyes()
    {
        return AppearanceSwatch.MaxIndex(AppearanceCatalogDefaults.EyeCount);
    }

    public byte MaxHair()
    {
        return AppearanceSwatch.MaxIndex(AppearanceCatalogDefaults.HairCount);
    }

    public byte MaxHairStyle()
    {
        return AppearanceSwatch.MaxIndex(AppearanceCatalogDefaults.HairStyleCount);
    }

    public void EnsureSwatches()
    {
        SkinSwatches = AppearanceSwatch.Colors(SkinSwatches, AppearanceCatalogDefaults.Skin);
        EyeSwatches = AppearanceSwatch.Colors(EyeSwatches, AppearanceCatalogDefaults.Eyes);
        HairSwatches = AppearanceSwatch.Colors(HairSwatches, AppearanceCatalogDefaults.Hair);
        SkinNames = AppearanceSwatch.Names(SkinNames, AppearanceCatalogDefaults.SkinNames);
        SkinDepthNames = AppearanceSwatch.Names(SkinDepthNames, AppearanceCatalogDefaults.SkinDepthNames);
        SkinDepthSwatches = AppearanceSwatch.Colors(SkinDepthSwatches, AppearanceCatalogDefaults.SkinDepths);
        EyeNames = AppearanceSwatch.Names(EyeNames, AppearanceCatalogDefaults.EyeNames);
        HairNames = AppearanceSwatch.Names(HairNames, AppearanceCatalogDefaults.HairNames);
        HairStyleNames = AppearanceSwatch.Names(HairStyleNames, AppearanceCatalogDefaults.HairStyleNames);
    }

    private static AppearanceCatalogSO CreateFallback()
    {
        var catalog = CreateInstance<AppearanceCatalogSO>();
        catalog.EnsureSwatches();
        return catalog;
    }
}
