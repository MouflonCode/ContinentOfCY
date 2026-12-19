using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class EnterWorldRequest
    {
        public string SessionToken { get; set; } = string.Empty;
        public int GameServerId { get; set; }
        public int CharacterId { get; set; }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteString(SessionToken);
            writer.WriteInt(GameServerId);
            writer.WriteInt(CharacterId);
            return writer.ToPayload();
        }

        public static EnterWorldRequest FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new EnterWorldRequest
            {
                SessionToken = reader.ReadString(),
                GameServerId = reader.ReadInt(),
                CharacterId = reader.ReadInt()
            };
        }
    }
}
