using System.Collections.Generic;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class GameServerListRequest
    {
        public string SessionToken { get; set; } = string.Empty;

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteString(SessionToken);
            return writer.ToPayload();
        }

        public static GameServerListRequest FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new GameServerListRequest { SessionToken = reader.ReadString() };
        }
    }

    public sealed class GameServerListResponse
    {
        public List<GameServerInfo> Servers { get; set; } = new List<GameServerInfo>();

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteInt(Servers.Count);
            foreach (var server in Servers)
            {
                server.Write(writer);
            }

            return writer.ToPayload();
        }

        public static GameServerListResponse FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            var count = reader.ReadInt();
            var response = new GameServerListResponse();
            for (var i = 0; i < count; i++)
            {
                response.Servers.Add(GameServerInfo.Read(reader));
            }

            return response;
        }
    }
}
