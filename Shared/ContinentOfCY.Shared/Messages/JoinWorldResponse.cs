using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class JoinWorldResponse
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

        public static JoinWorldResponse FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new JoinWorldResponse
            {
                Success = reader.ReadBool(),
                Message = reader.ReadString(),
                Character = CharacterInfo.Read(reader)
            };
        }
    }
}
