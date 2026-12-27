using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class CharacterInfo
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte Gender { get; set; }
        public byte Skin { get; set; }
        public byte EyeColor { get; set; }
        public byte HairColor { get; set; }
        public byte HairStyle { get; set; }
        public int Level { get; set; }
        public long Experience { get; set; }
        public float X { get; set; }
        public float Z { get; set; }

        public void Write(PacketWriter writer)
        {
            writer.WriteInt(Id);
            writer.WriteString(Name);
            writer.WriteByte(Gender);
            writer.WriteByte(Skin);
            writer.WriteByte(EyeColor);
            writer.WriteByte(HairColor);
            writer.WriteByte(HairStyle);
            writer.WriteInt(Level);
            writer.WriteLong(Experience);
            writer.WriteFloat(X);
            writer.WriteFloat(Z);
        }

        public static CharacterInfo Read(PacketReader reader)
        {
            return new CharacterInfo
            {
                Id = reader.ReadInt(),
                Name = reader.ReadString(),
                Gender = reader.ReadByte(),
                Skin = reader.ReadByte(),
                EyeColor = reader.ReadByte(),
                HairColor = reader.ReadByte(),
                HairStyle = reader.ReadByte(),
                Level = reader.ReadInt(),
                Experience = reader.ReadLong(),
                X = reader.ReadFloat(),
                Z = reader.ReadFloat()
            };
        }
    }
}
