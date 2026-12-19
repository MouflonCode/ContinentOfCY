using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class EnterWorldResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string EnterToken { get; set; } = string.Empty;
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteBool(Success);
            writer.WriteString(Message);
            writer.WriteString(EnterToken);
            writer.WriteString(Host);
            writer.WriteInt(Port);
            return writer.ToPayload();
        }

        public static EnterWorldResponse FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new EnterWorldResponse
            {
                Success = reader.ReadBool(),
                Message = reader.ReadString(),
                EnterToken = reader.ReadString(),
                Host = reader.ReadString(),
                Port = reader.ReadInt()
            };
        }
    }
}
