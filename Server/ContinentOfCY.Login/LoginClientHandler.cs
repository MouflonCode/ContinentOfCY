using ContinentOfCY.Persistence;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Login;

public sealed class LoginClientHandler
{
    private readonly AuthService _auth;
    private readonly CharacterDirectory _characters;
    private readonly GameServerRegistry _servers;

    public LoginClientHandler(AuthService auth, CharacterDirectory characters, GameServerRegistry servers)
    {
        _auth = auth;
        _characters = characters;
        _servers = servers;
    }

    public async Task RunAsync(TcpGameConnection connection, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            var frame = await connection.ReceiveAsync(cancellationToken);
            if (frame == null)
            {
                return;
            }

            await DispatchAsync(connection, frame.Value, cancellationToken);
        }
    }

    private async Task DispatchAsync(TcpGameConnection connection, PacketFrame frame, CancellationToken cancellationToken)
    {
        switch (frame.Opcode)
        {
            case Opcode.RegisterRequest:
                await SendAuth(connection, await _auth.RegisterAsync(RegisterRequest.FromPayload(frame.Payload), cancellationToken), cancellationToken);
                break;
            case Opcode.LoginRequest:
                await SendAuth(connection, await _auth.LoginAsync(LoginRequest.FromPayload(frame.Payload), cancellationToken), cancellationToken);
                break;
            case Opcode.GameServerListRequest:
                await new ServerListHandler(_auth, _servers).HandleAsync(connection, frame.Payload, cancellationToken);
                break;
            case Opcode.CharacterListRequest:
                await new CharacterListHandler(_auth, _characters).HandleAsync(connection, frame.Payload, cancellationToken);
                break;
            case Opcode.CreateCharacterRequest:
                await new CreateCharacterHandler(_auth, _characters).HandleAsync(connection, frame.Payload, cancellationToken);
                break;
            case Opcode.EnterWorldRequest:
                await new EnterWorldHandler(_auth, _characters, _servers).HandleAsync(connection, frame.Payload, cancellationToken);
                break;
        }
    }

    private static Task SendAuth(TcpGameConnection connection, AuthResponse response, CancellationToken cancellationToken)
    {
        return connection.SendAsync(Opcode.AuthResponse, response.ToPayload(), cancellationToken);
    }
}
