using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class MoveIntent
    {
        public float X { get; set; }
        public float Z { get; set; }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteFloat(X);
            writer.WriteFloat(Z);
            return writer.ToPayload();
        }

        public static MoveIntent FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new MoveIntent { X = reader.ReadFloat(), Z = reader.ReadFloat() };
        }
    }

    public sealed class AttackIntent
    {
        public int TargetId { get; set; }
        public int SkillId { get; set; }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteInt(TargetId);
            writer.WriteInt(SkillId);
            return writer.ToPayload();
        }

        public static AttackIntent FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new AttackIntent { TargetId = reader.ReadInt(), SkillId = reader.ReadInt() };
        }
    }

    public sealed class ChatSend
    {
        public string Text { get; set; } = string.Empty;

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteString(Text);
            return writer.ToPayload();
        }

        public static ChatSend FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new ChatSend { Text = reader.ReadString() };
        }
    }
}
