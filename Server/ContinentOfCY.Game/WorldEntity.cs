namespace ContinentOfCY.Game;

public sealed class WorldEntity
{
    public int Id { get; set; }
    public byte Kind { get; set; }
    public string Name { get; set; } = string.Empty;
    public float X { get; set; }
    public float Z { get; set; }
    public float Yaw { get; set; }
    public float SentYaw { get; set; }
    public float DestX { get; set; }
    public float DestZ { get; set; }
    public float SpawnX { get; set; }
    public float SpawnZ { get; set; }
    public float RoamRadius { get; set; }
    public float AggroRadius { get; set; }
    public float LeashRadius { get; set; }
    public float HomeRadius { get; set; }
    public float MoveSpeed { get; set; }
    public float FieldMoveSeconds { get; set; }
    public int Hp { get; set; }
    public int MaxHp { get; set; }
    public int Mp { get; set; }
    public int MaxMp { get; set; }
    public int Level { get; set; }
    public long Experience { get; set; }
    public int LastHitPlayerId { get; set; }
    public int BaseAttack { get; set; }
    public float DamageRate { get; set; }
    public int Defense { get; set; }
    public int DefenseRate { get; set; }
    public int MagicDefense { get; set; }
    public float ItemRate { get; set; }
    public float MoneyRate { get; set; }
    public int AttackRate { get; set; }
    public bool Present { get; set; }
    public long DiedAtMs { get; set; }
    public byte Gender { get; set; }
    public byte Skin { get; set; }
    public byte EyeColor { get; set; }
    public byte HairColor { get; set; }
    public byte HairStyle { get; set; }
    public int CharacterId { get; set; }
    public long NextAttackMs { get; set; }
    public int AttackSpeedBonusMs { get; set; }
    public byte WeaponStance { get; set; }
}
