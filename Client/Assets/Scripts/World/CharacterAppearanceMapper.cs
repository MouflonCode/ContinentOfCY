using ContinentOfCY.Shared.Messages;

public static class CharacterAppearanceMapper
{
    public static CharacterAppearanceData From(EntitySpawn spawn)
    {
        return FromSpawn(spawn);
    }

    public static CharacterAppearanceData From(CharacterInfo character)
    {
        return FromCharacter(character);
    }

    private static CharacterAppearanceData FromSpawn(EntitySpawn spawn)
    {
        var data = new CharacterAppearanceData();
        data.Gender = spawn.Gender;
        data.Skin = spawn.Skin;
        data.EyeColor = spawn.EyeColor;
        data.HairColor = spawn.HairColor;
        data.HairStyle = spawn.HairStyle;
        return data;
    }

    private static CharacterAppearanceData FromCharacter(CharacterInfo character)
    {
        var data = new CharacterAppearanceData();
        data.Gender = character.Gender;
        data.Skin = character.Skin;
        data.EyeColor = character.EyeColor;
        data.HairColor = character.HairColor;
        data.HairStyle = character.HairStyle;
        return data;
    }
}
