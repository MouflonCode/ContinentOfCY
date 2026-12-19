using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class EnterWorldRequest
    {
        public string SessionToken { get; set; } = string.Empty;
        public string GameServerKey { get; set; } = string.Empty;
        public int CharacterId { get; set; }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteString(SessionToken);
            writer.WriteString(GameServerKey);
            writer.WriteInt(CharacterId);
            return writer.ToPayload();
        }

        public static EnterWorldRequest FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new EnterWorldRequest
            {
                SessionToken = reader.ReadString(),
                GameServerKey = reader.ReadString(),
                CharacterId = reader.ReadInt()
            };
        }
    }
}
