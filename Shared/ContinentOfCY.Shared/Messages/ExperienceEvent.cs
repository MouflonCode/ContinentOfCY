using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class ExperienceEvent
    {
        public int PlayerId { get; set; }
        public int Amount { get; set; }
        public long Experience { get; set; }
        public long ExperienceToNext { get; set; }
        public int Level { get; set; }
        public bool Leveled { get; set; }
        public int Hp { get; set; }
        public int MaxHp { get; set; }

        public void Write(PacketWriter writer)
        {
            writer.WriteInt(PlayerId);
            writer.WriteInt(Amount);
            writer.WriteLong(Experience);
            writer.WriteLong(ExperienceToNext);
            writer.WriteInt(Level);
            writer.WriteBool(Leveled);
            writer.WriteInt(Hp);
            writer.WriteInt(MaxHp);
        }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            Write(writer);
            return writer.ToPayload();
        }

        public static ExperienceEvent FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new ExperienceEvent
            {
                PlayerId = reader.ReadInt(),
                Amount = reader.ReadInt(),
                Experience = reader.ReadLong(),
                ExperienceToNext = reader.ReadLong(),
                Level = reader.ReadInt(),
                Leveled = reader.ReadBool(),
                Hp = reader.ReadInt(),
                MaxHp = reader.ReadInt()
            };
        }
    }
}
