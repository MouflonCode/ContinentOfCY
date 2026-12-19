using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class GameServerInfo
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public int OnlinePlayers { get; set; }

        public void Write(PacketWriter writer)
        {
            writer.WriteInt(Id);
            writer.WriteString(Name);
            writer.WriteString(Host);
            writer.WriteInt(Port);
            writer.WriteInt(OnlinePlayers);
        }

        public static GameServerInfo Read(PacketReader reader)
        {
            return new GameServerInfo
            {
                Id = reader.ReadInt(),
                Name = reader.ReadString(),
                Host = reader.ReadString(),
                Port = reader.ReadInt(),
                OnlinePlayers = reader.ReadInt()
            };
        }
    }
}
