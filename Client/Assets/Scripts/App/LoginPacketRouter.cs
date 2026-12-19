using System;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Protocol;

public sealed class LoginPacketRouter
{
    public event Action<AuthResponse> AuthReceived;
    public event Action<GameServerListResponse> ServersReceived;
    public event Action<CharacterListResponse> CharactersReceived;
    public event Action<CreateCharacterResponse> CharacterCreated;
    public event Action<EnterWorldResponse> EnterWorldReceived;

    public void Handle(PacketFrame frame)
    {
        switch (frame.Opcode)
        {
            case Opcode.AuthResponse:
                AuthReceived?.Invoke(AuthResponse.FromPayload(frame.Payload));
                break;
            case Opcode.GameServerListResponse:
                ServersReceived?.Invoke(GameServerListResponse.FromPayload(frame.Payload));
                break;
            case Opcode.CharacterListResponse:
                CharactersReceived?.Invoke(CharacterListResponse.FromPayload(frame.Payload));
                break;
            case Opcode.CreateCharacterResponse:
                CharacterCreated?.Invoke(CreateCharacterResponse.FromPayload(frame.Payload));
                break;
            case Opcode.EnterWorldResponse:
                EnterWorldReceived?.Invoke(EnterWorldResponse.FromPayload(frame.Payload));
                break;
        }
    }
}
