using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class EntityDespawn
    {
        public int EntityId { get; set; }

        public void Write(PacketWriter writer)
        {
            writer.WriteInt(EntityId);
        }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            Write(writer);
            return writer.ToPayload();
        }

        public static EntityDespawn FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new EntityDespawn { EntityId = reader.ReadInt() };
        }
    }
}
