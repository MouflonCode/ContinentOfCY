using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class ChatBroadcast
    {
        public string Sender { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteString(Sender);
            writer.WriteString(Text);
            return writer.ToPayload();
        }

        public static ChatBroadcast FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new ChatBroadcast
            {
                Sender = reader.ReadString(),
                Text = reader.ReadString()
            };
        }
    }
}
