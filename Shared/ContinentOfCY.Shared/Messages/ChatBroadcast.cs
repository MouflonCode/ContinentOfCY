using ContinentOfCY.Shared.Chat;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class ChatBroadcast
    {
        public ChatChannel Channel { get; set; }
        public string Sender { get; set; } = string.Empty;
        public string Target { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteByte((byte)Channel);
            writer.WriteString(Sender);
            writer.WriteString(Target);
            writer.WriteString(Text);
            return writer.ToPayload();
        }

        public static ChatBroadcast FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new ChatBroadcast
            {
                Channel = (ChatChannel)reader.ReadByte(),
                Sender = reader.ReadString(),
                Target = reader.ReadString(),
                Text = reader.ReadString()
            };
        }
    }
}
