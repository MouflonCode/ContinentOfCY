using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace HeadlessClient;

public sealed class BotLogin
{
    private readonly BotOptions _options;
    private readonly int _index;
    private string _gameServerKey = string.Empty;

    public BotLogin(BotOptions options, int index)
    {
        _options = options;
        _index = index;
    }

    public string Username => $"{_options.UsernamePrefix}{_index}";

    public async Task<EnterWorldResponse?> EnterAsync(CancellationToken cancellationToken)
    {
        using var login = await BotTransport.ConnectAsync(_options.LoginHost, _options.LoginPort, cancellationToken);
        var auth = await AuthenticateAsync(login, cancellationToken);
        if (!auth.Success)
        {
            return Fail($"auth failed: {auth.Message}");
        }

        var server = await ChooseServerAsync(login, auth.SessionToken, cancellationToken);
        if (server == null)
        {
            return Fail("found no live Game Server");
        }

        _gameServerKey = server.Key;
        var character = await EnsureCharacterAsync(login, auth.SessionToken, cancellationToken);
        var enter = await RequestEnterAsync(login, auth.SessionToken, character.Id, cancellationToken);
        return enter.Success ? enter : Fail($"enter failed: {enter.Message}");
    }

    private async Task<AuthResponse> AuthenticateAsync(TcpGameConnection login, CancellationToken cancellationToken)
    {
        await login.SendAsync(
            Opcode.RegisterRequest,
            new RegisterRequest { Username = Username, Password = _options.Password }.ToPayload(),
            cancellationToken);
        var register = AuthResponse.FromPayload((await BotTransport.WaitForAsync(login, Opcode.AuthResponse, cancellationToken))!.Value.Payload);
        if (register.Success)
        {
            return register;
        }

        await login.SendAsync(
            Opcode.LoginRequest,
            new LoginRequest { Username = Username, Password = _options.Password }.ToPayload(),
            cancellationToken);
        return AuthResponse.FromPayload((await BotTransport.WaitForAsync(login, Opcode.AuthResponse, cancellationToken))!.Value.Payload);
    }

    private async Task<GameServerInfo?> ChooseServerAsync(TcpGameConnection login, string token, CancellationToken cancellationToken)
    {
        await login.SendAsync(
            Opcode.GameServerListRequest,
            new GameServerListRequest { SessionToken = token }.ToPayload(),
            cancellationToken);
        var list = GameServerListResponse.FromPayload((await BotTransport.WaitForAsync(login, Opcode.GameServerListResponse, cancellationToken))!.Value.Payload);
        return list.Servers.FirstOrDefault(x => x.Name == _options.GameServerName) ?? list.Servers.FirstOrDefault();
    }

    private async Task<CharacterInfo> EnsureCharacterAsync(
        TcpGameConnection login,
        string token,
        CancellationToken cancellationToken)
    {
        await login.SendAsync(
            Opcode.CharacterListRequest,
            new CharacterListRequest { SessionToken = token, GameServerKey = _gameServerKey }.ToPayload(),
            cancellationToken);
        var list = CharacterListResponse.FromPayload((await BotTransport.WaitForAsync(login, Opcode.CharacterListResponse, cancellationToken))!.Value.Payload);
        if (list.Characters.Count > 0)
        {
            return list.Characters[0];
        }

        return await CreateCharacterAsync(login, token, cancellationToken);
    }

    private async Task<CharacterInfo> CreateCharacterAsync(
        TcpGameConnection login,
        string token,
        CancellationToken cancellationToken)
    {
        await login.SendAsync(
            Opcode.CreateCharacterRequest,
            new CreateCharacterRequest
            {
                SessionToken = token,
                GameServerKey = _gameServerKey,
                Name = Username,
                Gender = (byte)(_index % 2),
                Skin = 1,
                EyeColor = 1,
                HairColor = 1,
                HairStyle = 0
            }.ToPayload(),
            cancellationToken);
        var created = CreateCharacterResponse.FromPayload((await BotTransport.WaitForAsync(login, Opcode.CreateCharacterResponse, cancellationToken))!.Value.Payload);
        return created.Character;
    }

    private async Task<EnterWorldResponse> RequestEnterAsync(
        TcpGameConnection login,
        string token,
        int characterId,
        CancellationToken cancellationToken)
    {
        await login.SendAsync(
            Opcode.EnterWorldRequest,
            new EnterWorldRequest
            {
                SessionToken = token,
                GameServerKey = _gameServerKey,
                CharacterId = characterId
            }.ToPayload(),
            cancellationToken);
        return EnterWorldResponse.FromPayload((await BotTransport.WaitForAsync(login, Opcode.EnterWorldResponse, cancellationToken))!.Value.Payload);
    }

    private EnterWorldResponse? Fail(string message)
    {
        if (!_options.Quiet)
        {
            Console.WriteLine($"{Username} {message}");
        }

        return null;
    }
}
