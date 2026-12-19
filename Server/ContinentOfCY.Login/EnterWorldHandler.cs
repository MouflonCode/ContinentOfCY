using ContinentOfCY.Persistence;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Login;

public sealed class EnterWorldHandler
{
    private readonly AuthService _auth;
    private readonly CharacterDirectory _characters;
    private readonly GameServerRegistry _servers;

    public EnterWorldHandler(AuthService auth, CharacterDirectory characters, GameServerRegistry servers)
    {
        _auth = auth;
        _characters = characters;
        _servers = servers;
    }

    public async Task HandleAsync(TcpGameConnection connection, byte[] payload, CancellationToken cancellationToken)
    {
        var request = EnterWorldRequest.FromPayload(payload);
        var accountId = await _auth.ResolveAccountAsync(request.SessionToken, cancellationToken);
        if (accountId == null)
        {
            return;
        }

        var response = await CreateResponseAsync(accountId.Value, request, cancellationToken);
        await connection.SendAsync(Opcode.EnterWorldResponse, response.ToPayload(), cancellationToken);
    }

    private async Task<EnterWorldResponse> CreateResponseAsync(
        int accountId,
        EnterWorldRequest request,
        CancellationToken cancellationToken)
    {
        var server = await _servers.FindLiveAsync(request.GameServerKey, cancellationToken);
        if (server == null)
        {
            return Unavailable();
        }

        return await _characters.CreateEnterTicketAsync(
            accountId,
            request,
            GameServerInfoMap.ToInfo(server),
            cancellationToken);
    }

    private static EnterWorldResponse Unavailable()
    {
        return new EnterWorldResponse { Success = false, Message = "Game Server unavailable." };
    }
}
