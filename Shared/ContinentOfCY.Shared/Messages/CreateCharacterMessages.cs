using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class CreateCharacterRequest
    {
        public string SessionToken { get; set; } = string.Empty;
        public int GameServerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte Gender { get; set; }
        public byte Skin { get; set; }
        public byte EyeColor { get; set; }
        public byte HairColor { get; set; }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteString(SessionToken);
            writer.WriteInt(GameServerId);
            writer.WriteString(Name);
            writer.WriteByte(Gender);
            writer.WriteByte(Skin);
            writer.WriteByte(EyeColor);
            writer.WriteByte(HairColor);
            return writer.ToPayload();
        }

        public static CreateCharacterRequest FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new CreateCharacterRequest
            {
                SessionToken = reader.ReadString(),
                GameServerId = reader.ReadInt(),
                Name = reader.ReadString(),
                Gender = reader.ReadByte(),
                Skin = reader.ReadByte(),
                EyeColor = reader.ReadByte(),
                HairColor = reader.ReadByte()
            };
        }
    }

    public sealed class CreateCharacterResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public CharacterInfo Character { get; set; } = new CharacterInfo();

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteBool(Success);
            writer.WriteString(Message);
            Character.Write(writer);
            return writer.ToPayload();
        }

        public static CreateCharacterResponse FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new CreateCharacterResponse
            {
                Success = reader.ReadBool(),
                Message = reader.ReadString(),
                Character = CharacterInfo.Read(reader)
            };
        }
    }
}
