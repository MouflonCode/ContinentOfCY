using ContinentOfCY.Shared.Appearance;
using UnityEngine;

[CreateAssetMenu(menuName = "Continent Of CY/Modular Appearance Catalog", fileName = "ModularAppearanceCatalog")]
public sealed class ModularAppearanceCatalogSO : ScriptableObject
{
    private const string ResourcePath = "ModularAppearanceCatalog";

    public GameObject MaleBody;
    public GameObject FemaleBody;
    public GameObject HairBuzzed;
    public GameObject HairBuzzedFemale;
    public GameObject HairParted;
    public GameObject HairLong;
    public GameObject HairBuns;
    public GameObject HairBeard;
    public Texture MaleLight;
    public Texture MaleDark;
    public Texture FemaleLight;
    public Texture FemaleDark;
    public AnimationClip Idle;
    public AnimationClip Walk;
    public AnimationClip Run;

    public static ModularAppearanceCatalogSO Load()
    {
        return Resources.Load<ModularAppearanceCatalogSO>(ResourcePath);
    }

    public bool HasBodies()
    {
        return MaleBody != null && FemaleBody != null;
    }

    public GameObject Body(byte gender)
    {
        return gender == 1 ? FemaleBody : MaleBody;
    }

    public GameObject Hair(byte gender, byte style)
    {
        style = AppearanceHairStyles.Clamp(gender, style);
        if (style == 1)
        {
            return HairParted;
        }

        if (style == 2)
        {
            return HairLong;
        }

        if (style == 3)
        {
            return HairBuns;
        }

        if (style == 4)
        {
            return HairBeard;
        }

        return gender == 1 ? HairBuzzedFemale : HairBuzzed;
    }

    public Texture SkinMap(byte gender, byte skin)
    {
        var light = SkinPalette.Depth(skin) <= 2;
        if (gender == 1)
        {
            return light ? FemaleLight : FemaleDark;
        }

        return light ? MaleLight : MaleDark;
    }
}
