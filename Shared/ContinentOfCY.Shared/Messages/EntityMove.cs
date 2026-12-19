using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class EntityMove
    {
        public int EntityId { get; set; }
        public float X { get; set; }
        public float Z { get; set; }
        public float Yaw { get; set; }

        public void Write(PacketWriter writer)
        {
            writer.WriteInt(EntityId);
            writer.WriteFloat(X);
            writer.WriteFloat(Z);
            writer.WriteFloat(Yaw);
        }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            Write(writer);
            return writer.ToPayload();
        }

        public static EntityMove FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new EntityMove
            {
                EntityId = reader.ReadInt(),
                X = reader.ReadFloat(),
                Z = reader.ReadFloat(),
                Yaw = reader.ReadFloat()
            };
        }
    }
}
