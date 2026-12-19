using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Login;

public sealed class CharacterListHandler
{
    private readonly AuthService _auth;
    private readonly CharacterDirectory _characters;

    public CharacterListHandler(AuthService auth, CharacterDirectory characters)
    {
        _auth = auth;
        _characters = characters;
    }

    public async Task HandleAsync(TcpGameConnection connection, byte[] payload, CancellationToken cancellationToken)
    {
        var request = CharacterListRequest.FromPayload(payload);
        var accountId = await _auth.ResolveAccountAsync(request.SessionToken, cancellationToken);
        if (accountId == null)
        {
            return;
        }

        var response = await _characters.ListAsync(accountId.Value, request.GameServerId, cancellationToken);
        await connection.SendAsync(Opcode.CharacterListResponse, response.ToPayload(), cancellationToken);
    }
}
