using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class ProjectileEvent
    {
        public int AttackerId { get; set; }
        public int TargetId { get; set; }
        public int SkillId { get; set; }
        public int TravelMs { get; set; }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteInt(AttackerId);
            writer.WriteInt(TargetId);
            writer.WriteInt(SkillId);
            writer.WriteInt(TravelMs);
            return writer.ToPayload();
        }

        public static ProjectileEvent FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new ProjectileEvent
            {
                AttackerId = reader.ReadInt(),
                TargetId = reader.ReadInt(),
                SkillId = reader.ReadInt(),
                TravelMs = reader.ReadInt()
            };
        }
    }
}
