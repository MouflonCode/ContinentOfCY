using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Login;

public sealed class EnterWorldHandler
{
    private readonly AuthService _auth;
    private readonly CharacterDirectory _characters;
    private readonly List<GameServerInfo> _servers;

    public EnterWorldHandler(AuthService auth, CharacterDirectory characters, List<GameServerInfo> servers)
    {
        _auth = auth;
        _characters = characters;
        _servers = servers;
    }

    public async Task HandleAsync(TcpGameConnection connection, byte[] payload, CancellationToken cancellationToken)
    {
        var request = EnterWorldRequest.FromPayload(payload);
        var accountId = await _auth.ResolveAccountAsync(request.SessionToken, cancellationToken);
        var server = _servers.FirstOrDefault(x => x.Id == request.GameServerId);
        if (accountId == null || server == null)
        {
            return;
        }

        var response = await _characters.CreateEnterTicketAsync(accountId.Value, request, server, cancellationToken);
        await connection.SendAsync(Opcode.EnterWorldResponse, response.ToPayload(), cancellationToken);
    }
}
