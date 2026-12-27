using ContinentOfCY.Persistence.Entities;
using ContinentOfCY.Shared.Appearance;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class CharacterDirectoryMap
{
    public static CharacterInfo ToInfo(CharacterEntity entity)
    {
        return new CharacterInfo
        {
            Id = entity.Id,
            Name = entity.Name,
            Gender = entity.Gender,
            Skin = entity.Skin,
            EyeColor = entity.EyeColor,
            HairColor = entity.HairColor,
            HairStyle = AppearanceHairStyles.Clamp(entity.Gender, entity.HairStyle),
            Level = entity.Level,
            Experience = entity.Experience,
            X = entity.X,
            Z = entity.Z
        };
    }
}
