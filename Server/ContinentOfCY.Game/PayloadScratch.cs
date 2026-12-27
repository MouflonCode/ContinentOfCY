using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class PayloadScratch
{
    private readonly EntityMove _move = new();
    private readonly EntitySpawn _spawn = new();
    private readonly EntityDespawn _despawn = new();

    public PacketWriter Writer { get; } = new();

    public PacketWriter WriteMove(WorldEntity entity)
    {
        Writer.Reset();
        _move.EntityId = entity.Id;
        _move.X = entity.X;
        _move.Z = entity.Z;
        _move.Yaw = entity.Yaw;
        _move.Write(Writer);
        return Writer;
    }

    public PacketWriter WriteSpawn(WorldEntity entity)
    {
        Writer.Reset();
        CopySpawn(entity);
        _spawn.Write(Writer);
        return Writer;
    }

    public PacketWriter WriteDespawn(int entityId)
    {
        Writer.Reset();
        _despawn.EntityId = entityId;
        _despawn.Write(Writer);
        return Writer;
    }

    public PacketWriter WriteCombat(CombatEvent combat)
    {
        Writer.Reset();
        combat.Write(Writer);
        return Writer;
    }

    public PacketWriter WriteShot(ProjectileEvent shot)
    {
        Writer.Reset();
        shot.Write(Writer);
        return Writer;
    }

    public PacketWriter WriteExp(ExperienceEvent gain)
    {
        Writer.Reset();
        gain.Write(Writer);
        return Writer;
    }

    private void CopySpawn(WorldEntity entity)
    {
        _spawn.EntityId = entity.Id;
        _spawn.Kind = entity.Kind;
        _spawn.Name = entity.Name;
        _spawn.X = entity.X;
        _spawn.Z = entity.Z;
        _spawn.Hp = entity.Hp;
        _spawn.MaxHp = entity.MaxHp;
        _spawn.Gender = entity.Gender;
        _spawn.Skin = entity.Skin;
        _spawn.EyeColor = entity.EyeColor;
        _spawn.HairColor = entity.HairColor;
        _spawn.HairStyle = entity.HairStyle;
        _spawn.Yaw = entity.Yaw;
    }
}
