using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class CombatEvent
    {
        public int AttackerId { get; set; }
        public int TargetId { get; set; }
        public int Damage { get; set; }
        public int TargetHp { get; set; }
        public int SkillId { get; set; }

        public void Write(PacketWriter writer)
        {
            writer.WriteInt(AttackerId);
            writer.WriteInt(TargetId);
            writer.WriteInt(Damage);
            writer.WriteInt(TargetHp);
            writer.WriteInt(SkillId);
        }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            Write(writer);
            return writer.ToPayload();
        }

        public static CombatEvent FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new CombatEvent
            {
                AttackerId = reader.ReadInt(),
                TargetId = reader.ReadInt(),
                Damage = reader.ReadInt(),
                TargetHp = reader.ReadInt(),
                SkillId = reader.ReadInt()
            };
        }
    }
}
