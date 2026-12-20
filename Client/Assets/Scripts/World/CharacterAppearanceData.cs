using ContinentOfCY.Shared.Appearance;

public struct CharacterAppearanceData
{
    public byte Gender;
    public byte Skin;
    public byte EyeColor;
    public byte HairColor;
    public byte HairStyle;

    public CharacterAppearanceData WithGender(byte gender)
    {
        Gender = gender;
        return this;
    }

    public CharacterAppearanceData Cycle(byte field, byte maxInclusive)
    {
        if (field == 0)
        {
            Gender = Next(Gender, 1);
            HairStyle = AppearanceHairStyles.Clamp(Gender, HairStyle);
            return this;
        }

        if (field == 1)
        {
            Skin = Next(Skin, maxInclusive);
            return this;
        }

        if (field == 2)
        {
            EyeColor = Next(EyeColor, maxInclusive);
            return this;
        }

        if (field == 3)
        {
            HairColor = Next(HairColor, maxInclusive);
            return this;
        }

        HairStyle = AppearanceHairStyles.Next(Gender, HairStyle);
        return this;
    }

    private static byte Next(byte value, byte maxInclusive)
    {
        return (byte)(value >= maxInclusive ? 0 : value + 1);
    }
}
