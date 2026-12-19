using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class WorldPackets
{
    public static EntitySpawn ToSpawn(WorldEntity entity)
    {
        return new EntitySpawn
        {
            EntityId = entity.Id,
            Kind = entity.Kind,
            Name = entity.Name,
            X = entity.X,
            Z = entity.Z,
            Hp = entity.Hp,
            MaxHp = entity.MaxHp,
            Gender = entity.Gender,
            Skin = entity.Skin,
            EyeColor = entity.EyeColor,
            HairColor = entity.HairColor,
            HairStyle = entity.HairStyle,
            Yaw = entity.Yaw
        };
    }
}
