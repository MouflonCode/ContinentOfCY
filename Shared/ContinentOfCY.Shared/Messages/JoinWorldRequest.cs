using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class JoinWorldRequest
    {
        public string EnterToken { get; set; } = string.Empty;

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteString(EnterToken);
            return writer.ToPayload();
        }

        public static JoinWorldRequest FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new JoinWorldRequest { EnterToken = reader.ReadString() };
        }
    }
}
