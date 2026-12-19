using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class WeaponStanceIntent
    {
        public byte Stance { get; set; }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteByte(Stance);
            return writer.ToPayload();
        }

        public static WeaponStanceIntent FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new WeaponStanceIntent { Stance = reader.ReadByte() };
        }
    }
}
