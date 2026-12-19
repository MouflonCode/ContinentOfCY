using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Login;

public sealed class CreateCharacterHandler
{
    private readonly AuthService _auth;
    private readonly CharacterDirectory _characters;

    public CreateCharacterHandler(AuthService auth, CharacterDirectory characters)
    {
        _auth = auth;
        _characters = characters;
    }

    public async Task HandleAsync(TcpGameConnection connection, byte[] payload, CancellationToken cancellationToken)
    {
        var request = CreateCharacterRequest.FromPayload(payload);
        var accountId = await _auth.ResolveAccountAsync(request.SessionToken, cancellationToken);
        if (accountId == null)
        {
            return;
        }

        var response = await _characters.CreateAsync(accountId.Value, request, cancellationToken);
        await connection.SendAsync(Opcode.CreateCharacterResponse, response.ToPayload(), cancellationToken);
    }
}
