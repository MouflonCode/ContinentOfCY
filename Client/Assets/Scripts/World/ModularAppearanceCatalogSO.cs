using ContinentOfCY.Shared.Appearance;
using UnityEngine;

[CreateAssetMenu(menuName = "Continent Of CY/Modular Appearance Catalog", fileName = "ModularAppearanceCatalog")]
public sealed class ModularAppearanceCatalogSO : ScriptableObject
{
    private const string ResourcePath = "ModularAppearanceCatalog";

    public GameObject MaleBody;
    public GameObject FemaleBody;
    public Mesh MaleHead;
    public Mesh FemaleHead;
    public GameObject MaleOutfit;
    public GameObject FemaleOutfit;
    public GameObject HairBuzzed;
    public GameObject HairBuzzedFemale;
    public GameObject HairParted;
    public GameObject HairPartedFemale;
    public GameObject HairLong;
    public GameObject HairBuns;
    public GameObject HairBeard;
    public Texture MaleLight;
    public Texture MaleDark;
    public Texture FemaleLight;
    public Texture FemaleDark;
    public Texture MaleOutfitSkin;
    public Texture FemaleOutfitSkin;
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

    public bool HasOutfits()
    {
        return MaleOutfit != null && FemaleOutfit != null && MaleHead != null && FemaleHead != null;
    }

    public GameObject Body(byte gender)
    {
        return gender == 1 ? FemaleBody : MaleBody;
    }

    public Mesh Head(byte gender)
    {
        return gender == 1 ? FemaleHead : MaleHead;
    }

    public GameObject Outfit(byte gender)
    {
        return gender == 1 ? FemaleOutfit : MaleOutfit;
    }

    public Texture OutfitSkin(byte gender)
    {
        return gender == 1 ? FemaleOutfitSkin : MaleOutfitSkin;
    }

    public GameObject Hair(byte gender, byte style)
    {
        style = AppearanceHairStyles.Clamp(gender, style);
        if (style == 1)
        {
            return PartHair(gender);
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

    private GameObject PartHair(byte gender)
    {
        if (gender == 1 && HairPartedFemale != null)
        {
            return HairPartedFemale;
        }

        return HairParted;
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
