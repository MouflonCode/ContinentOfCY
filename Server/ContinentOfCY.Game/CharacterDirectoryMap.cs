using ContinentOfCY.Persistence.Entities;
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
            HairStyle = entity.HairStyle,
            Level = entity.Level,
            X = entity.X,
            Z = entity.Z
        };
    }
}
