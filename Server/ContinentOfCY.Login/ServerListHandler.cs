using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Login;

public sealed class ServerListHandler
{
    private readonly AuthService _auth;
    private readonly List<GameServerInfo> _servers;

    public ServerListHandler(AuthService auth, List<GameServerInfo> servers)
    {
        _auth = auth;
        _servers = servers;
    }

    public async Task HandleAsync(TcpGameConnection connection, byte[] payload, CancellationToken cancellationToken)
    {
        var request = GameServerListRequest.FromPayload(payload);
        if (await _auth.ResolveAccountAsync(request.SessionToken, cancellationToken) == null)
        {
            return;
        }

        var response = new GameServerListResponse { Servers = _servers };
        await connection.SendAsync(Opcode.GameServerListResponse, response.ToPayload(), cancellationToken);
    }
}
