using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class GameServerInfo
    {
        public string Key { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public int OnlinePlayers { get; set; }

        public void Write(PacketWriter writer)
        {
            writer.WriteString(Key);
            writer.WriteString(Name);
            writer.WriteString(Host);
            writer.WriteInt(Port);
            writer.WriteInt(OnlinePlayers);
        }

        public static GameServerInfo Read(PacketReader reader)
        {
            return new GameServerInfo
            {
                Key = reader.ReadString(),
                Name = reader.ReadString(),
                Host = reader.ReadString(),
                Port = reader.ReadInt(),
                OnlinePlayers = reader.ReadInt()
            };
        }
    }
}
