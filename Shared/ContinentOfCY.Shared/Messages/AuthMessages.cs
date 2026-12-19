using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Shared.Messages
{
    public sealed class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteString(Username);
            writer.WriteString(Password);
            return writer.ToPayload();
        }

        public static RegisterRequest FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new RegisterRequest
            {
                Username = reader.ReadString(),
                Password = reader.ReadString()
            };
        }
    }

    public sealed class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteString(Username);
            writer.WriteString(Password);
            return writer.ToPayload();
        }

        public static LoginRequest FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new LoginRequest
            {
                Username = reader.ReadString(),
                Password = reader.ReadString()
            };
        }
    }

    public sealed class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string SessionToken { get; set; } = string.Empty;
        public int AccountId { get; set; }

        public byte[] ToPayload()
        {
            using var writer = new PacketWriter();
            writer.WriteBool(Success);
            writer.WriteString(Message);
            writer.WriteString(SessionToken);
            writer.WriteInt(AccountId);
            return writer.ToPayload();
        }

        public static AuthResponse FromPayload(byte[] payload)
        {
            using var reader = new PacketReader(payload);
            return new AuthResponse
            {
                Success = reader.ReadBool(),
                Message = reader.ReadString(),
                SessionToken = reader.ReadString(),
                AccountId = reader.ReadInt()
            };
        }
    }
}
