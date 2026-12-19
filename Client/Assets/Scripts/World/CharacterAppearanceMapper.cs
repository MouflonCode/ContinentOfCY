using ContinentOfCY.Shared.Messages;

public static class CharacterAppearanceMapper
{
    public static CharacterAppearanceData From(EntitySpawn spawn)
    {
        return FromBytes(spawn.Gender, spawn.Skin, spawn.EyeColor, spawn.HairColor);
    }

    public static CharacterAppearanceData From(CharacterInfo character)
    {
        return FromBytes(character.Gender, character.Skin, character.EyeColor, character.HairColor);
    }

    public static CharacterAppearanceData FromBytes(byte gender, byte skin, byte eyeColor, byte hairColor)
    {
        return new CharacterAppearanceData
        {
            Gender = gender,
            Skin = skin,
            EyeColor = eyeColor,
            HairColor = hairColor,
            HairStyleIndex = 0
        };
    }
}
