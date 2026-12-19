using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class EntitySpawn
    {
        public int EntityId { get; set; }
        public byte Kind { get; set; }
        public string Name { get; set; } = string.Empty;
        public float X { get; set; }
        public float Z { get; set; }
        public int Hp { get; set; }
        public int MaxHp { get; set; }
        public byte Gender { get; set; }
        public byte Skin { get; set; }
        public byte EyeColor { get; set; }
        public byte HairColor { get; set; }
        public byte HairStyle { get; set; }
        public float Yaw { get; set; }

        public void Write(PacketWriter writer)
        {
            writer.WriteInt(EntityId);
            writer.WriteByte(Kind);
            writer.WriteString(Name);
            writer.WriteFloat(X);
            writer.WriteFloat(Z);
            writer.WriteInt(Hp);
            writer.WriteInt(MaxHp);
            writer.WriteByte(Gender);
            writer.WriteByte(Skin);
            writer.WriteByte(EyeColor);
            writer.WriteByte(HairColor);
            writer.WriteByte(HairStyle);
            writer.WriteFloat(Yaw);
        }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            Write(writer);
            return writer.ToPayload();
        }

        public static EntitySpawn FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new EntitySpawn
            {
                EntityId = reader.ReadInt(),
                Kind = reader.ReadByte(),
                Name = reader.ReadString(),
                X = reader.ReadFloat(),
                Z = reader.ReadFloat(),
                Hp = reader.ReadInt(),
                MaxHp = reader.ReadInt(),
                Gender = reader.ReadByte(),
                Skin = reader.ReadByte(),
                EyeColor = reader.ReadByte(),
                HairColor = reader.ReadByte(),
                HairStyle = reader.ReadByte(),
                Yaw = reader.ReadFloat()
            };
        }
    }
}
