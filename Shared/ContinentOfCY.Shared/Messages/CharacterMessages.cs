using System.Collections.Generic;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class CharacterListRequest
    {
        public string SessionToken { get; set; } = string.Empty;
        public string GameServerKey { get; set; } = string.Empty;

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteString(SessionToken);
            writer.WriteString(GameServerKey);
            return writer.ToPayload();
        }

        public static CharacterListRequest FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new CharacterListRequest
            {
                SessionToken = reader.ReadString(),
                GameServerKey = reader.ReadString()
            };
        }
    }

    public sealed class CharacterListResponse
    {
        public List<CharacterInfo> Characters { get; set; } = new List<CharacterInfo>();

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteInt(Characters.Count);
            foreach (var character in Characters)
            {
                character.Write(writer);
            }

            return writer.ToPayload();
        }

        public static CharacterListResponse FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            var count = reader.ReadInt();
            var response = new CharacterListResponse();
            for (var i = 0; i < count; i++)
            {
                response.Characters.Add(CharacterInfo.Read(reader));
            }

            return response;
        }
    }
}
